using Osis.DI.Con.Common;

namespace Osis.DI.Con.Comwel
{
    public partial class Login
    {
        private WorkFlow CreateWorkFlow()
        {
            // 상세 업무 로직은 공개할 수 없어 생략하였습니다.
            return new WorkFlow(input => new Result
            {
                orgCd = "COMWEL",
                svcCd = code,
                success = false,
                data = "상세 업무 로직은 공개할 수 없어 생략하였습니다."
            });
        }
    }
}
