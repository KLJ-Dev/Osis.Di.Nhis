using System;
using Osis.DI.Con.Common;
using Osis.DI.Con.Nhis.Common;

namespace Osis.DI.Con.Nhis
{
    [Service("NHIS", "WETC_111", true)]
    public partial class WETC_111 : IService
    {
        public string code { get { return "WETC_111"; } }
        public ParameterList paramters { get; private set; }
        public WorkFlow workFlow { get; private set; }
        public AuthManager AuthManager { get; private set; }

        public WETC_111() : this(new AuthManager()) { }
        public WETC_111(AuthManager authManager)
        {
            if (authManager == null) throw new ArgumentNullException("authManager");
            AuthManager = authManager;
            paramters = CreateParameters();
            workFlow = CreateWorkFlow();
        }
    }
}
