using Osis.DI.Con.Common;
namespace Osis.DI.Con.Hometax
{
    public partial class Login
    {
        private ParameterList CreateParameters() { return GetParameterDefinitions(); }
        public static ParameterList GetParameterDefinitions()
        {
            return new ParameterList
            {
                new Parameter("CERTINFO", true),
                new Parameter("CERTPW", true)
            };
        }
    }
}
