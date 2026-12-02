using Osis.DI.Con.Common;

namespace Osis.DI.Con.Common
{
    public abstract class absService : IService
    {
        public abstract string code { get; }

        public abstract ParameterList paramters { get; }

        public abstract WorkFlow workFlow { get; }
    }
}
