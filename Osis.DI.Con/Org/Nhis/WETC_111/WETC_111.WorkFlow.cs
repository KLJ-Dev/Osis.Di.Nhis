using System;
using System.Data;
using Osis.DI.Con.Common;

namespace Osis.DI.Con.Nhis
{
    public partial class WETC_111
    {
        private WorkFlow CreateWorkFlow()
        {
            return new WorkFlow(input =>
            {
                if (!AuthManager.IsLogged())
                    throw new InvalidOperationException("LOGIN 서비스를 먼저 실행해야 합니다.");

                var documentQuery = new Work<NhisDocumentQueryContext>(
                    "BMBB_320 받은문서 조회 및 WETC_100C02 초기화", () =>
                    new WETC_110(AuthManager).QueryDocuments("BMBB_320",
                        WETC_110.InputValue(input, "PROG_STAT", ""),
                        WETC_110.InputValue(input, "FROM_DATE", ""),
                        WETC_110.InputValue(input, "TO_DATE", ""), true)).Execute();
                var documentRows = new Work<DataTable>(
                    "받은문서 SSV의 ds_list 행·컬럼 구조 확인", () =>
                        ReadReceivedDocumentRows(documentQuery.ListResponse)).Execute();
                var detailService = new Work<WETC_115>(
                    "WETC_115에 문서 목록 행과 동일 로그인 세션 전달", () =>
                    new WETC_115(AuthManager, documentQuery, documentRows.Rows)).Execute();
                var detailResult = new Work<Result>(
                    "WETC_115에서 전달받은 문서별 고지 상세조회 실행", () =>
                    detailService.workFlow.Execute(input)).Execute();
                var combinedResult = new Work<string>(
                    "가입자 고지 상세조회 결과 문자열 반환", () =>
                    documentRows.Rows.Count == 0 ? "받은문서가 존재하지 않습니다." :
                        Convert.ToString(detailResult.data)).Execute();

                return new Result
                {
                    appCd = input.GetValue("APPCD"), orgCd = "NHIS", svcCd = code,
                    success = true, data = combinedResult
                };
            });
        }
    }
}
