using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Osis.DI.Tools.WindowsService
{
    /*
        윈도우 서비스를 등록하여 여기서 업데이트 로직 점검을 시도했었다.
        비록 사용하진 않지만 windows service 구성완료한 기록이기에 남겨둔다.
     */
    class WindowsService_ChkrTcpServer : Osis.DI.Tools.Tcp.TcpServer
    {
        private WindowsService_LogWriter logger;
        private string statusLogPath;
        private string workLogPath;
        private WindowsService_Checker checker;

        public WindowsService_ChkrTcpServer(Dictionary<string, object> dicInfo, int port, WindowsService_LogWriter logger, string statusLogPath) : base(port)
        {
            this.logger = logger;
            this.statusLogPath = statusLogPath;
            this.checker = new WindowsService_Checker(dicInfo);
        }

        public new void Start()
        {
            try
            {
                base.Start();
                this.logger.WriteStatusLog(this.statusLogPath, $"Windows Service Tcp Server: {ipAddress}:{port} Start.");
            }
            catch { throw; }
        }

        public new void Stop()
        {
            try
            {
                base.Stop();
                this.logger.WriteStatusLog(this.statusLogPath, $"Windows Service Tcp Server Stop.");
            }
            catch { throw; }
        }

        public bool UpdateUpdtr()
        {
            this.workLogPath = this.logger.CreateWorklog("UpdateUpdtr");
            this.logger.WriteWorkLog(this.workLogPath, "UpdateUpdtr Start.");
            this.logger.WriteWorkLog(this.workLogPath, "└─WorkLog Create.");
            try
            {
                bool updateupdtr = this.checker.UpdateUpdtr();
                this.logger.WriteWorkLog(this.workLogPath, $"└─update Updater Complete. Updtr Updated: {updateupdtr}");
                return updateupdtr;
            }
            catch (Exception ex)
            {
                this.logger.WriteWorkLog(this.workLogPath, $"└─Exeption {ex.Message}");
                throw ex;
            }
            finally
            {
                this.logger.WriteWorkLog(this.workLogPath, "UpdateUpdtr Complete.");
            }
        }
        public bool NeedUpdate()
        {
            this.workLogPath = this.logger.CreateWorklog("NeedUpdate");
            this.logger.WriteWorkLog(this.workLogPath, "NeedUpdate Start.");
            this.logger.WriteWorkLog(this.workLogPath, "└─WorkLog Create.");
            try
            {
                bool needUpdate = this.checker.NeedUpdate();
                this.logger.WriteWorkLog(this.workLogPath, $"└─Update Check Complete. UpdateFound: {needUpdate}");
                return needUpdate;
            }
            catch (Exception ex)
            {
                this.logger.WriteWorkLog(this.workLogPath, $"└─Exeption {ex.Message}");
                throw ex;
            }
            finally
            {
                this.logger.WriteWorkLog(this.workLogPath, "NeedUpdate Complete.");
            }
        }

        protected override string HandleCommand(string command, out bool close)
        {
            close = false;
            string response = "";

            try
            {
                this.logger.WriteStatusLog(this.statusLogPath, command);
                switch (command)
                {
                    case "UPDATEUPDTR":
                        response = UpdateUpdtr().ToString();
                        break;
                    case "NEEDUPDATE":
                        response = NeedUpdate().ToString();
                        break;
                    case "CLOSE":
                        response = "Ok Bye";
                        close = true;
                        this.logger.WriteStatusLog(this.statusLogPath, $"Tcp Client connection close.");
                        break;
                    default:
                        response = "UNKNOWN";
                        break;
                }
            }
            catch (Exception ex)
            {
                this.logger.WriteStatusLog(this.statusLogPath, $"└─{command} Exception: {ex.Message}");
            }
            this.logger.WriteStatusLog(this.statusLogPath, response);
            return response;
        }
    }
}
