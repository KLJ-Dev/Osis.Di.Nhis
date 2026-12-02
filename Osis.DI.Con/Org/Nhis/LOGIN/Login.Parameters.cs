using Osis.DI.Con.Common;

namespace Osis.DI.Con.Nhis
{
    public partial class Login
    {
        private ParameterList CreateParameters()
        {
            return GetParameterDefinitions();
        }

        public static ParameterList GetParameterDefinitions()
        {
            return new ParameterList
            {
                new Parameter("CERTINFO", true),
                new Parameter("CERTPW", true),
                new Parameter("MDT_FIRM_NM", false, ""),
                new Parameter("MDT_FIRM_MGMT_NO", false, "")
            };
        }
    }
}
