using Osis.DI.Con.Nhis.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Osis.DI.Tools.Sign;

namespace Osis.DI.Con.Nhis
{
    public partial class Login
    {
        public void GetSignData(string certinfo, string certpw, string signdata, out string sign_msg)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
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

        private string Edi_RetrieveMain_XX()
        {
            try
            {
                string url = "https://edi.nhis.or.kr/homeapp/wep/m/retrieveMain.xx";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Header.Add("User-Agent", NhisSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        private string Edi_BusinessSignLOGIN_Do(string ediappsessionidvalue, string signedmsg)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private Dictionary<string, string> Edi_GetFirmSym(string retrieveMainResponseText)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private void Edi_LoginChange(string firmSym, string unitFirmSym, string mdtFirmNm, string mdtFirmMgmtNo)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private Dictionary<string, object> Edi_IsFirmCompany(string firmSym, string unitFirmSym, string srchType, string mdtFirmMgmtNo, string mdtFirmNm)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string Edi_BusinessChangeLogin(string firmSym, string unitFirmSym, string firmNm, string firmMgmtNo)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

    }
}
