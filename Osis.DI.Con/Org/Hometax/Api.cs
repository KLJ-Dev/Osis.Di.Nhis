using System;
using Osis.DI.Con.Common;
using Osis.DI.Con.Hometax.Common;

namespace Osis.DI.Con.Hometax
{
    [Api("HOMETAX")]
    public static class Api
    {
        /// <summary>
        /// 공통 Con.Api.ExecuteApi가 [Api("HOMETAX")]를 통해 찾아 호출하는 HOMETAX 진입점.
        /// [Service]에서 NeedLogin 값을 읽고, 필요한 경우 LOGIN을 먼저 실행한다.
        /// 동일한 AuthManager를 LOGIN과 본 서비스에 전달하여 HTTP 세션/쿠키를 공유한다.
        /// </summary>
        public static Result Execute(string svcCd, ParameterList parameters)
        {
            if (string.IsNullOrWhiteSpace(svcCd))
                throw new ArgumentException("서비스 코드가 필요합니다.", "svcCd");
            if (parameters == null)
                throw new ArgumentNullException("parameters");

            // 서비스 클래스의 [Service("HOMETAX", "서비스코드", NeedLogin)] 메타데이터 조회.
            // 이 시점에는 WETC_110 등 서비스 객체가 아직 생성되지 않는다.
            ServiceAttribute serviceInfo = Osis.DI.Con.Api.GetServiceAttribute("HOMETAX", svcCd);
            AuthManager auth = new AuthManager();

            // LOGIN 자체는 NeedLogin=false이므로 중복 호출하지 않는다.
            if (serviceInfo.NeedLogin)
            {
                IService login = Osis.DI.Con.Api.GetSvcInfo("HOMETAX", "LOGIN", auth);
                Result loginResult = login.workFlow.Execute(parameters);
                if (loginResult == null || !loginResult.success)
                    return loginResult ?? new Result
                    {
                        orgCd = "HOMETAX", svcCd = "LOGIN", success = false,
                        data = "LOGIN 서비스가 결과를 반환하지 않았습니다."
                    };
            }

            IService target = Osis.DI.Con.Api.GetSvcInfo("HOMETAX", svcCd, auth);
            return target.workFlow.Execute(parameters);
        }
    }
}
