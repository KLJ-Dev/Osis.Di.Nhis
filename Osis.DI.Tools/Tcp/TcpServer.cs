using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Osis.DI.Tools.Tcp 
{ 
    public abstract class TcpServer
    {
        public readonly IPAddress ipAddress = IPAddress.Loopback;
        public readonly int port;
        private TcpListener listener;
        private Thread listenThread;
        private bool isRunning = false;

        protected TcpServer(int port)
        {
            this.port = port;
        }

        public void Start()
        {
            this.listener = new TcpListener(ipAddress, this.port);
            this.listener.Start();
            this.isRunning = true;

            this.listenThread = new Thread(() =>
            {
                while (this.isRunning)
                {
                    try
                    {
                        var client = this.listener.AcceptTcpClient();
                        var thread = new Thread(() => HandleClient(client));
                        thread.IsBackground = true;
                        thread.Start();
                    }
                    catch { }
                }
            });

            this.listenThread.IsBackground = true;
            this.listenThread.Start();
        }

        public void Stop()
        {
            this.isRunning = false;
            this.listener?.Stop();
            this.listenThread?.Join();
        }

        //  통신의 마침표로 <EOF> 가 필요하다.
        private void HandleClient(TcpClient client)
        {
            using (client)
            using (var stream = client.GetStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            using (var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string response;
                    bool close = false ; // 여기에 out으로 결과가 담길 것
                    try
                    {
                        response = HandleCommand(line, out close) + "<EOF>";
                    }
                    catch (Exception ex)
                    {
                        response = $"{ex.Message}";
                    }
                    
                    writer.WriteLine(response);
                    if (close)
                    {
                        break;
                    }
                }
            }
        }

        // 두 개의 결과를 반환하기 위해 하나는 return, 하나는 out
        protected abstract string HandleCommand(string command, out bool close);
    }
}