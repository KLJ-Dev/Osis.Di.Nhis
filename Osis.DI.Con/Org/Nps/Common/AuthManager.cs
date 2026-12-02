using System;
using Osis.DI.Tools.Https;

namespace Osis.DI.Con.Nps.Common
{
    /// <summary>한 번의 기관 로그인과 후속 업무 사이에 쿠키가 유지되도록 세션을 보관한다.</summary>
    public sealed class AuthManager
    {
        private bool isLogged;
        public HttpsTool HttpsTool { get; private set; }
        public AuthManager() { Reset(); }
        public void Reset() { isLogged = false; HttpsTool = new HttpsTool(); }
        internal void CompleteLogin(HttpsTool authenticatedTool)
        {
            if (authenticatedTool == null) throw new ArgumentNullException("authenticatedTool");
            HttpsTool = authenticatedTool;
            isLogged = true;
        }
        public bool IsLogged() { return isLogged; }
        public CookieTool GetCookieTool() { return HttpsTool.CookieTool; }
    }
}
