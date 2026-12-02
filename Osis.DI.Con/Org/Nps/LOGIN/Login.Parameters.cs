using Osis.DI.Con.Common;
namespace Osis.DI.Con.Nps
{
    public partial class Login
    {
        private ParameterList CreateParameters() { return GetParameterDefinitions(); }
        public static ParameterList GetParameterDefinitions()
        {
            return new ParameterList
            {
                new Parameter("CERTINFO", true, null),
                new Parameter("CERTPW", true, null),
                new Parameter("ID_NUM", true, null),
                new Parameter("MDT_FIRM_MGMT_NO", false, ""),
                new Parameter("MDT_FIRM_NM", false, "")
            };
        }
    }
}
