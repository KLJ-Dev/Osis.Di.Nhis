using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Osis.DI.Tools.Tcp
{
    public class TcpClients : TcpClient
    {
        private NetworkStream stream;
        private StreamWriter writer;
        private StreamReader reader;
        private int buffersize = 32768;

        private readonly object _readLock = new object();
        private string serverAddress;
        private int port;

        public SslStream sslStream; // 추가 사용 시 접근 가능하게 공개
        public Dictionary<string, string> fields; // WebSocket 확장 시 사용 가능

        public TcpClients() : base(AddressFamily.InterNetwork)
        {
            this.serverAddress = null;
            this.port = 0;
        }

        public TcpClients(int port) : base(AddressFamily.InterNetwork)
        {
            this.serverAddress = null;
            this.port = port;
        }

        public TcpClients(string serverAddress, int port) : base(AddressFamily.InterNetwork)
        {
            this.serverAddress = serverAddress;
            this.port = port;
        }

        public void Connect()
        {
            WaitForPort(this.port);

            // 빠른 DNS 캐싱 및 IPv4 강제
            IPAddress[] addresses = Dns.GetHostAddresses(this.serverAddress);
            IPAddress ipv4 = addresses.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
            if (ipv4 == null)
                throw new Exception("IPv4 주소를 찾을 수 없습니다.");

            this.Connect(ipv4, this.port);
            this.NoDelay = true;

            this.stream = this.GetStream();
            this.writer = new StreamWriter(this.stream, Encoding.UTF8) { AutoFlush = true };
            this.reader = new StreamReader(this.stream, Encoding.UTF8, true, this.buffersize);
        }

        private void WaitForPort(int port)
        {
            int timeoutMs = 80000;
            int retryDelayMs = 2;
            Stopwatch sw = Stopwatch.StartNew();

            while (!IsPortListening(port))
            {
                if (sw.ElapsedMilliseconds > timeoutMs)
                    throw new TimeoutException($"{port}번 포트가 {timeoutMs}ms 내에 LISTEN 상태가 되지 않았습니다.");
                Thread.Sleep(retryDelayMs);
            }
        }

        private bool IsPortListening(int port)
        {
            var props = IPGlobalProperties.GetIPGlobalProperties();
            return props.GetActiveTcpListeners().Any(endp => endp.Port == port);
        }

        private string GetResponse()
        {
            StringBuilder builder = new StringBuilder();
            byte[] buffer = new byte[8192];
            string result = "";

            Thread readerThread = new Thread(() =>
            {
                try
                {
                    int bytesRead;

                    while ((bytesRead = this.reader.BaseStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        string part = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        builder.Append(part);

                        if (part.Contains("<EOF>"))
                        {
                            break;
                        }
                    }

                    result = builder.ToString().Replace("<EOF>", "").Replace(Environment.NewLine, "");
                }
                catch (IOException ex)
                {
                    result = "Error: " + ex.Message;
                }
            });

            readerThread.IsBackground = true;
            readerThread.Start();
            readerThread.Join();

            return result;
        }

        public void Dispose()
        {
            try
            {
                this.writer?.Close();
                this.reader?.Close();
                base.Close();
            }
            catch { }
        }
    }
}


