using Osis.DI.Con.Common;

namespace Osis.DI.Con.Common
{
    public class BaseParameters
    {
        public static ParameterList GetParameterDefinitions()
        {
            return new ParameterList
            {
                new Parameter("appCd", true),
                new Parameter("orgCd", true),
                new Parameter("svcCd", true)
            };
        }
    }
}