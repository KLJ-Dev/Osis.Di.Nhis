namespace Osis.DI.Con.Common
{
    public interface IService
    {
        string code { get; }
        ParameterList paramters { get; }
        WorkFlow workFlow { get; }
    }
}
