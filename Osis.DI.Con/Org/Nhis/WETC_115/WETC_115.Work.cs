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
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private string Edi_MainNoXecure(string body)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }
    }
}
