using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;

/*
 * 이전에 기술부족으로 java의 jar 과 c# 간에 소통을 위해 제작한 툴이다. 
 * jar 를 java.exe로 실행한 다음, jar 내부에서 생성된 tcpclient에 연결한다. -> 맨뒤에 <EOF>(종료신호)가 포함된 명령어로 소통한다.
 * 일단 후에도 java와의 하이브리드를 위해 남겨둔다.
 */
namespace Osis.DI.Tools.Jar//    Adp = Adapter 이다.
{
    public class Adapter_Jar
    {
        private string jarPath;
        private string javaPath;

        private string serverAddress = IPAddress.Loopback.ToString(); // 서버 IP 주소 (로컬호스트 예시)
        private int port = 0; // 서버 포트 번호
        private Process jarProcess;
        private Osis.DI.Tools.Tcp.TcpClients_Jar tcpClients;

        // OSIS 엔진 실행 메서드
        public Adapter_Jar(Dictionary<string,object> dicCon)
        {
            setMembers(dicCon);
        }
        public Adapter_Jar(Dictionary<string, object> dicCon, int port)
        {
            this.port = port;
            setMembers(dicCon);
        }
        private void setMembers(Dictionary<string, object> dicCon)
        {
            var dicInfo = dicCon["INFO"] as Dictionary<string, object>;
            this.jarPath = dicInfo["JAR_PATH"].ToString();
            this.javaPath = dicInfo["JAVA_PATH"].ToString();

            if (this.port == 0)
            {
                this.port = (int)dicInfo["JAR_TCP_PORT"];
            }
        }
        public void Connect()
        {
            try
            {
                string arguments = $"-jar { this.jarPath} PORT={this.port}";
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = javaPath,
                    Arguments = arguments,
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardError = true
                };
                this.jarProcess = new Process();
                this.jarProcess.StartInfo = startInfo;
                this.jarProcess.ErrorDataReceived += JarProcess_ErrorDataReceived;
                this.jarProcess.Start();
                this.jarProcess.BeginErrorReadLine();

                connectTcpClient(this.serverAddress, this.port);
            }
            catch (Exception e)
            {
                System.Windows.Forms.MessageBox.Show(e.Message);
                throw e;
            }
        }

        private void connectTcpClient(string serveraddress, int port)
        {
            try
            {
                this.tcpClients = new Tools.Tcp.TcpClients_Jar(serveraddress, port);
                this.tcpClients.Connect();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
       
        private void JarProcess_ErrorDataReceived(object sender, DataReceivedEventArgs e)
        {
            if (e.Data != null)
            {
                throw new Exception(e.Data.ToString());
            }
        }
        public string command(string cmd)
        {
            try
            {
               return this.tcpClients.SendCommand(cmd);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string command(string cmd, bool afterdispose)
        {
            try
            {
                string result = command(cmd);
                if (afterdispose)// 명령이 끝나면 adapter 리소스를 dispose한다.
                {
                    command(Command.getCommandStr("TCP", "CLOSE"));
                    this.dispose();
                }
                return result;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public void dispose()
        {
            try
            {
                this.tcpClients.dispose();

                if (this.jarProcess != null && !this.jarProcess.HasExited)
                {
                    this.jarProcess.Kill();
                    this.jarProcess.Dispose();
                }
                else if (this.jarProcess != null)
                {
                    this.jarProcess.Dispose();
                }
            }
            catch { }
        }
    }
}
