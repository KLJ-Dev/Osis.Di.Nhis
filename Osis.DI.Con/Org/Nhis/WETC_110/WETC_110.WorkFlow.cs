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
        private WorkFlow CreateWorkFlow()
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            return new WorkFlow(input => new Result
            {
                orgCd = "NHIS",
                svcCd = code,
                success = false,
                data = "상세 업무 로직은 공개할 수 없어 생략하였습니다."
            });
        }

        internal static string InputValue(ParameterList input, string name, string defaultValue)
        {
            string value = input.GetValue(name);
            return string.IsNullOrEmpty(value) ? defaultValue : value;
        }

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
            // 비공개 소스: 상용 업무 실행 로직은 공개 범위에서 제외하였습니다.
            throw new NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }
    }
}
