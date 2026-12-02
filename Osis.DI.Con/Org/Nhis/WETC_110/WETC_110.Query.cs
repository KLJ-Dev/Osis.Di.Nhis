using System;
using System.Collections.Generic;
using System.Data;
using Osis.DI.Tools.SSV;
using Osis.DI.Con.Common;

namespace Osis.DI.Con.Nhis
{
    // 한 번 초기화한 HTTP 세션에서 목록 조회와 상세 조회가 공유하는 데이터.
    internal sealed class NhisDocumentQueryContext
    {
        internal string ListResponse { get; private set; }
        internal Dictionary<string, string> CompanyInfo { get; private set; }

        internal NhisDocumentQueryContext(string listResponse, Dictionary<string, string> companyInfo)
        {
            ListResponse = listResponse;
            CompanyInfo = companyInfo;
        }
    }

    public partial class WETC_110
    {
        internal static string InputValue(ParameterList input, string name, string defaultValue)
        {
            string value = input.GetValue(name);
            return string.IsNullOrEmpty(value) ? defaultValue : value;
        }

        // WETC_110 단독 및 WETC_111에서만 문서함 초기화/목록 조회를 공유한다.
        // WETC_115는 여기로 역호출하지 않고 이미 조회된 DataRow만 받는다.
        // runWetc100은 기존 소스에서 호출되지 않던 WETC_100C02를 111에 한해 실행하는 옵션이다.
        /// <summary>
        /// 받은문서 목록 응답의 실제 ds_list. 상세조회에 전달할 원본 컬럼을 유지한다.
        /// 서비스정의서: "2.국민건강보험공단 EDI 입출력" WETC_110 응답.
        /// </summary>
        internal static DataTable ParseReceivedDocumentRows(string ssv)
        {
            if (string.IsNullOrWhiteSpace(ssv))
                throw new FormatException("WETC_110 받은문서 응답이 비어 있습니다.");

            var parsedResponse = SsvCsvHelper.SsvToDataSet(ssv);
            var documentList = parsedResponse.Tables["ds_list"];
            if (documentList == null)
                throw new FormatException("WETC_110 응답에 ds_list 데이터셋이 없습니다.");
            return documentList;
        }

        internal NhisDocumentQueryContext QueryDocuments(string docId, string progStat,
            string fromDate, string toDate, bool runWetc100)
        {
            if (!AuthManager.IsLogged())
                throw new InvalidOperationException("LOGIN 서비스를 먼저 실행해야 합니다.");
            if (string.IsNullOrWhiteSpace(docId)) docId = "00000000";
            docId = docId.ToUpperInvariant();

            var minwonPageResponse = new Work<string>(
                "민원 문서함 화면 진입 및 세션 쿠키 발급", () => Edi_Main_Gubun()).Execute();
            var minwonSessionId = new Work<string>(
                "민원 세션 쿠키(MINWONSESSIONID) 확인", () =>
                    AuthManager.GetCookieValue("MINWONSESSIONID")).Execute();
            var installPageHtml = new Work<string>(
                "문서함 초기화 페이지에서 사업장 정보 HTML 조회", () => Edi_Webedi_Install()).Execute();
            var companyInfo = new Work<Dictionary<string, string>>(
                "초기화 HTML의 사업장 식별값과 인증조건 추출", () => GetComInfo(installPageHtml)).Execute();

            string auth = companyInfo["GV_AUTH"];
            string managementNo = companyInfo["GV_BSLC_MGMT_NO"];
            string firm = companyInfo["GV_FIRM_SYM"];
            string unitFirm = companyInfo["GV_UNIT_FIRM_SYM"];
            string ykiho = DecodeFromUrlEncoding(companyInfo["GV_YKIHO"]);
            string mdt = companyInfo["GV_MDT_CHK_YN"];
            string localIp = companyInfo["GV_LOCALIP"];

            var commonLoginCondition = new Work<string>(
                "사업장 공통 로그인 조건 데이터셋(ds_cond) 조회", () =>
                Edi_Fsp_Cmd_CommonLoginProc(auth, managementNo, firm, unitFirm, ykiho)).Execute();
            var wmon = new Work<string>(
                "문서함 공통 요청용 WMONID 쿠키 조회", () => AuthManager.GetCookieValue("WMONID")).Execute();
            var xtv = AuthManager.GetCookieValue("XTVID");
            var sso = AuthManager.GetCookieValue("ssotoken");
            var check = AuthManager.GetCookieValue("checkstr");
            var commonInitializationCompleted = new Work<bool>(
                "문서함 공통 초기화(WETZ_001S99) 수행", () =>
            {
                Edi_Fsp_Cmd_Execute00(wmon, xtv, localIp, sso, mdt,
                    firm, unitFirm, managementNo, check, auth);
                return true;
            }).Execute();
            var businessInfoDataset = new Work<string>(
                "사업장 상세정보 데이터셋(ds_Si4nFirmInfo) 조회", () =>
                Edi_Fsp_Cmd_SI4INFO_001(wmon, xtv, localIp, sso, mdt,
                    firm, unitFirm, managementNo, check, auth, commonLoginCondition)).Execute();

            if (runWetc100)
            {
                // 사용자가 요청한 연결. 다만 제공된 HAR에는 이 업무 요청이 없어 실제 필요성 미검증.
                var wetc100Initialized = new Work<bool>(
                    "문서함 보조 초기화(WETC_100C02) 실행", () =>
                {
                    Edi_Fsp_Cmd_Execute01(wmon, xtv, localIp, sso, mdt,
                        firm, unitFirm, managementNo, check, auth);
                    return true;
                }).Execute();
            }

            var receivedDocumentResponse = new Work<string>(
                "문서 유형·상태·기간으로 받은문서 목록(ds_list) 조회", () =>
                Edi_Fsp_Cmd_Execute02(wmon, xtv, localIp, sso, mdt,
                    firm, unitFirm, managementNo, check, auth,
                    docId, progStat, fromDate, toDate, businessInfoDataset)).Execute();
            return new NhisDocumentQueryContext(receivedDocumentResponse, companyInfo);
        }
    }
}
