using Osis.DI.Con.Common;
namespace Osis.DI.Con.Comwel
{
    public partial class Login
    {
        private ParameterList CreateParameters() { return GetParameterDefinitions(); }
        public static ParameterList GetParameterDefinitions()
        {
            return new ParameterList
            {
                new Parameter("CERTINFO", true),
                new Parameter("CERTPW", true),
                new Parameter("ID_NUM", true),
                // 구버전 Comwel.LoginHandler 분류값. 개인은 USER_GROUP_FG=2이며
                // U_GROUP_FG=7(일반근로자), 6(노무제공자/예술인), 4(산재근로자), 8(대리인/유족).
                new Parameter("U_GROUP_FG", true),
                new Parameter("USER_GROUP_FG", true)
            };
        }
    }
}
