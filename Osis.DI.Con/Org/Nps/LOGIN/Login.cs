using System;
using Osis.DI.Con.Common;
using Osis.DI.Con.Nps.Common;
using Osis.DI.Tools.Https;

namespace Osis.DI.Con.Nps
{
    [Service("NPS", "LOGIN", false)]
    public partial class Login : absService
    {
        public override string code { get { return "LOGIN"; } }
        public override ParameterList paramters { get { return CreateParameters(); } }
        public override WorkFlow workFlow { get { return CreateWorkFlow(); } }
        public AuthManager AuthManager { get; private set; }
        private HttpsTool httpsTool { get { return AuthManager.HttpsTool; } }
        private string certInfo, certPw;
        private string idNum, mdtFirmMgmtNo;
        private bool isMdt;
        public string LoginStage { get; private set; }
        public Login() : this(new AuthManager()) { }
        public Login(AuthManager session)
        {
            if (session == null) throw new ArgumentNullException("session");
            AuthManager = session;
        }
    }
}
