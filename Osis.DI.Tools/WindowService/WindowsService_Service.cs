using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Reflection;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Osis.DI.Tools.WindowsService
{
    /*
        윈도우 서비스를 등록하여 여기서 업데이트 로직 점검을 시도했었다.
        비록 사용하진 않지만 windows service 구성완료한 기록이기에 남겨둔다.
     */
    partial class WindowsService_Service : ServiceBase
    {
        private Dictionary<string, object> dicInfo;

        private WindowsService_ChkrTcpServer tcpServer;
        private WindowsService_LogWriter logger;
        private string statusLogPath;

        public WindowsService_Service()
        {
            InitializeComponent();
            var dicCon = new Adapter_Con(@"C:\Osis\common\Osis.Con.dll").GetDic();
            this.dicInfo = dicCon["INFO"] as Dictionary<string, object>;
            this.logger = new WindowsService_LogWriter(dicInfo["LOG_PATH"].ToString());
        }
        protected override void OnStart(string[] args)
        {
            try
            {
                this.statusLogPath = this.logger.CreateStatusLog();
                this.tcpServer = new WindowsService_ChkrTcpServer(dicInfo, (int)this.dicInfo["JAR_TCP_PORT"], this.logger, this.statusLogPath);
                //this.logger.WriteStatusLog(this.statusLogPath, $"-----------{this.info.chkrServiceName} OnStart.-----------");

                try
                {
                    ProcessKill(this.dicInfo["UPDTR_NAME"].ToString());
                    this.tcpServer.UpdateUpdtr();
                }
                catch (Exception ex)
                {
                    this.logger.WriteStatusLog(this.statusLogPath, $"└─Exception: {ex.Message}");
                }
                this.logger.WriteStatusLog(this.statusLogPath, "└─UpdateUpdtr Complete.");

                try
                {
                    this.tcpServer.Start();
                }
                catch (Exception ex)
                {
                    this.logger.WriteStatusLog(this.statusLogPath, $"└─Exception: {ex.Message}");
                }
                this.logger.WriteStatusLog(this.statusLogPath, $"└─Chkr Tcp Server Start {this.tcpServer.ipAddress}:{this.tcpServer.port}.");
                //this.logger.WriteStatusLog(this.statusLogPath, $"-----------{this.info.chkrServiceName} OnStart Complete.-----------");
            }
            catch (Exception ex)
            {
                this.logger.WriteStatusLog(this.statusLogPath, $"└─Exception: {ex.Message}");
            }
        }
        protected override void OnStop()//  서비스 중지하면 걍 인정사정없이 namedpipe 닫는다.
        {
            //  내부에서 에러는 로그처리하기 때문에 에러 감지 필요X
            //this.logger.WriteStatusLog(this.statusLogPath, $"-----------{this.info.chkrServiceName} OnStop.-----------");

            //  tcp 서버는 강제로 연결 끊어버린다.
            this.tcpServer.Stop();
            //  UpdtrSvc가 실행시킨 Osis.Chkr.exe(자기자신 프로세스)를 죽여야 한다.
            //this.logger.WriteStatusLog(this.statusLogPath, $"└─{this.info.chkrServiceName} Process SelfKill Execute. GoodBye.");
            //this.logger.WriteStatusLog(this.statusLogPath, $"-----------{this.info.chkrServiceName} OnStop Complete.-----------{Environment.NewLine}");

            SelfProcessKill();
        }
        private void SelfProcessKill() //    자기자신 프로세스 종료
        {
            string processname = Path.GetFileNameWithoutExtension(Process.GetCurrentProcess().MainModule.FileName);
            try
            {
                ProcessKill(processname);
            }
            catch { }
        }
        private void ProcessKill(string processname) //    자기자신 프로세스 종료
        {
            try
            {
                Process[] OsisChkrProcess = Process.GetProcessesByName(processname);
                if (OsisChkrProcess.Length != 0)
                {
                    foreach (var process in OsisChkrProcess)
                    {
                        process.Kill();
                        process.WaitForExit(500);
                    }
                }
            }
            catch { }
        }
    }
}
