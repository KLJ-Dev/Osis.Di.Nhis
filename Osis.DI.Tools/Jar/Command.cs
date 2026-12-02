using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Osis.DI.Tools.Jar
{
    /*
    명령예시
    <root>
      <dataType>xml</dataType>
      <appCd>sujira</appCd>
      <svcCd>NHIS</svcCd>
      <cmdCd>WETC_110</cmdCd>
      <certInfo>C:\Users\Desktop\수지라샘플인증서.pfx</certInfo>
      <certPw>0000</certPw>
      <mdtFirmNm>수지라</mdtFirmNm>
      <mdtFirmMgmtNo></mdtFirmMgmtNo>
      <progStat>1</progStat>
      <fromDate>20241001</fromDate>
      <toDate>20241031</toDate>
    </root>
    */
    /*
    명령예시
    <root>
      <appCd>sujira</appCd>
      <svcCd>CERT</svcCd>
      <cmdCd>EXECUTE</cmdCd>
      <arg>1</arg>
      <arg>2</arg>
      <arg>3</arg>
      <arg>4</arg>
    </root>
    */
    public class Command
    {
        public static string sEOF = "<EOF>";
        private string cmdStr;
        public string dataType;
        public string appCd;
        public string svcCd;
        public string cmdCd;       

        public Command() { }
        public Command(string cmdStr)
        {
            try
            {
                Load(cmdStr);
            }
            catch
            {
                throw;
            }
        }

        //  Request Parameters 외에는 전부 List<string> args에 넣는다.
        public void Load(string cmdStr)
        {
            this.cmdStr = cmdStr;
            if (string.IsNullOrWhiteSpace(cmdStr))
                throw new ArgumentException("명령 문자열이 비어 있습니다.");

            if (cmdStr.EndsWith(sEOF))
                cmdStr = cmdStr.Substring(0, cmdStr.Length - sEOF.Length);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(cmdStr);
            XmlNode root = xmlDoc.DocumentElement;
            this.dataType = root.SelectSingleNode("dataType")?.InnerText;
            this.appCd = root.SelectSingleNode("CommandInfo")?.InnerText;
            this.svcCd = root.SelectSingleNode("svcCd")?.InnerText.ToUpper();
            this.cmdCd = root.SelectSingleNode("cmdCd")?.InnerText.ToUpper();
        }

        public override string ToString()
        {
            return this.cmdStr;
        }


        private static string RootContainer(string service, string command, string args)
        {
            return $"<root>{service}{command}{args}</root>";
        }

        private static string GetServiceStr(string service)
        {
            return $"<svcCd>{service.ToLower()}</svcCd>";
        }

        private static string GetCommandStr(string command)
        {
            return $"<cmdCd>{command.ToLower()}</cmdCd>";
        }

        private static string GetArgsStr(List<string> args)
        {
            StringBuilder sArgs = new StringBuilder("<args>");
            if (args != null && args.Count != 0)
            {
                foreach (string arg in args)
                {
                    string singleArg = GetArgStr(arg);
                    if (!string.IsNullOrEmpty(singleArg))
                        sArgs.Append(singleArg);
                }
            }
            sArgs.Append("</args>");
            return sArgs.ToString();
        }

        private static string GetArgStr(string arg)
        {
            if (!string.IsNullOrEmpty(arg))
            {
                return $"<arg>{arg}</arg>";
            }
            return string.Empty;
        }

        public static string getCommandStr(string service, string command)
        {
            string sCommand = RootContainer(GetServiceStr(service), GetCommandStr(command), GetArgsStr(null)) + sEOF;
            return sCommand;
        }

        public static string getCommandStr(string service, string command, string singleArg)
        {
            string sCommand = RootContainer(GetServiceStr(service), GetCommandStr(command), GetArgStr(singleArg)) + sEOF;
            return sCommand;
        }

        public static string getCommandStr(string service, string command, List<string> args)
        {
            string sCommand = RootContainer(GetServiceStr(service), GetCommandStr(command), GetArgsStr(args)) + sEOF;
            return sCommand;
        }
    }
}
