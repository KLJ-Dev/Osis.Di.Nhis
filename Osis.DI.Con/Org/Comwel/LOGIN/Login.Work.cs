using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web;
using Osis.DI.Tools.Sign;
using Osis.DI.Con.Comwel.Common;
namespace Osis.DI.Con.Comwel
{
    public partial class Login
    {
        private static string EscapeJson(string source)
        {
            return HttpUtility.JavaScriptStringEncode(source ?? string.Empty);
        }

        private void GetSignDataWithVid(string certinfo, string certpw, string signdata, string certpem, out string sign_msg, out string vid_msg)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string Total_Comwel_Main()
        {
            try
            {
                string url = "https://total.comwel.or.kr/";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Header.Add("sec-ch-ua", ComwelSettings.SecChUa);
                this.httpsTool.Header.Add("User-Agent", ComwelSettings.UserAgent);
                this.httpsTool.Header.Add("sec-ch-ua-mobile", "?0");
                this.httpsTool.Header.Add("sec-ch-ua-platform", "\"Windows\"");
                this.httpsTool.Header.Add("Upgrade-Insecure-Requests", "1");
                this.httpsTool.Header.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
                this.httpsTool.Header.Add("Sec-Fetch-Site", "none");
                this.httpsTool.Header.Add("Sec-Fetch-Mode", "navigate");
                this.httpsTool.Header.Add("Sec-Fetch-User", "?1");
                this.httpsTool.Header.Add("Sec-Fetch-Dest", "document");
                this.httpsTool.Header.Add("Accept-Encoding", "gzip, deflate, br, zstd");
                this.httpsTool.Header.Add("Accept-Language", "ko-KR,ko;q=0.9,en-US;q=0.8,en;q=0.7");
                this.httpsTool.Header.Add("Host", "total.comwel.or.kr");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        public string Total_InitAnyId()
        {
            try
            {
                string url = "https://total.comwel.or.kr/api/v1/total/bizsupport/public/initAnyId";
                string body = "{\"session\":{\"client_ip\":null,\"ADMIN_SESSION_VO\":null,\"SESSION_VO\":null,\"MENU_ID\":\"undefined\",\"MENU_SER\":\"undefined\"}}";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("Accept", "application/json");
                this.httpsTool.Header.Add("Accept-Encoding", "gzip, deflate, br, zstd");
                this.httpsTool.Header.Add("Accept-Language", "ko,en;q=0.9,en-US;q=0.8");
                this.httpsTool.Header.Add("sec-ch-ua", ComwelSettings.SecChUa);
                this.httpsTool.Header.Add("User-Agent", ComwelSettings.UserAgent);
                this.httpsTool.Header.Add("Content-Type", "application/json;charset=UTF-8");
                this.httpsTool.Header.Add("Cache-Control", "no-cache");
                this.httpsTool.Header.Add("Host", "total.comwel.or.kr");

                return httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        public string Total_SessionCheck(string menuid, string sessionmenuid, string sessionmenu_ser)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string Total_CertEasyLogin_Do(string signed_msg, string vid_msg,  string u_group_fg,string user_group_fg)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string Total_PopSamudaehangList_Do(string admin_fg, string certGroupFlag, string easyLoginFlag, string hoewon_nm, string injungseo_naeyong, string injungseo_yongdo, string minwonin_fg, string npkiLoginFlag, string saeopja_drno, string user_group_fg, string user_rgno)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string Total_Login_Do(string gita_hoewon_nm, string sdg_no, string injungseo_yongdo, string injungseo_naeyong,string saeopja_drno, string easyLoginFlag, string certGroupFlag, string user_group_fg, string hoewon_nm)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }
        // HAR: certEasyLogin → (사무대행기관인 경우 session/login) → selectSession
        // IA와 accessToken은 서버의 이전 로그인 응답에서 얻은 값만 사용한다.
        private string Total_SelectSession_Do(string sessionIa, string sessionAccessToken)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

    }
}
