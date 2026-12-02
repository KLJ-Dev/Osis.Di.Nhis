using System;
using Osis.DI.Con.Common;

namespace Osis.DI.Exctr.Common
{
    /// <summary>기관 API 선택과 호출만 담당한다.</summary>
    public static class CommandExecuter
    {
        public static Result Execute(string orgCd, string svcCd, ParameterList parameters)
        {
            if (parameters == null) throw new ArgumentNullException("parameters");
            return Con.Api.ExecuteApi(orgCd, svcCd, parameters);
        }
    }
}
