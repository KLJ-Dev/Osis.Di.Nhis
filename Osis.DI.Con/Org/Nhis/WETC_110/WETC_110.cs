using System;
using Osis.DI.Con.Common;
using Osis.DI.Con.Nhis.Common;

namespace Osis.DI.Con.Nhis
{
    [Service("NHIS", "WETC_110", true)]
    public partial class WETC_110 : IService
    {
        public string code { get { return "WETC_110"; } }
        public ParameterList paramters { get; private set; }
        public WorkFlow workFlow { get; private set; }
        public AuthManager AuthManager { get; private set; }

        // Adapter의 정의 조회용. 로그인하지 않은 상태에서는 실행을 거절한다.
        public WETC_110() : this(new AuthManager()) { }

        public WETC_110(AuthManager authManager)
        {
            if (authManager == null) throw new ArgumentNullException("authManager");
            AuthManager = authManager;
            paramters = CreateParameters();
            workFlow = CreateWorkFlow();
        }
    }
}
