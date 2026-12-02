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
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private static void CheckPasswordRequirement(Dictionary<string, object> data)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string GetLoginCookie(string name, bool required)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private void Total_GetSignDataWithVidRandom(string certinfo, string certpw, string signdata, out string sign_msg, out string vidrandom)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        //  딱히 역할은 없는데 기본 쿠키 받아오는 용도이다.
        private string NPS_Main()
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        //  딱히 역할은 없는데 broadcastEndDate 쿠키 받아오는 용도이다.
        private string NPS_TopBanner_Do()
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string NPS_Get_Nonce()
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string NPS_Get_Idnum2(string idnum)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }        

        private string NPS_VidCheck(string idnum, string signedData, string vid, string idnum2)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string NPS_ChkPassword_Do(string idnum, string uservid, string wediLgnCertSeCd)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        public string NPS_SignVerify_Do(string idnum, string userVid, string wediLgnCertSeCd)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string NPS_GetOHJH0013M1List_Do(string idnum)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string NPS_GetChangeBizList_Do(string wmonid, string clienttimeoffset, string edilatestservertime, string ediexpiresessiontime, string idnum)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string NPS_GetChangeBizList_Do2(string wmonid, string clienttimeoffset, string edilatestservertime, string ediexpiresessiontime, string idnum, string mgmt_no)//srchContent 에서 이름으로도 할 수 있지만 그냥 관리번호로만 찾자
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        public string NPS_ChangeLogin_Do(string bplcMngNo, string branchYn)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        public string NPS_GetBplcInfo_Do(string wmonid, string broadcastenddate, string clienttimeoffset, string edilatestservertime, string ediexpiresessiontime, string startdate, string enddate, string bplcMngNo)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }
    }
}
