using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Osis.DI.Tools.Sign;
using Osis.DI.Con.Nps.Common;

namespace Osis.DI.Con.Nps
{
    public partial class Login
    {
        internal static string NormalizeManagementNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("사업장관리번호를 입력해 주세요.");
            string number = value.Trim().Replace("-", "");
            if (!Regex.IsMatch(number, @"\A[0-9]{10,11}\z"))
                throw new ArgumentException("사업장관리번호는 숫자 10자리 또는 11자리여야 합니다.");
            return number.Length == 10 ? number + "0" : number;
        }

        private static string EncodeURIComponent(string value)
        {
            // Match JavaScript encodeURIComponent, including its unescaped punctuation.
            return Uri.EscapeDataString(value).Replace("%21", "!").Replace("%27", "'")
                .Replace("%28", "(").Replace("%29", ")").Replace("%2A", "*");
        }

        private static Dictionary<string, object> ReadObject(string response, string member)
        {
            Dictionary<string, object> root;
            try { root = Osis.DI.Tools.Json.JsonTool.ToMap(response); }
            catch (Exception)
            {
                // Do not put signed data, personal identifiers or raw HTML in exceptions.
                throw new InvalidOperationException("예상한 JSON 응답이 아닙니다. 응답 형식을 확인해 주세요.");
            }
            if (root == null)
                throw new InvalidOperationException("JSON 응답 객체가 비어 있습니다.");
            if (member == null) return root;
            object value;
            if (!root.TryGetValue(member, out value) || !(value is Dictionary<string, object>))
                throw new InvalidOperationException("응답에 " + member + " 객체가 없습니다.");
            return (Dictionary<string, object>)value;
        }

        private static string GetString(Dictionary<string, object> data, string name)
        {
            object value;
            return data.TryGetValue(name, out value) && value != null ? value.ToString() : null;
        }

        private static string RequiredString(Dictionary<string, object> data, string name)
        {
            string value = GetString(data, name);
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException("응답에 " + name + " 값이 없습니다.");
            return value;
        }

        private static void RequireSuccess(Dictionary<string, object> data)
        {
            string status = RequiredString(data, "status");
            if (!string.Equals(status, "C", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("서버가 요청을 승인하지 않았습니다. status=" + status);
        }

        private static void CheckPasswordRequirement(Dictionary<string, object> data)
        {
            string status = RequiredString(data, "status");
            if (string.Equals(status, "E", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("인증서 검증 도중 서버 오류가 발생했습니다.");
            // The site's chkPassWord proceeds directly for non-C/non-E (no record).
            if (!string.Equals(status, "C", StringComparison.OrdinalIgnoreCase)) return;
            bool required = string.Equals(GetString(data, "reqPwd"), "Y", StringComparison.OrdinalIgnoreCase);
            bool hasPassword = string.Equals(GetString(data, "pwd"), "Y", StringComparison.OrdinalIgnoreCase);
            if (required || (hasPassword && GetString(data, "type") == "102"))
                throw new InvalidOperationException(required && !hasPassword
                    ? "NPS 사업장 비밀번호 신규 설정이 필요합니다. 공식 EDI 홈페이지에서 설정해 주세요."
                    : "NPS 추가 사업장 비밀번호 확인이 필요합니다. 현재 로그인 인터페이스는 인증서 비밀번호만 받으므로 공식 EDI 홈페이지에서 로그인해 주세요.");
        }

        private string GetLoginCookie(string name, bool required)
        {
            Cookie cookie = this.httpsTool.CookieTool.GetCookies(new Uri("https://edi.nps.or.kr/"))[name];
            if (cookie == null || string.IsNullOrEmpty(cookie.Value))
            {
                if (required) throw new InvalidOperationException("세션 쿠키가 없습니다: " + name);
                return string.Empty;
            }
            return cookie.Value;
        }

        private void Total_GetSignDataWithVidRandom(string certinfo, string certpw, string signdata, out string sign_msg, out string vidrandom)
        {
            LoginSignTool.CreateNpsSignature(certinfo, certpw, signdata, out sign_msg, out vidrandom);
        }

        //  딱히 역할은 없는데 기본 쿠키 받아오는 용도이다.
        private string NPS_Main()
        {
            try
            {
                string url = "https://edi.nps.or.kr/";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Header.Add("User-Agent", NpsSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
                this.httpsTool.Header.Add("Content-Type", "application/x-www-form-urlencoded;charset=UTF-8");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        //  딱히 역할은 없는데 broadcastEndDate 쿠키 받아오는 용도이다.
        private string NPS_TopBanner_Do()
        {
            try
            {
                string url = "https://edi.nps.or.kr/topBanner.do";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Header.Add("User-Agent", NpsSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "*/*");
                this.httpsTool.Header.Add("Content-Type", "application/x-www-form-urlencoded;charset=UTF-8");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        private string NPS_Get_Nonce()
        {
            try
            {
                string url = "https://edi.nps.or.kr/raonnx/ksbiz/jsp/nonce.jsp";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Header.Add("User-Agent", NpsSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "*/*");
                this.httpsTool.Header.Add("Content-Type", "application/x-www-form-urlencoded;charset=UTF-8");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        private string NPS_Get_Idnum2(string idnum)
        {
            try
            {
                string url = "https://edi.nps.or.kr/getBplcNo.do";
                string body = "bplcMngNo=" + HttpUtility.UrlEncode(idnum);
                
                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", NpsSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "*/*");
                this.httpsTool.Header.Add("Content-Type", "application/x-www-form-urlencoded;charset=UTF-8");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }        

        private string NPS_VidCheck(string idnum, string signedData, string vid, string idnum2)
        {
            try
            {
                string url = "https://edi.nps.or.kr/raondemo/ksbiz/vidcheckAction.jsp";
                string body = "idn=" + HttpUtility.UrlEncode(idnum) +
                    "&ksbizSig=" + HttpUtility.UrlEncode(signedData) +
                    "&ksbizVidRandom=" + HttpUtility.UrlEncode(vid) +
                    "&idn2=" + HttpUtility.UrlEncode(idnum2);

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", NpsSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "application/json, text/javascript,*/*;q=0.01");
                this.httpsTool.Header.Add("Content-Type", "application/x-www-form-urlencoded; charset=UTF-8");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        private string NPS_ChkPassword_Do(string idnum, string uservid, string wediLgnCertSeCd)
        {
            try
            {
                string url = "https://edi.nps.or.kr/chkPassword.do";
                string body = "bplcMngNo=" + HttpUtility.UrlEncode(idnum) +
                    "&userVid=" + HttpUtility.UrlEncode(uservid) +
                    "&wediLgnCertSeCd=" + HttpUtility.UrlEncode(wediLgnCertSeCd);

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", NpsSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "*/*");
                this.httpsTool.Header.Add("Content-Type", "application/x-www-form-urlencoded; charset=UTF-8");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        public string NPS_SignVerify_Do(string idnum, string userVid, string wediLgnCertSeCd)
        {
            try
            {
                string url = "https://edi.nps.or.kr/signVerify.do";
                string body = "bplcMngNo=" + HttpUtility.UrlEncode(idnum) +
                    "&userVid=" + HttpUtility.UrlEncode(userVid) +
                    "&wediLgnCertSeCd=" + HttpUtility.UrlEncode(wediLgnCertSeCd);

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", NpsSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "application/json, text/javascript, */*; q=0.01");
                this.httpsTool.Header.Add("Content-Type", "application/x-www-form-urlencoded; charset=UTF-8");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        private string NPS_GetOHJH0013M1List_Do(string idnum)
        {
            try
            {
                string url = "https://edi.nps.or.kr/OHJH0013M0/getOHJH0013M1List.do";
                string body =
                $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <Root xmlns=""http://www.nexacroplatform.com/platform/dataset"">
	                <Parameters />
	                <Dataset id=""dsSearch"">
		                <ColumnInfo>
			                <Column id=""wediUserId"" type=""STRING"" size=""256"" />
			                <Column id=""ediMsgSndngTypeCd"" type=""STRING"" size=""256"" />
		                </ColumnInfo>
		                <Rows>
			                <Row>
				                <Col id=""wediUserId"">{idnum}</Col>
				                <Col id=""ediMsgSndngTypeCd"">H1</Col>
			                </Row>
		                </Rows>
	                </Dataset>
                </Root>";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", NpsSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "application/xml, text/xml, */*");
                this.httpsTool.Header.Add("Content-Type", "text/xml");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        private string NPS_GetChangeBizList_Do(string wmonid, string clienttimeoffset, string edilatestservertime, string ediexpiresessiontime, string idnum)
        {
            try
            { 
                string url = "https://edi.nps.or.kr/main/getChangeBizList.do";
                string body =
                $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <Root xmlns=""http://www.nexacroplatform.com/platform/dataset"">
	                <Parameters>
		                <Parameter id=""WMONID"">{wmonid}</Parameter>
		                <Parameter id=""broadcastEndDate"">N</Parameter>
		                <Parameter id=""clientTimeOffset"">{clienttimeoffset}</Parameter>
		                <Parameter id=""ediLatestServerTime"">{edilatestservertime}</Parameter>
		                <Parameter id=""ediExpireSessionTime"">{ediexpiresessiontime}</Parameter>
	                </Parameters>
	                <Dataset id=""dsSearch"">
		                <ColumnInfo>
			                <Column id=""wkplGubun"" type=""STRING"" size=""256"" />
			                <Column id=""brno"" type=""STRING"" size=""256"" />
			                <Column id=""bplcMngNo"" type=""STRING"" size=""256"" />
			                <Column id=""pageNo"" type=""INT"" size=""256"" />
			                <Column id=""pagePerCnt"" type=""INT"" size=""256"" />
			                <Column id=""totRowCnt"" type=""INT"" size=""256"" />
			                <Column id=""isRegist"" type=""STRING"" size=""256"" />
			                <Column id=""delYn"" type=""STRING"" size=""256"" />
			                <Column id=""isKakao"" type=""STRING"" size=""256"" />
			                <Column id=""wediAuthrtSeCd"" type=""STRING"" size=""256"" />
			                <Column id=""wediUserId"" type=""STRING"" size=""256"" />
			                <Column id=""msgCtrlId"" type=""STRING"" size=""256"" />
			                <Column id=""srchCombo"" type=""STRING"" size=""256"" />
			                <Column id=""srchContent"" type=""STRING"" size=""256"" />
			                <Column id=""txCode"" type=""STRING"" size=""256"" />
			                <Column id=""authorityCd"" type=""STRING"" size=""256"" />
			                <Column id=""loginType"" type=""STRING"" size=""256"" />
			                <Column id=""checkPw"" type=""STRING"" size=""256"" />
			                <Column id=""branchYn"" type=""STRING"" size=""256"" />
		                </ColumnInfo>
		                <Rows>
			                <Row>
				                <Col id=""bplcMngNo"">{idnum}</Col>
				                <Col id=""pageNo"">1</Col>
				                <Col id=""pagePerCnt"">10</Col>
				                <Col id=""isRegist"">N</Col>
				                <Col id=""delYn"">N</Col>
				                <Col id=""isKakao"">N</Col>
				                <Col id=""wediAuthrtSeCd"">50001</Col>
				                <Col id=""wediUserId"">{idnum}</Col>
				                <Col id=""srchCombo"">rprsBplcNm</Col>
				                <Col id=""checkPw"">105</Col>
			                </Row>
		                </Rows>
	                </Dataset>
                </Root>";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", NpsSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "application/xml, text/xml, */*");
                this.httpsTool.Header.Add("Content-Type", "text/xml");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        private string NPS_GetChangeBizList_Do2(string wmonid, string clienttimeoffset, string edilatestservertime, string ediexpiresessiontime, string idnum, string mgmt_no)//srchContent 에서 이름으로도 할 수 있지만 그냥 관리번호로만 찾자
        {
            try
            {
                string url = "https://edi.nps.or.kr/main/getChangeBizList.do";
                string body =
                $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <Root xmlns=""http://www.nexacroplatform.com/platform/dataset"">
	                    <Parameters>
		                    <Parameter id=""WMONID"">{wmonid}</Parameter>
		                    <Parameter id=""broadcastEndDate"">N</Parameter>
		                    <Parameter id=""clientTimeOffset"">{clienttimeoffset}</Parameter>
		                    <Parameter id=""ediLatestServerTime"">{edilatestservertime}</Parameter>
		                    <Parameter id=""ediExpireSessionTime"">{ediexpiresessiontime}</Parameter>
	                    </Parameters>
	                    <Dataset id=""dsSearch"">
		                    <ColumnInfo>
			                    <Column id=""isKakao"" type=""string"" size=""32"" />
			                    <Column id=""srchCombo"" type=""string"" size=""32"" />
			                    <Column id=""srchContent"" type=""string"" size=""32"" />
			                    <Column id=""loginType"" type=""STRING"" size=""256"" />
			                    <Column id=""authorityCd"" type=""STRING"" size=""256"" />
			                    <Column id=""branchYn"" type=""STRING"" size=""256"" />
			                    <Column id=""wkplGubun"" type=""STRING"" size=""256"" />
			                    <Column id=""wediUserId"" type=""string"" size=""32"" />
			                    <Column id=""totRowCnt"" type=""STRING"" size=""256"" />
			                    <Column id=""delYn"" type=""string"" size=""32"" />
			                    <Column id=""checkPw"" type=""string"" size=""32"" />
			                    <Column id=""ftstBplcMngNo"" type=""string"" size=""32"" />
			                    <Column id=""bplcMngNo"" type=""string"" size=""32"" />
			                    <Column id=""isRegist"" type=""string"" size=""32"" />
			                    <Column id=""pageNo"" type=""int"" size=""4"" />
			                    <Column id=""wediAuthrtSeCd"" type=""string"" size=""32"" />
			                    <Column id=""txCode"" type=""STRING"" size=""256"" />
			                    <Column id=""pagePerCnt"" type=""int"" size=""4"" />
			                    <Column id=""msgCtrlId"" type=""STRING"" size=""256"" />
			                    <Column id=""brno"" type=""STRING"" size=""256"" />
		                    </ColumnInfo>
		                    <Rows>
			                    <Row>
				                    <Col id=""isKakao"">N</Col>
				                    <Col id=""srchCombo"">bplcMngNo</Col>
				                    <Col id=""srchContent"">{mgmt_no}</Col>
				                    <Col id=""wediUserId"">{idnum}</Col>
				                    <Col id=""delYn"">N</Col>
				                    <Col id=""checkPw"">105</Col>
				                    <Col id=""ftstBplcMngNo"">{idnum}</Col>
				                    <Col id=""bplcMngNo"">{idnum}</Col>
				                    <Col id=""isRegist"">N</Col>
				                    <Col id=""pageNo"">1</Col>
				                    <Col id=""wediAuthrtSeCd"">50001</Col>
				                    <Col id=""pagePerCnt"">10</Col>
			                    </Row>
		                    </Rows>
	                    </Dataset>
                    </Root>";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", NpsSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "application/xml, text/xml, */*");
                this.httpsTool.Header.Add("Content-Type", "text/xml");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        public string NPS_ChangeLogin_Do(string bplcMngNo, string branchYn)
        {
            try
            {
                string url = "https://edi.nps.or.kr/main/changeLogin.do";
                string body = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                <Root xmlns=""http://www.nexacroplatform.com/platform"">
                  <Parameters>
                    <!-- Nexacro는 보통 Arguments도 싣지만 이 케이스는 공란으로 보냄 -->
                  </Parameters>
                  <Datasets>
                    <Dataset id=""dsSearch"">
                      <ColumnInfo>
                        <Column id=""bplcMngNo"" type=""STRING"" size=""256""/>
                        <Column id=""branchYn""  type=""STRING"" size=""256""/>
                      </ColumnInfo>
                      <Rows>
                        <Row>
                          <Col id=""bplcMngNo"">{bplcMngNo}</Col>
                          <Col id=""branchYn"">{branchYn}</Col>
                        </Row>
                      </Rows>
                    </Dataset>
                  </Datasets>
                </Root>";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", NpsSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "application/xml, text/xml, */*");
                this.httpsTool.Header.Add("Content-Type", "text/xml");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        public string NPS_GetBplcInfo_Do(string wmonid, string broadcastenddate, string clienttimeoffset, string edilatestservertime, string ediexpiresessiontime, string startdate, string enddate, string bplcMngNo)
        {
            try
            {
                string url = "https://edi.nps.or.kr/comm/getBplcInfo.do";
                string body = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <Root xmlns=""http://www.nexacroplatform.com/platform/dataset"">
	                <Parameters>
		                <Parameter id=""WMONID"">{wmonid}</Parameter>
		                <Parameter id=""broadcastEndDate"">{broadcastenddate}</Parameter>
		                <Parameter id=""clientTimeOffset"">{clienttimeoffset}</Parameter>
		                <Parameter id=""ediLatestServerTime"">{edilatestservertime}</Parameter>
		                <Parameter id=""ediExpireSessionTime"">{ediexpiresessiontime}</Parameter>
	                </Parameters>
	                <Dataset id=""dsSearch"">
		                <ColumnInfo>
			                <Column id=""wediTmpltCd"" type=""STRING"" size=""256"" />
			                <Column id=""startDate"" type=""STRING"" size=""256"" />
			                <Column id=""endDate"" type=""STRING"" size=""256"" />
			                <Column id=""bplcMngNo"" type=""STRING"" size=""256"" />
			                <Column id=""wediusrid"" type=""STRING"" size=""256"" />
			                <Column id=""authorityCd"" type=""STRING"" size=""256"" />
			                <Column id=""wediUserId"" type=""STRING"" size=""256"" />
			                <Column id=""wediSnrSttsCd2"" type=""STRING"" size=""256"" />
		                </ColumnInfo>
		                <Rows>
			                <Row>
				                <Col id=""startDate"">{startdate}</Col>
				                <Col id=""endDate"">{enddate}</Col>
				                <Col id=""bplcMngNo"">{bplcMngNo}</Col>
				                <Col id=""wediusrid"">{bplcMngNo}</Col>
				                <Col id=""wediUserId"">{bplcMngNo}</Col>
			                </Row>
		                </Rows>
	                </Dataset>
                </Root>";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", NpsSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "application/xml, text/xml, */*");
                this.httpsTool.Header.Add("Content-Type", "text/xml");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }
    }
}
