using System;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.ComponentModel;
using System.Net.NetworkInformation;
using System.Linq;

namespace Osis.DI.Tools.Tcp
{
    public class TcpClients_Jar
    {
        private string serverAddress;
        private int port;

        private TcpClient client;
        private NetworkStream stream;
        private StreamWriter writer;
        private StreamReader reader;
        private int buffersize = 32768;//   xml 같은 대용량 멀티라인 문자열에 최적화 된 버퍼크기
        private readonly object _readLock = new object(); // 읽기 동기화 인스턴스

        // OSIS 엔진 실행 메서드
        public TcpClients_Jar()
        {
            setInfos();
        }
        public TcpClients_Jar(int port)
        {
            setInfos();
            this.port = port;
        }
        public TcpClients_Jar(string serverAddress, int port)
        {
            this.serverAddress = serverAddress;
            this.port = port;
        }

        private void setInfos()
        {
            this.serverAddress = null;
            this.port = 0;
        }

        public void Connect()
        {
            try
            {
                //  포트가 열릴때까지 대기
                WaitForPort(this.port);

                //  TCP서버를 통해 jar과 통신시작
                //  this.client = new TcpClient(this.serverAddress, port);
                //  일부 환경에서는 ::1(IPv6)과 127.0.0.1(IPv4)이 다르게 동작할 수 있으므로, IPv4로 강제 설정
                this.client = new TcpClient(AddressFamily.InterNetwork);
                this.client.Connect(this.serverAddress, port);
                this.client.NoDelay = true;
                this.stream = this.client.GetStream();
                this.writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
                this.reader = new StreamReader(stream, Encoding.UTF8, true, bufferSize: this.buffersize);
            }
            catch { throw; }
        }
        private bool IsPortListening(int port)
        {
            var ipProps = IPGlobalProperties.GetIPGlobalProperties();
            var listeners = ipProps.GetActiveTcpListeners();               // 현재 LISTEN 상태인 포트 목록
            return listeners.Any(endpoint => endpoint.Port == port); ;
        }

        private void WaitForPort(int port)
        {
            int retryDelayMs = 2;
            int timeoutMs = 80000;
            try
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                while (!IsPortListening(port))
                {
                    if (sw.ElapsedMilliseconds > timeoutMs)
                        throw new TimeoutException($"{port}번 포트가 {timeoutMs}ms 내에 LISTEN 상태가 되지 않았습니다.");
                    Thread.Sleep(retryDelayMs);
                }
            }
            catch { throw; }
        }

        public string SendCommand(string cmd)
        {
            try
            {
                string messageToSend = cmd;
                this.writer.WriteLine(messageToSend);
                this.writer.Flush();

                // 한 번에 하나의 스레드만 응답을 받을 수 있도록 동기화
                lock (_readLock)
                {
                    return getResponse();
                }
            }
            catch { throw; }
        }
        public string SendCommand(string cmd, bool afterdispose)
        {
            try
            {
                string result = SendCommand(cmd);
                if (afterdispose)// 명령이 끝나면 adapter 리소스를 dispose한다.
                {
                    //command($"SERVICE=\"TCP\";COMMAND=\"CLOSE\"");
                    //SendCommand(Command.getCommandStr("tcp", "close"));
                    this.dispose();
                }
                return result;
            }
            catch { throw; }
        }
        private string getResponse()//  속력개선
        {
            string result = "";
            StringBuilder responseBuilder = new StringBuilder();
            byte[] buffer = new byte[8192]; // 버퍼 크기 설정
            try
            {
                Thread readThread = new Thread(() =>
                {
                    try
                    {
                        int bytesRead;
                        bool eofFound = false;

                        while ((bytesRead = this.reader.BaseStream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            string received = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                            if (received.IndexOf("<EOF>", StringComparison.Ordinal) >= 0)
                            {
                                // <EOF>가 분리되어 도착할 수 있으므로 이전 데이터와 합쳐서 체크해야 함
                                responseBuilder.Append(received);
                                eofFound = true;
                                break;
                            }

                            responseBuilder.Append(received);
                        }

                        if (eofFound)
                        {
                            result = responseBuilder.ToString().Replace("<EOF>", "").Replace(Environment.NewLine, "");
                        }
                        else
                        {
                            result = responseBuilder.ToString().Replace(Environment.NewLine, "");
                        }
                    }
                    catch (IOException ex)
                    {
                        result = "Error: " + ex.Message;
                    }
                })
                {
                    IsBackground = true
                };

                readThread.Start();
                readThread.Join();
            }
            catch { throw; }
            return result;
        }
        public void dispose()
        {
            try
            {
                this.writer.Close();
                this.reader.Close();
                this.client.Close();
            }
            catch { }
        }
    }
}