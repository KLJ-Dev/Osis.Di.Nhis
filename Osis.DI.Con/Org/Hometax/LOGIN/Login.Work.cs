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
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        public List<object> GetCertParameters(string pkcEncSsn, string pubCKeyPath, string pvCKeyPath, string password)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string PubcLogin_do_Cert(string logSgnt, string cert, string randomEnc)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }
    }
}
