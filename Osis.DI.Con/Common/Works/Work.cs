using System;

namespace Osis.DI.Con.Common
{
    public class Work<TResult>
    {
        public string Name { get; private set; }

        private readonly Func<TResult> _execute;

        public Work(string name, Func<TResult> execute)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("작업 이름이 필요합니다.", "name");

            if (execute == null)
                throw new ArgumentNullException("execute", "실행로직이 필요합니다.");

            Name = name;
            _execute = execute;
        }

        public TResult Execute()
        {
            return _execute();
        }
    }
}