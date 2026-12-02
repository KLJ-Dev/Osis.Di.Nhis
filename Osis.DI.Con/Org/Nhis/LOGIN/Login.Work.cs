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
            string sign = string.Empty;
            try
            {
                byte[] signBytes = null;

                // 1) serial 얻어오기
                string serialHex = string.Empty;
                string certExt = Path.GetExtension(certinfo).ToLowerInvariant();
                if (certExt == ".pfx" || certExt == ".p12")
                {
                    serialHex = Tools.Sign.SignTool.GetSerialNumber(certinfo, certpw, true);
                }
                else if (certExt == ".der")
                {
                    serialHex = Tools.Sign.SignTool.GetSerialNumber(certinfo, true);
                }

                // 2) yyyyMMddHHmmss 형식의 현재 시간
                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");

                // 3) pkcEncSsn 값 전자서명
                if (certExt == ".pfx" || certExt == ".p12")
                {
                    if (SignTool.VerifyPfxPassword(certinfo, certpw))
                    {
                        signBytes = SignTool.SignDataCmsWithPfx(certinfo, certpw, signdata);
                    }
                    else
                    {
                        throw new Exception("비밀번호가 옳지 않습니다.");
                    }

                }
                else if (certExt == ".der")
                {
                    string priPath = Osis.DI.Tools.Sign.SignTool.FindKeyFile(certinfo, certpw);
                    if (SignTool.VerifyPrivateKeyPassword(priPath, certpw))
                    {
                        if (SignTool.IsKeyPairMatch(certinfo, priPath, certpw))
                        {
                            signBytes = SignTool.SignDataCms(certinfo, priPath, certpw, signdata);
                        }
                        else
                        {
                            throw new Exception("공개키와 개인키의 짝이 맞지 않습니다.");
                        }
                    }
                    else
                    {
                        throw new Exception("비밀번호가 옳지 않습니다.");
                    }
                }

                //  서명값은 hex로 변경한다.
                sign = BitConverter.ToString(signBytes).Replace("-", "");
            }
            catch
            {
                throw;
            }
            sign_msg = sign;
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
            try
            {
                string url = "https://edi.nhis.or.kr/homeapp/wep/login/businessSignLogin.xx;EDIAPPSESSIONID=" + ediappsessionidvalue;
                string body = $"signedMsg={signedmsg}";

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", NhisSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
                this.httpsTool.Header.Add("Content-Type", "application/x-www-form-urlencoded");

                return this.httpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        private Dictionary<string, string> Edi_GetFirmSym(string retrieveMainResponseText)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            string formId = "trxWepM001VO";

            string formRegex = $"<form\\s+[^>]*id=[\"']{formId}[\"'][^>]*>(.*?)</form>";
            Match formMatch = Regex.Match(retrieveMainResponseText, formRegex, RegexOptions.Singleline);

            if (formMatch.Success)
            {
                string formContent = formMatch.Groups[1].Value;

                string inputRegex = "<input\\s+[^>]*id=[\"']([^\"']*)[\"']\\s+name=[\"']([^\"']*)[\"'][^>]*value=[\"']([^\"']*)[\"'][^>]*>";
                MatchCollection inputMatches = Regex.Matches(formContent, inputRegex);

                foreach (Match inputMatch in inputMatches)
                {
                    string name = inputMatch.Groups[2].Value;
                    string value = inputMatch.Groups[3].Value;

                    if (name == "firmSym" || name == "unitFirmSym")
                    {
                        result[name] = value;
                    }
                }
            }
            else
            {
                throw new Exception("form 에서 firmSym 태그를 찾을 수 없습니다.");
            }

            return result;
        }

        private void Edi_LoginChange(string firmSym, string unitFirmSym, string mdtFirmNm, string mdtFirmMgmtNo)
        {
            try
            {
                string srchType = "";

                if (string.IsNullOrEmpty(mdtFirmNm) && string.IsNullOrEmpty(mdtFirmMgmtNo))
                {
                    throw new Exception("mdtFirmNm and mdtFirmMgmtNo are null!");
                }

                // 관리번호로 검색하는게 더 정확하므로 가능하면 관리번호 우선주의로 간다.

                if (!string.IsNullOrEmpty(mdtFirmMgmtNo)) // 관리번호 존재여부부터 판단
                {
                    srchType = "STR07";
                    mdtFirmMgmtNo = mdtFirmMgmtNo.Replace(" ", "");// 빈칸 제거
                }
                else if (!string.IsNullOrEmpty(mdtFirmNm)) //관리자번호가 없을 경우 사업장명으로 검색한다.
                {
                    srchType = "STR06";
                }
                else
                {
                    throw new Exception("수임업체 로그인 변경은 mdtFirmMgmtNo 와 mdtFirmNm가 포함되어야 합니다.");
                }

                //  근데 아마 사업장명으로만 검색하지 않을지 싶다. 귀찮으니까

                // 6.1. 로그인된 위임업체에 등록된 위임업체인지 확인하고,
                Dictionary<string, object> infoFirmCompany = Edi_IsFirmCompany(
                    firmSym,
                    unitFirmSym,
                    srchType,
                    mdtFirmMgmtNo,
                    mdtFirmNm
                    );

                bool isFirmCompany = Convert.ToBoolean(infoFirmCompany["boolean"]);

                if (isFirmCompany)
                {
                    // 6.2. 위임업체가 맞다면 그 위임업체 화면으로 로그인(맞는 표현인지 모르겠다.)
                    string mdtFirmSym = Convert.ToString(infoFirmCompany["mdt_firm_sym"]);
                    string mdtUnitFirmSym = Convert.ToString(infoFirmCompany["mdt_unit_firm_sym"]);
                    this.mdtFirmNm = Convert.ToString(infoFirmCompany["mdt_firm_nm"]);
                    this.mdtFirmMgmtNo = Convert.ToString(infoFirmCompany["mdt_firm_mgmt_no"]);

                    Edi_BusinessChangeLogin(
                        mdtFirmSym,
                        mdtUnitFirmSym,
                        this.mdtFirmNm,
                        this.mdtFirmMgmtNo);
                    Edi_RetrieveMain_XX(); // 메인 호출
                }
                else
                {
                    throw new Exception("해당 위임업체가 존재하지 않습니다. 회사이름 혹은 수임여부를 확인해주세요.");
                }
            }
            catch
            {
                throw;
            }
        }

        private Dictionary<string, object> Edi_IsFirmCompany(string firmSym, string unitFirmSym, string srchType, string mdtFirmMgmtNo, string mdtFirmNm)
        {
            var result = new Dictionary<string, object>();

            string sfirmsym = firmSym;
            string sunitfirmsym = unitFirmSym;
            string srchtype = srchType;
            string mdtfirmmgmtno = mdtFirmMgmtNo;
            string mdtfirmnm = mdtFirmNm;

            try
            {
                string url = "https://edi.nhis.or.kr/homeapp/wep/m/retrieveFirmList.do";
                string body = string.Empty;

                switch (srchtype)
                {
                    case "STR06":
                        body = $"no=4&cPage=1&STR02={sfirmsym}&STR03={sunitfirmsym}&STR08=&LONG81=0&srchType={srchtype}&srchText={Uri.EscapeDataString(mdtfirmnm)}";
                        break;
                    case "STR07":
                        body = $"no=4&cPage=1&STR02={sfirmsym}&STR03={sunitfirmsym}&STR08=&LONG81=0&srchType={srchtype}&srchText={mdtfirmmgmtno}";
                        break;
                }

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", NhisSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
                this.httpsTool.Header.Add("Content-Type", "application/x-www-form-urlencoded");

                string response = this.httpsTool.Send();

                // 정상적으로 위임업체로 등록되었다면 반환된 html string에서 다음과 같은 태그가 존재한다.
                //<td><a href="#" onclick="fn_firmChang('1','','72051904','000','주식회사수지라','91921311451');">주식회사수지라</a></td>

                // fn_firmChang 함수의 매개변수를 추출하는 정규식 패턴
                // 특정 summary 값을 가진 테이블만 추출
                string targetSummary = "이 표는 사업자 목록 전체 항목을 나타내고 있습니다."; // 공백 제거하는 등 더 정밀해야 하는 것 아닌가?
                string tableRegex = $"<table\\s+summary=['\"]{targetSummary}['\"][^>]*>(.*?)</table>";
                Match tableMatch = Regex.Match(response, tableRegex, RegexOptions.Singleline);

                // 테이블이 존재하는 경우
                if (tableMatch.Success)
                {
                    string tdRegex = "<td><a\\s+href=\"#\"\\s+onclick=\"fn_firmChang\\((.*?)\\);\">(.*?)</a></td>";
                    string tableContent = tableMatch.Groups[1].Value;
                    MatchCollection tdMatches = null;

                    switch (srchtype)
                    {
                        case "STR06":// 사업장명만으로 검색한 경우
                            /* 만약 업체명이 
                             * "주식회사라온이엔지/상용/상도동 지역주택조합 주상복합 신축사업 중 방수공사" 와
                             * "주식회사라온이엔지/일용/상도동 지역주택조합 주상복합 신축사업 중 방수공사"
                             * 두개가 있는데 대충 주식회사라온이엔지만 검색했다.
                             * 그럼 tableMatch.Success에서 tableMatch가 두 세개 나올거다. 
                             * 거기서 맨 처음꺼를 선택하면 안되고, 이름 제대로 입력해서 완전히 동일한 이름을 쳐줘야 있다고 해줘야 한다.
                             * 띄어쓰기 필요없으니 공단에 표시되는 이름 그대로 가지고 있으면 된다.
                             */
                            // 테이블 내용에서 td와 a 태그 추출

                            tdMatches = Regex.Matches(tableContent, tdRegex);

                            foreach (Match tdMatch in tdMatches)
                            {
                                string onclickParameters = tdMatch.Groups[1].Value; // onclick 함수의 매개변수들
                                string companyName = tdMatch.Groups[2].Value;       // 회사명 (a 태그의 텍스트)

                                string normarlizeMdtfirmnm = mdtfirmnm.Replace(" ", "");
                                string normarlizeCompanyName = companyName.Replace(" ", "");

                                if (!normarlizeMdtfirmnm.Equals(normarlizeCompanyName))//공단에 등록된 회사명과 글자 일치하지 않으면 패스
                                {
                                    throw new Exception($"관리번호 회사명:{companyName}\r\n입력된 회사명:{mdtfirmnm}");
                                }

                                // 매개변수 문자열을 배열로 변환
                                string[] parametersArray = onclickParameters.Split(new[] { "','" }, StringSplitOptions.None);
                                for (int i = 0; i < parametersArray.Length; i++)
                                {
                                    parametersArray[i] = parametersArray[i].Trim('\'');
                                }

                                string mdt_firm_sym = parametersArray[2];
                                string mdt_unit_firm_sym = parametersArray[3];
                                string mdt_firm_nm = parametersArray[4];
                                string mdt_firm_mgmt_no = parametersArray[5];

                                result["boolean"] = true;
                                result["mdt_firm_sym"] = mdt_firm_sym;
                                result["mdt_unit_firm_sym"] = mdt_unit_firm_sym;
                                result["mdt_firm_nm"] = mdt_firm_nm;
                                result["mdt_firm_mgmt_no"] = mdt_firm_mgmt_no;

                                return result;
                            }
                            break;
                        /* 
                           관리번호로 검색한 경우 -> 보통 한번에 나온다. 관리번호가 겹칠일은 없기 때문에.
                           따라서 상호명과의 비교는 불필요
                        */
                        case "STR07":

                            // 테이블 내용에서 td와 a 태그 추출
                            tdMatches = Regex.Matches(tableContent, tdRegex);

                            foreach (Match tdMatch in tdMatches)
                            {
                                string onclickParameters = tdMatch.Groups[1].Value; // onclick 함수의 매개변수들

                                // 매개변수 문자열을 배열로 변환
                                string[] parametersArray = onclickParameters.Split(new[] { "','" }, StringSplitOptions.None);
                                for (int i = 0; i < parametersArray.Length; i++)
                                {
                                    parametersArray[i] = parametersArray[i].Trim('\'');
                                }

                                string mdt_firm_sym = parametersArray[2];
                                string mdt_unit_firm_sym = parametersArray[3];
                                string mdt_firm_nm = parametersArray[4];
                                string mdt_firm_mgmt_no = parametersArray[5];

                                result["boolean"] = true;
                                result["mdt_firm_sym"] = mdt_firm_sym;
                                result["mdt_unit_firm_sym"] = mdt_unit_firm_sym;
                                result["mdt_firm_nm"] = mdt_firm_nm;
                                result["mdt_firm_mgmt_no"] = mdt_firm_mgmt_no;

                                return result;
                            }
                            break;
                    }
                }

                // 만약 찾는 위임업체가 없는 경우 false 반환...해당 경우에 대한 예외처리는 호출 메서드에 명시되어 있다.
                result["boolean"] = false;
                return result;
            }
            catch
            {
                throw;
            }
        }

        private string Edi_BusinessChangeLogin(string firmSym, string unitFirmSym, string firmNm, string firmMgmtNo)
        {
            try
            {
                string url = "https://edi.nhis.or.kr/homeapp/wep/login/businessChangeLogin.xx";
                string body = "loginGubun=1&" +
                                 "userId=&" +
                                 "firmSym=" + firmSym + "&" +
                                 "unitFirmSym=" + unitFirmSym + "&" +
                                 "firmNm=" + Uri.EscapeDataString(firmNm) + "&" +
                                 "firmMgmtNo=" + firmMgmtNo;

                // 원문 헤더 그대로 반영
                this.httpsTool.Url = url;
                this.httpsTool.Body = body;
                this.httpsTool.Header.Add("User-Agent", NhisSettings.UserAgent);
                this.httpsTool.Header.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
                this.httpsTool.Header.Add("Content-Type", "application/x-www-form-urlencoded");

                return this.httpsTool.Send();
            }
            catch { throw; }
        }

    }
}
