using System;
using Osis.DI.Con.Common;
using Osis.DI.Con.Comwel.Common;
using Osis.DI.Tools.Https;
namespace Osis.DI.Con.Comwel
{
    [Service("COMWEL", "LOGIN", false)]
    public partial class Login : absService
    {
        public override string code { get { return "LOGIN"; } }
        public override ParameterList paramters { get { return CreateParameters(); } }
        public override WorkFlow workFlow { get { return CreateWorkFlow(); } }
        public AuthManager AuthManager { get; private set; }
        private HttpsTool httpsTool { get { return AuthManager.HttpsTool; } }
        private string certInfo, certPw, u_group_fg, user_group_fg, id_num;
        private string ia, accesstoken, refreshtoken;
        public string sdg_no;
        public Login() : this(new AuthManager()) { }
        public Login(AuthManager authManager)
        {
            if (authManager == null) throw new ArgumentNullException("authManager");
            AuthManager = authManager;
        }
    }
}
