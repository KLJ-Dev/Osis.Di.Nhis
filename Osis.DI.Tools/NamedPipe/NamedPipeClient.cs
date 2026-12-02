using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Text;

namespace Osis.DI.Tools.NamedPipe
{
    //  namedpipe에 클라이언트로서 연결하는 로직
    public class NamedPipeClient
    {
        private string namedPipeName;
        private NamedPipeClientStream client;
        private StreamReader reader;
        private StreamWriter writer;

        public NamedPipeClient(string namedpipename)
        {
            this.namedPipeName = namedpipename;
        }
        public void ChkrConnectNamedPipe()
        {
            try
            {
                if (this.client != null)
                {
                    if (this.client.IsConnected)
                        return;

                    this.client.Close();
                    this.client.Dispose();
                    this.client = null;
                }

                this.client = new NamedPipeClientStream(".", this.namedPipeName, PipeDirection.InOut);
                this.client.Connect(1000); // 연결 시도 (1초 대기)
                this.reader = new StreamReader(this.client);
                this.writer = new StreamWriter(this.client) { AutoFlush = true };
            }
            catch { throw; }
        }
        public string ChkrNamedPipeCommand(string command)
        {
            try
            {
                ChkrConnectNamedPipe();
                string message = command;
                writer.WriteLine(message);

                string response = reader.ReadLine();
                if(response == null)
                {
                    response = "";
                }
                return response;
            }
            catch
            { 
                this.client = null;
                throw;  
            }//   연결관련 예외발생하면 초기화
        }
    }
}
