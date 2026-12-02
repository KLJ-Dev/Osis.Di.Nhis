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
using System.Collections.Generic;

namespace Osis.DI.Tools.Jar//    Adp = Adapter 이다.
{
    /*
 * 이전에 기술부족으로 java의 jar 과 c# 간에 소통을 위해 제작한 툴이다. 
 * jar 를 java.exe로 실행한 다음, jar 내부에서 생성된 tcpclient에 연결한다. -> 맨뒤에 <EOF>(종료신호)가 포함된 명령어로 소통한다.
 * 일단 후에도 java와의 하이브리드를 위해 남겨둔다.
 */
    public class Adapter_Jar_분리이전
    {
        private string jarPath;
        private string javaPath;

        private string serverAddress = "127.0.0.1"; // 서버 IP 주소 (로컬호스트 예시)
        private int port = 3481; // 서버 포트 번호
        private Process jarProcess;
        private TcpClient client;
        private NetworkStream stream;
        private StreamWriter writer;
        private StreamReader reader;
        private int buffersize = 32768;//   xml 같은 대용량 멀티라인 문자열에 최적화 된 버퍼크기
        private readonly object _readLock = new object(); // 읽기 동기화 인스턴스

        // OSIS 엔진 실행 메서드
        public Adapter_Jar_분리이전(Dictionary<string, object> dicCon)
        {
            setMembers(dicCon);
            connectTCPServer();
        }
        public Adapter_Jar_분리이전(Dictionary<string, object> dicCon, int port)
        {
            this.port = port;
            setMembers(dicCon);
            connectTCPServer();
        }
        private void setMembers(Dictionary<string, object> dicCon)
        {
            var dicInfo = dicCon["INFO"] as Dictionary<string, object>;
            this.jarPath = dicInfo["JAR_PATH"].ToString();
            this.javaPath = dicInfo["JAVA_PATH"].ToString();
        }
        private void connectTCPServer()
        {
            try
            {
                //   만약 tcp 서버 실행중이면 연결시도한다. 실행중 아니면 생성.
                if (!IsPortListening(this.port))
                {
                    string arguments = $"-jar {jarPath}";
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

                    WaitForPort(this.port);
                }
                connectTcpClient(this.serverAddress, this.port);
            }
            catch (Exception e)
            {
                System.Windows.Forms.MessageBox.Show(e.Message);
                throw e;
            }
        }
        private void connectTCPServer(int port)
        {
            try
            {
                //   만약 tcp 서버 실행중이면 연결시도한다. 실행중 아니면 생성.
                if (!IsPortListening(this.port))
                {
                    string arguments = $"-jar {jarPath} PORT={port}"; //기본 문자셋 추가
                    ProcessStartInfo startInfo = new ProcessStartInfo
                    {
                        FileName = javaPath,
                        Arguments = arguments,
                        CreateNoWindow = true,
                        UseShellExecute = false
                    };
                    this.jarProcess = new Process();
                    this.jarProcess.StartInfo = startInfo;
                    this.jarProcess.Start();
                    this.jarProcess.BeginErrorReadLine();

                    WaitForPort(this.port);
                }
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
                //  TCP서버를 통해 jar과 통신시작
                //  this.client = new TcpClient(this.serverAddress, port);
                //  일부 환경에서는 ::1(IPv6)과 127.0.0.1(IPv4)이 다르게 동작할 수 있으므로, IPv4로 강제 설정
                this.client = new TcpClient(AddressFamily.InterNetwork);
                this.client.Connect(serveraddress, port);
                this.client.NoDelay = true;
                this.stream = this.client.GetStream();
                this.writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
                this.reader = new StreamReader(stream, Encoding.UTF8, true, bufferSize: this.buffersize);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private bool IsPortListening(int port)
        {
            var ipProps = IPGlobalProperties.GetIPGlobalProperties();
            var listeners = ipProps.GetActiveTcpListeners();               // 현재 LISTEN 상태인 포트 목록
            return listeners.Any(endpoint => endpoint.Port == port); ;
        }

        private void WaitForPort(int port, int retryDelayMs = 2, int timeoutMs = 10000)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (!IsPortListening(port))
            {
                if (sw.ElapsedMilliseconds > timeoutMs)
                    throw new TimeoutException($"{port}번 포트가 {timeoutMs}ms 내에 LISTEN 상태가 되지 않았습니다.");
                Thread.Sleep(retryDelayMs);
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
                string messageToSend = cmd;
                this.writer.WriteLine(messageToSend);
                this.writer.Flush();

                // 한 번에 하나의 스레드만 응답을 받을 수 있도록 동기화
                lock (_readLock)
                {
                    return getResponse();
                }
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
                    command($"SERVICE=\"TCP\";COMMAND=\"CLOSE\"");
                    this.dispose();
                }
                return result;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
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
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
        public void dispose()
        {
            try
            {
                this.writer.Close();
                this.reader.Close();
                this.client.Close();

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
