using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Osis.DI.Con.Common;
using Osis.DI.Con.Nhis.Common;
using Osis.DI.Tools.SSV;

namespace Osis.DI.Con.Nhis
{
    public partial class WETC_115
    {
        // 기존 WETC_115 원본에서는 BMBB_020과 BMBB_040S01을 고정 사용.
        // WETC_111의 BMBB_320 조회 조건과 다르므로 실제 업무 HAR 확인 전까지 임의 변경 금지.
        private const string LegacyDetailFormCode = "BMBB_020";

        internal List<string> QueryDetails(NhisDocumentQueryContext context, IEnumerable<DataRow> rows)
        {
            if (context == null) throw new ArgumentNullException("context");
            if (rows == null) throw new ArgumentNullException("rows");
            if (!AuthManager.IsLogged())
                throw new InvalidOperationException("로그인 세션이 없습니다.");
            var responses = new List<string>();
            int index = 0;
            foreach (DataRow row in rows)
            {
                index++;
                DataRow currentRow = row;
                var detailResponse = new Work<string>(
                    "문서 " + index + "건의 고지 키로 상세 데이터셋 요청 (BMBB_040S01)", () =>
                        RequestDetail(context, currentRow)).Execute();
                var detailDataset = new Work<DataTable>(
                    "문서 " + index + "건 상세 응답의 ds_ListTemp 데이터셋 확인", () =>
                        ParseDetailRows(detailResponse)).Execute();
                responses.Add(detailResponse);
            }
            return responses;
        }

        /// <summary>
        /// 서비스정의서의 상세 출력 데이터셋(ds_ListTemp)을 검증한다.
        /// 실제 서버의 출력 구조는 업무 HAR가 없어 추가 확인이 필요하다.
        /// </summary>
        internal static DataTable ParseDetailRows(string ssv)
        {
            if (string.IsNullOrWhiteSpace(ssv))
                throw new FormatException("WETC_115 상세조회 응답이 비어 있습니다.");
            var parsedDetail = SsvCsvHelper.SsvToDataSet(ssv);
            var detailRows = parsedDetail.Tables["ds_ListTemp"];
            if (detailRows == null)
                throw new FormatException("WETC_115 상세조회 응답에 ds_ListTemp 데이터셋이 없습니다.");
            return detailRows;
        }

        private static string RowValue(DataRow row, string field)
        {
            if (row == null || row.Table == null || !row.Table.Columns.Contains(field))
                throw new FormatException("ds_list에 필수 상세조회 컬럼이 없습니다: " + field);
            if (row.IsNull(field))
                throw new FormatException("ds_list 상세조회 컬럼 값이 null입니다: " + field);
            return Convert.ToString(row[field]);
        }

        private static string CompanyValue(Dictionary<string, string> map, string field)
        {
            string value;
            if (map == null || !map.TryGetValue(field, out value))
                throw new FormatException("초기화 페이지에 필수 사업장 정보가 없습니다: " + field);
            return value;
        }

        private string RequestDetail(NhisDocumentQueryContext context, DataRow row)
        {
            // 원본 WETC_115.ExecuteForDataRow의 요청 구조를 그대로 이관.
            // Cookie와 사업장 정보는 직전 WETC_110과 동일 AuthManager를 공유.
            var wmon = AuthManager.GetCookieValue("WMONID");
            var xtv = AuthManager.GetCookieValue("XTVID");
            var sso = AuthManager.GetCookieValue("ssotoken");
            var check = AuthManager.GetCookieValue("checkstr");
            var company = context.CompanyInfo;
            var auth = CompanyValue(company, "GV_AUTH");
            var managementNo = CompanyValue(company, "GV_BSLC_MGMT_NO");
            var firm = CompanyValue(company, "GV_FIRM_SYM");
            var unitFirm = CompanyValue(company, "GV_UNIT_FIRM_SYM");
            var mdt = CompanyValue(company, "GV_MDT_CHK_YN");
            var localIp = CompanyValue(company, "GV_LOCALIP");

            var gojiYearMonth = RowValue(row, "GOJI_YYYYMM");
            var gojiSequence = RowValue(row, "GOJI_CHASU");
            var writeSequence = RowValue(row, "WRT_CHASU");
            var duplicateSequence = RowValue(row, "WRT_DUP_SEQ");
            var firmSym = RowValue(row, "FIRM_SYM");
            var unitFirmSym = RowValue(row, "UNIT_FIRM_SYM");
            var nationalFinanceCode = RowValue(row, "NATION_FINANCE_CD");

            // SSV(0x1E, 0x1F, 0x03) 형식과 원본 필드 순서를 유지한다.
            var payload = "SSV:utf-8\u001E" +
                "WMONID=" + wmon + "\u001E" +
                "XTVID=" + xtv + "\u001E" +
                "trustedNetwork=N\u001E" +
                "nxKeyYnW=N\u001E" +
                "astxYn=N\u001E" +
                "_main_user_id_=\u001E" +
                "sabun=\u001E" +
                "ssotoken=" + sso + "\u001E" +
                "mdt_yn=" + mdt + "\u001E" +
                "mdt_firm_sym=" + firm + "\u001E" +
                "mdt_unit_firm_sym=" + unitFirm + "\u001E" +
                "mdt_firm_mgmt_no=" + managementNo + "\u001E" +
                "checkstr=" + check + "\u001E" +
                "lcoalIp=" + localIp + "\u001E" +
                "fsp_action=nDefaultAction\u001E" +
                "fsp_cmd=execute\u001E" +
                "GV_AUTH=" + auth + "\u001E" +
                "GV_PROG_ID=BM::BMBB_020.xfdl\u001E" +
                "fsp_logId=all\u001E" +
                "Dataset:ds_Detail01\u001E" +
                "_RowType_\u001FGOJI_YYYYMM:STRING(6)\u001FGOJI_CHASU:STRING(1)\u001FWRT_CHASU:STRING(10)\u001FWRT_DUP_SEQ:STRING(2)\u001FFIRM_SYM:STRING(8)\u001FUNIT_FIRM_SYM:STRING(3)\u001FNATION_FINANCE_CD:STRING(2)\u001FGUBUN:STRING(1)\u001FDOC_ID:STRING(256)\u001FFIRM_GUBUN:STRING(256)\u001FBSLC_MGMT_NO:STRING(256)\u001FFROM_COUNT:STRING(50)\u001FTO_COUNT:STRING(50)\u001E" +
                "N\u001F" + gojiYearMonth + "\u001F" + gojiSequence + "\u001F" + writeSequence + "\u001F" + duplicateSequence + "\u001F" + firmSym + "\u001F" + unitFirmSym + "\u001F" + nationalFinanceCode + "\u001F\u0003\u001F" + LegacyDetailFormCode + "\u001F7\u001F" + managementNo + "\u001F1\u001F5000\u001E\u001E" +
                "Dataset:fsp_ds_cmd\u001E" +
                "_RowType_\u001FTX_NAME:STRING(100)\u001FTYPE:STRING(10)\u001FSQL_ID:STRING(200)\u001FKEY_SQL_ID:STRING(200)\u001FKEY_INCREMENT:INT(10)\u001FCALLBACK_SQL_ID:STRING(200)\u001FINSERT_SQL_ID:STRING(200)\u001FUPDATE_SQL_ID:STRING(200)\u001FDELETE_SQL_ID:STRING(200)\u001FSAVE_FLAG_COLUMN:STRING(200)\u001FUSE_INPUT:STRING(1)\u001FUSE_ORDER:STRING(1)\u001FKEY_ZERO_LEN:INT(10)\u001FBIZ_NAME:STRING(100)\u001FPAGE_NO:INT(10)\u001FPAGE_SIZE:INT(10)\u001FREAD_ALL:STRING(1)\u001FEXEC_TYPE:STRING(2)\u001FEXEC:STRING(1)\u001FFAIL:STRING(1)\u001FFAIL_MSG:STRING(200)\u001FEXEC_CNT:INT(1)\u001FMSG:STRING(200)\u001E" +
                "N\u001F\u0003\u001FN\u001Fedi/bm:BMBB_040S01\u001F\u001F0\u001F\u001F\u001F\u001F\u001F\u0003\u001F\u0003\u001F\u0003\u001F0\u001F\u001F\u0003\u001F\u0003\u001F\u0003\u001FB\u001F\u0003\u001F\u0003\u001F\u0003\u001F\u0003\u001F\u0003\u001E\u001E";

            return Edi_MainNoXecure(payload);
        }

        private string Edi_MainNoXecure(string body)
        {
            AuthManager.HttpsTool.Url = "https://edi.nhis.or.kr/webedi/MainNoXecure?INPUT_CONTENT=SSV&charset=UTF-8";
            AuthManager.HttpsTool.Body = body;
            AuthManager.HttpsTool.Header.Add("User-Agent", NhisSettings.UserAgent);
            AuthManager.HttpsTool.Header.Add("Accept", "application/xml, application/xhtml+xml, */*");
            AuthManager.HttpsTool.Header.Add("Content-Type", "text/html");
            return AuthManager.HttpsTool.Send();
        }
    }
}
