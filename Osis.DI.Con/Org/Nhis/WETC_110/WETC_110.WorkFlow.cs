using System.Data;
using Osis.DI.Con.Common;

namespace Osis.DI.Con.Nhis
{
    public partial class WETC_110
    {
        private WorkFlow CreateWorkFlow()
        {
            return new WorkFlow(input =>
            {
                var documentQuery = new Work<NhisDocumentQueryContext>(
                    "사업장 문서함 초기화 및 받은문서 목록(ds_list) 조회", () =>
                    QueryDocuments(InputValue(input, "DOCID", "00000000"),
                        InputValue(input, "PROG_STAT", ""),
                        InputValue(input, "FROM_DATE", ""),
                        InputValue(input, "TO_DATE", ""), false)).Execute();
                var documentRows = new Work<DataTable>(
                    "받은문서 응답 SSV에서 ds_list 데이터셋 추출",
                    () => ParseReceivedDocumentRows(documentQuery.ListResponse)).Execute();
                return new Result
                {
                    appCd = input.GetValue("APPCD"), orgCd = "NHIS", svcCd = code,
                    success = true, data = documentQuery.ListResponse
                };
            });
        }
    }
}
