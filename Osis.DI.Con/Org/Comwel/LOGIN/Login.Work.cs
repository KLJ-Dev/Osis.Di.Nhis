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
            LoginSignTool.CreateComwelSignature(certinfo, certpw, signdata, certpem, id_num, out sign_msg, out vid_msg);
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
            //  GWANRI_NO: 입력되어진 관리번호
            //  JOHOE_FG: 조회구분 : 0(산재&&고용) ,1(산재||고용), 2(산재), 3(고용)
            //  SJ_SDG_NO: 사무대행관리번호
            //  GY_SDG_NO: 사무대행관리번호
            try
            {
                string url = "https://total.comwel.or.kr/api/v1/total/bizsupport/public/sessionCheck";
                string body = "{\"MENU_ID\":\"" + EscapeJson(menuid) + "\",\"session\":{\"client_ip\":null,\"ADMIN_SESSION_VO\":null,\"SESSION_VO\":null,\"MENU_ID\":\"" + EscapeJson(sessionmenuid) + "\",\"MENU_SER\":\"" + EscapeJson(sessionmenu_ser) + "\"}}";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("sec-ch-ua-platform", "\"Windows\"");
                this.httpsTool.Header.Add("X-Custom-Header-ia", this.ia);
                this.httpsTool.Header.Add("xAction", "/api/v1/total/bizsupport/public/sessionCheck");
                this.httpsTool.Header.Add("sec-ch-ua", ComwelSettings.SecChUa);
                this.httpsTool.Header.Add("User-Agent", ComwelSettings.UserAgent); ;
                this.httpsTool.Header.Add("LOGIN_ADMIN_IP", "undefined");
                this.httpsTool.Header.Add("sec-ch-ua-mobile", "?0");
                this.httpsTool.Header.Add("submissionid", "mf_sbm_sessionCheck");
                this.httpsTool.Header.Add("client_ip", "null");
                this.httpsTool.Header.Add("Accept", "application/json");
                this.httpsTool.Header.Add("Content-Type", "application/json;charset=UTF-8");
                this.httpsTool.Header.Add("Origin", "https://total.comwel.or.kr");
                this.httpsTool.Header.Add("Sec-Fetch-Site", "same-origin");
                this.httpsTool.Header.Add("Sec-Fetch-Mode", "cors");
                this.httpsTool.Header.Add("Sec-Fetch-Dest", "empty");
                this.httpsTool.Header.Add("Referer", "https://total.comwel.or.kr/");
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

        private string Total_CertEasyLogin_Do(string signed_msg, string vid_msg,  string u_group_fg,string user_group_fg)
        {
            try
            {
                string url = "https://total.comwel.or.kr/api/v1/total/bizsupport/member/public/certEasyLogin";
                string body =
                    "{\"signed_msg\":\"" + EscapeJson(signed_msg) + "\"," +
                    "\"user_group_fg\":\"" + EscapeJson(user_group_fg) + "\"," +
                    "\"MENU_ID\":\"10051007\"," +
                    "\"vid_msg\":\"" + EscapeJson(vid_msg) + "\"," +
                    "\"u_group_fg\":\"" + EscapeJson(u_group_fg) + "\"," +
                    "\"ssob\":\"\"," +
                    "\"extb\":\"\"," +
                    "\"tag\":\"\"," +
                    "\"gotoMenuId\":\"\"," +
                    "\"simpleAuthKey\":\"\"," +
                    "\"session\":{\"client_ip\":null," +
                    "\"ADMIN_SESSION_VO\":null," +
                    "\"SESSION_VO\":null," +
                    "\"MENU_ID\":\"undefined\"," +
                    "\"MENU_SER\":\"undefined\"}}";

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

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        private string Total_PopSamudaehangList_Do(string admin_fg, string certGroupFlag, string easyLoginFlag, string hoewon_nm, string injungseo_naeyong, string injungseo_yongdo, string minwonin_fg, string npkiLoginFlag, string saeopja_drno, string user_group_fg, string user_rgno)
        {
            try
            {
                string url = "https://total.comwel.or.kr/api/v1/total/bizsupport/session/public/popSamudaehangList";
                string body = "{\"INJEUNGSEO_NAEYONG\":\"" + EscapeJson(injungseo_naeyong) + "\"," +
                    "\"INJEUNGSEO_YONGDO\":\"" + EscapeJson(injungseo_yongdo) + "\"," +
                    "\"MINWONIN_FG\":\"" + EscapeJson(minwonin_fg) + "\"," +
                    "\"npkiLoginFlag\":\"" + EscapeJson(npkiLoginFlag) + "\"," +
                    "\"USER_RGNO\":\"\"," +
                    "\"SAEOPJA_DRNO\":\"" + EscapeJson(saeopja_drno) + "\"," +
                    "\"easyLoginFlag\":\"" + EscapeJson(easyLoginFlag) + "\"," +
                    "\"USER_GROUP_FG\":\"" + EscapeJson(user_group_fg) + "\"," +
                    "\"certGroupFlag\":\"" + EscapeJson(certGroupFlag) + "\"," +
                    "\"HOEWON_NM\":\"" + EscapeJson(hoewon_nm) + "\"," +
                    "\"ADMIN_FG\":\"\"," +
                    "\"session\":{\"client_ip\":null,\"ADMIN_SESSION_VO\":null,\"SESSION_VO\":null,\"MENU_ID\":\"undefined\",\"MENU_SER\":\"undefined\"}}";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url; 
                this.httpsTool.Body = body;

                this.httpsTool.Header.Add("sec-ch-ua-platform", "\"Windows\"");
                this.httpsTool.Header.Add("xAction", "/api/v1/total/bizsupport/session/public/popSamudaehangList");
                this.httpsTool.Header.Add("sec-ch-ua", ComwelSettings.SecChUa);
                this.httpsTool.Header.Add("User-Agent", ComwelSettings.UserAgent);
                this.httpsTool.Header.Add("LOGIN_ADMIN_IP", "undefined");
                this.httpsTool.Header.Add("sec-ch-ua-mobile", "?0");
                this.httpsTool.Header.Add("submissionid", "mf_wfm_content_samudaehang_list_wframe_sbm_samudaehang_login_admin");
                this.httpsTool.Header.Add("client_ip", "null");
                this.httpsTool.Header.Add("Accept", "application/json");
                this.httpsTool.Header.Add("Content-Type", "application/json;charset=UTF-8");
                this.httpsTool.Header.Add("Origin", "https://total.comwel.or.kr");
                this.httpsTool.Header.Add("Sec-Fetch-Site", "same-origin");
                this.httpsTool.Header.Add("Sec-Fetch-Mode", "cors");
                this.httpsTool.Header.Add("Sec-Fetch-Dest", "empty");
                this.httpsTool.Header.Add("Referer", "https://total.comwel.or.kr/");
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

        private string Total_Login_Do(string gita_hoewon_nm, string sdg_no, string injungseo_yongdo, string injungseo_naeyong,string saeopja_drno, string easyLoginFlag, string certGroupFlag, string user_group_fg, string hoewon_nm)
        {
            try
            {
                string url = "https://total.comwel.or.kr/api/v1/total/bizsupport/session/public/login";
                string body = "{\"MINWONIN_ID\":\"\"," +
                    "\"GITA_HOEWON_NM\":\"" + EscapeJson(gita_hoewon_nm) + "\"," +
                    "\"GWANRI_NO\":\"" + EscapeJson(sdg_no) + "\"," +
                    "\"gubunCd\":\"\"," +
                    "\"INJEUNGSEO_YN\":\"Y\"," +
                    "\"INJEUNGSEO_YONGDO\":\"" + EscapeJson(injungseo_yongdo) + "\"," +
                    "\"INJEUNGSEO_NAEYONG\":\"" + EscapeJson(injungseo_naeyong) + "\"," +
                    "\"USER_RGNO\":\"\"," +
                    "\"SAEOPJA_DRNO\":\"" + EscapeJson(saeopja_drno) + "\"," +
                    "\"easyLoginFlag\":\"" + EscapeJson(easyLoginFlag) + "\"," +
                    "\"certGroupFlag\":\"" + EscapeJson(certGroupFlag) + "\"," +
                    "\"USER_GROUP_FG\":\"" + EscapeJson(user_group_fg) + "\"," +
                    "\"HOEWON_NM\":\"" + EscapeJson(hoewon_nm) + "\"," +
                    "\"ADMIN_FG\":\"\"," +
                    "\"YOCHEONGJA_NM\":\"\"," +
                    "\"YOCHEONG_PATH_CD\":\"\"," +
                    "\"MINWON_SAYU\":\"\"," +
                    "\"YOCHEONG_DT\":\"\"," +
                    "\"session\":{\"client_ip\":null,\"ADMIN_SESSION_VO\":null,\"SESSION_VO\":null,\"MENU_ID\":\"undefined\",\"MENU_SER\":\"undefined\"}}";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url; 
                this.httpsTool.Body = body;

                this.httpsTool.Header.Add("sec-ch-ua-platform", "\"Windows\"");
                this.httpsTool.Header.Add("xAction", "/api/v1/total/bizsupport/session/public/login");
                this.httpsTool.Header.Add("sec-ch-ua", ComwelSettings.SecChUa);
                this.httpsTool.Header.Add("LOGIN_ADMIN_IP", "undefined");
                this.httpsTool.Header.Add("sec-ch-ua-mobile", "?0");
                this.httpsTool.Header.Add("submissionid", "mf_wfm_content_samudaehang_list_wframe_sbm_login");
                this.httpsTool.Header.Add("client_ip", "null");
                this.httpsTool.Header.Add("User-Agent", ComwelSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "application/json");
                this.httpsTool.Header.Add("Content-Type", "application/json;charset=UTF-8");
                this.httpsTool.Header.Add("Origin", "https://total.comwel.or.kr");
                this.httpsTool.Header.Add("Sec-Fetch-Site", "same-origin");
                this.httpsTool.Header.Add("Sec-Fetch-Mode", "cors");
                this.httpsTool.Header.Add("Sec-Fetch-Dest", "empty");
                this.httpsTool.Header.Add("Referer", "https://total.comwel.or.kr/");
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
        // HAR: certEasyLogin → (사무대행기관인 경우 session/login) → selectSession
        // IA와 accessToken은 서버의 이전 로그인 응답에서 얻은 값만 사용한다.
        private string Total_SelectSession_Do(string sessionIa, string sessionAccessToken)
        {
            if (string.IsNullOrWhiteSpace(sessionIa) || string.IsNullOrWhiteSpace(sessionAccessToken))
                throw new InvalidOperationException("COMWEL 세션 선택에 사용할 로그인 토큰이 없습니다.");

            const string action = "/api/v1/total/bizsupport/uisession/public/selectSession";
            this.httpsTool.Url = "https://total.comwel.or.kr" + action;
            this.httpsTool.Body = "{\"clientType\":\"web\",\"accessToken\":\"" +
                EscapeJson(sessionAccessToken) + "\"}";
            this.httpsTool.Header.Add("X-Custom-Header-ia", sessionIa);
            this.httpsTool.Header.Add("xAction", action);
            this.httpsTool.Header.Add("Accept", "application/json");
            this.httpsTool.Header.Add("Content-Type", "application/json;charset=UTF-8");
            this.httpsTool.Header.Add("Origin", "https://total.comwel.or.kr");
            this.httpsTool.Header.Add("Referer", "https://total.comwel.or.kr/");
            this.httpsTool.Header.Add("User-Agent", ComwelSettings.UserAgent);
            return this.httpsTool.Send();
        }

    }
}
