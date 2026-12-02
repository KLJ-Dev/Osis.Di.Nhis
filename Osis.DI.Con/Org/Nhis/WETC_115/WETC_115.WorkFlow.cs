using System;
using System.Collections.Generic;
using Osis.DI.Con.Common;

namespace Osis.DI.Con.Nhis
{
    public partial class WETC_115
    {
        private WorkFlow CreateWorkFlow()
        {
            return new WorkFlow(input =>
            {
                if (_documentContext == null || _documentRows == null)
                    throw new InvalidOperationException(
                        "WETC_115는 개발자 전용 상세조회입니다. WETC_110의 문서 행과 사업장 컨텍스트를 먼저 전달해야 합니다.");
                if (!AuthManager.IsLogged())
                    throw new InvalidOperationException("NHIS 로그인 세션이 없습니다.");

                var detailResponses = new Work<List<string>>(
                    "전달받은 ds_list 문서 행별 BMBB_040S01 상세조회",
                    () => QueryDetails(_documentContext, _documentRows)).Execute();

                var combinedDetailResponse = new Work<string>(
                    "문서별 상세 SSV 응답을 기존 반환 형식으로 병합",
                    () => string.Join(Environment.NewLine + Environment.NewLine,
                        detailResponses.ToArray())).Execute();

                return new Result
                {
                    appCd = input.GetValue("APPCD"),
                    orgCd = "NHIS", svcCd = code,
                    success = true, data = combinedDetailResponse
                };
            });
        }
    }
}
