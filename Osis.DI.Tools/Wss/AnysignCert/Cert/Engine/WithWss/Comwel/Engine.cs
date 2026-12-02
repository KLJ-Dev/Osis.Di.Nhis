using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Osis.DI.Tools.Wss.AnysignCert.Cert.Engine.Interface;
using Osis.DI.Tools.Wss.AnysignCert.Cert.Common.Wss.Comwel;

namespace Osis.DI.Tools.Wss.AnysignCert.Cert.Engine.WithWss.Comwel
{
    public class Engine : IEngine
    {
        WssHandler wssHandler;
        public Engine()
        {
            this.wssHandler = new WssHandler();
        }
        public void Connect()
        {
            this.wssHandler.Connect();
        }
        public string GetHarddiskCertList()
        {
            return this.wssHandler.GetHarddiskCertList();
        }
        public string GetMovableCertList()
        {
            return this.wssHandler.GetMovableCertList();
        }

        public bool VerifyPassword(DataRow selectedRow, String password)
        {
            try
            {
                // DataRow로부터 값을 추출합니다. DataGridView의 DataSource가 DataTable일 때.

                // 각 컬럼의 값을 가져옵니다.
                string certinfo = selectedRow[1].ToString();
                string certpw = password; // 인증서 비번
                string cn = selectedRow["cn"].ToString();  // "CN" 컬럼
                string ou = selectedRow["ou"].ToString();  // "OU" 컬럼
                string o = selectedRow["o"].ToString();    // "O" 컬럼
                string c = selectedRow["c"].ToString();    // "C" 컬럼
                string serialnumber = selectedRow["serialnumber"].ToString(); // "SerialNumber" 컬럼

                string verifyresult = this.wssHandler.VerifyPassword(cn, ou, o, c, serialnumber, certpw);
                string verifyPWDReturnvalue = extractReturnValue(verifyresult);

                //    각각 다른 인증서 row를 선택하여 pw검증 실패해도 전체적으로 카운트가 들어간다.
                if (!verifyPWDReturnvalue.Equals("0"))
                {
                    return false;
                }
                else // 비밀번호가 올바른 경우, 즉 0이 반환된 경우
                {
                    return true;
                }
            }
            catch
            {
                throw;
            }
        }

        public bool VerifyPasswordPfx(string pfxPath, string certpw)
        {
            string verifyresult = this.wssHandler.VerifyPasswordPfx(pfxPath, certpw);
            string verifyPWDReturnvalue = extractReturnValue(verifyresult);
            if (!verifyPWDReturnvalue.Equals("0"))//    비밀번호 실패 카운트는 인증서 찾기에서는 포함되지 않는다.
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private string extractReturnValue(string wssResult)
        {
            string returnvalue = string.Empty;
            // ReturnValue 내의 공인인증서 정보 추출
            // Regex 패턴을 사용하여 ReturnValue 추출
            string pattern = "\"ReturnValue\":\"(.*?)\"";  // "ReturnValue" 값 추출
            Match match = Regex.Match(wssResult, pattern);

            if (match.Success)
            {
                // 추출된 값에서 공백 문자 제거
                returnvalue = match.Groups[1].Value.Trim();
            }
            // 정규식으로 Split
            return returnvalue = returnvalue.Replace(@"\t\n", "\t\n");
        }
    }
}
