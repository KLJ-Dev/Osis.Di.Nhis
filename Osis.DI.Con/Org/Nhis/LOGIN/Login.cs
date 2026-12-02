using Osis.DI.Con.Common;
using Osis.DI.Tools.Https;
using System;

namespace Osis.DI.Con.Nhis
{
    // 로그인 세션마다 생성하고 순차 실행한다. 세션 상태를 static으로 공유하지 않는다.
    [Service("NHIS", "LOGIN", false)]
    public partial class Login : absService
    {
        public override string code
        {
            get { return "LOGIN"; }
        }

        public override ParameterList paramters
        {
            get { return CreateParameters(); }
        }

        public override WorkFlow workFlow
        {
            get { return CreateWorkFlow(); }
        }

        private string certInfo;
        private string certPw;
        private string mdtFirmNm;
        private string mdtFirmMgmtNo;

        private bool isMdt;

        public Common.AuthManager AuthManager { get; private set; }

        // 로그인 작업에서만 사용하는 현재 HTTP 객체의 참조.
        private HttpsTool httpsTool { get { return AuthManager.HttpsTool; } }

        public Login() : this(new Common.AuthManager()) { }

        public Login(Common.AuthManager authManager)
        {
            if (authManager == null) throw new ArgumentNullException("authManager");
            AuthManager = authManager;
        }
    }
}
