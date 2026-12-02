using Microsoft.ClearScript.V8;
using System;

namespace Osis.DI.Tools.Sign.ClearScript
{
    //  ClearScript를 Osis.DI.Tools 외부에서 사용할 수 있도록 래핑한 클래스이다.

    public class CSWrapper : IDisposable
    {
        private readonly V8ScriptEngine v8;

        // 외부에서 v8.Script 접근할 수 있게 래핑
        public dynamic Script
        {
            get { return v8.Script; }
        }

        public CSWrapper()
        {
            v8 = new V8ScriptEngine();
        }

        public void Execute(string code)
        {
            try
            {
                v8.Execute(code);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("JavaScript 실행 중 오류 발생", ex);
            }
        }

        public object Evaluate(string code)
        {
            try
            {
               return v8.Evaluate(code);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("JavaScript 실행 중 오류 발생", ex);
            }
        }

        // IDisposable 구현 (V8 리소스 해제)
        public void Dispose()
        {
            if (v8 != null)
                v8.Dispose();
        }
    }
}
