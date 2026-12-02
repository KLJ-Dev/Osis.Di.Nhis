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
        internal List<string> QueryDetails(NhisDocumentQueryContext context, IEnumerable<DataRow> rows)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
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
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string Edi_MainNoXecure(string body)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }
    }
}
