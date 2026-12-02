using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Osis.DI.Tools.Sign;
using Osis.DI.Con.Hometax.Common;
namespace Osis.DI.Con.Hometax
{
    public partial class Login
    {
        public string Permission_do_UTXPPABA01()
        {
            try
            {
                string url = "https://hometax.go.kr/permission.do?screenId=UTXPPABA01";
                string body = "{}";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", HometaxSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "application/json; charset=UTF-8");
                this.httpsTool.Header.Add("Content-Type", "application/json; charset=UTF-8");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        private string Get_PkcEncSsn_Value()
        {
            try
            {
                string url = "https://hometax.go.kr/wqAction.do?actionId=ATXPPZXA001R01&screenId=UTXPPABA01";
                string body = "{}";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", HometaxSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "application/json; charset=UTF-8");
                this.httpsTool.Header.Add("Content-Type", "application/json; charset=UTF-8");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        public List<object> GetCertParameters(string pkcEncSsn, string pubCKeyPath, string pvCKeyPath, string password)
        {
            return LoginSignTool.CreateHometaxParameters(pkcEncSsn, pubCKeyPath, pvCKeyPath, password);
        }

        private string PubcLogin_do_Cert(string logSgnt, string cert, string randomEnc)
        {
            try
            {
                // 최종 URL 조합
                string url = "https://hometax.go.kr/pubcLogin.do?domain=hometax.go.kr&mainSys=Y";
                string body = "logSgnt=" + HttpUtility.UrlEncode(logSgnt) +
                    "&cert=" + HttpUtility.UrlEncode(cert) +
                    "&randomEnc=" + HttpUtility.UrlEncode(randomEnc) +
                    "&pkcLoginYnImpv=Y" +
                    "&pkcLgnClCd=04" +
                    "&ssoStatus=" +
                    "&portalStatus=" +
                    "&scrnId=UTXPPABA01" +
                    "&userScrnRslnXcCnt=1536" +
                    "&userScrnRslnYcCnt=864";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", HometaxSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "text/plain, */*; q=0.01");
                this.httpsTool.Header.Add("Content-Type", "application/x-www-form-urlencoded;charset=UTF-8");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }
    }
}
