
using System;

namespace Osis.DI.Con.Common
{
    /// <summary>
    /// 서비스 실행 메서드를 보관하고 호출한다.
    /// 생성 시에는 실행하지 않는다.
    /// </summary>
    public class WorkFlow
    {
        // 실행할 메서드의 형식 정의
        public delegate Result ExecuteHandler(ParameterList parameters);

        // 실행할 메서드를 보관
        private readonly ExecuteHandler _handler;

        /// <summary>
        /// 실행할 메서드를 등록한다.
        /// </summary>
        public WorkFlow(ExecuteHandler handler)
        {
            if (handler == null)
                throw new ArgumentNullException("handler");

            _handler = handler;
        }

        /// <summary>
        /// 등록된 메서드를 실행한다.
        /// </summary>
        public Result Execute(ParameterList parameters)
        {
            if (parameters == null)
                throw new ArgumentNullException("parameters");

            Result result = _handler(parameters);
            if (result == null)
                throw new InvalidOperationException("WorkFlow에서 IResult를 반환해야 합니다.");
            return result;
        }
    }
}
