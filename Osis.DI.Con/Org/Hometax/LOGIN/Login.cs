using System;
using Osis.DI.Con.Common;
using Osis.DI.Con.Hometax.Common;
using Osis.DI.Tools.Https;
namespace Osis.DI.Con.Hometax
{
    [Service("HOMETAX", "LOGIN", false)]
    public partial class Login : absService
    {
        public override string code { get { return "LOGIN"; } }
        public override ParameterList paramters { get { return CreateParameters(); } }
        public override WorkFlow workFlow { get { return CreateWorkFlow(); } }
        public AuthManager AuthManager { get; private set; }
        private HttpsTool httpsTool { get { return AuthManager.HttpsTool; } }
        private string certInfo, certPw;
        public Login() : this(new AuthManager()) { }
        public Login(AuthManager session)
        {
            if (session == null) throw new ArgumentNullException("session");
            AuthManager = session;
        }
    }
}
