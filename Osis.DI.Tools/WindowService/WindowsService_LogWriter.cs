using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Osis.DI.Tools.WindowsService
{
    class WindowsService_LogWriter
    {
        /*
        윈도우 서비스를 등록하여 여기서 업데이트 로직 점검을 시도했었다.
        비록 사용하진 않지만 windows service 구성완료한 기록이기에 남겨둔다.
     */
        private string logPath;
        public WindowsService_LogWriter(string logPath)
        {
            this.logPath = logPath;
            if (!Directory.Exists(this.logPath))
                Directory.CreateDirectory(this.logPath);
        }
        public string CreateStatusLog()
        {
            string result = "";
            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string filename = $"{timestamp}_Status_Log.txt";
                result = Path.Combine(this.logPath, filename);
            }
            catch { }
            return result;
        }
        public void WriteStatusLog(string statuslogfile, string content)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyy.MM.dd HH:mm:ss");
                string line = $"{timestamp}   {content}";

                File.AppendAllText(statuslogfile, line + Environment.NewLine, Encoding.UTF8);
            }
            catch { }
        }
        public string CreateWorklog(string workname)
        {
            string result = "";
            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string filename = $"{timestamp}_{workname}_Log.txt";
                result = Path.Combine(this.logPath, filename);
            }
            catch { }
            return result;
        }
        public void WriteWorkLog(string worklogfile, string content)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyy.MM.dd HH:mm:ss");
                string line = $"{timestamp}   {content}";

                File.AppendAllText(worklogfile, line + Environment.NewLine, Encoding.UTF8);
            }
            catch { }
        }
    }
}
