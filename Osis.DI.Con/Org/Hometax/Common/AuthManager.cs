using System;
using Osis.DI.Tools.Https;
namespace Osis.DI.Con.Hometax.Common
{
    public sealed class AuthManager
    {
        private bool isLogged;
        public HttpsTool HttpsTool { get; private set; }
        public AuthManager() { Reset(); }
        public void Reset() { HttpsTool = new HttpsTool(); isLogged = false; }
        internal void CompleteLogin(HttpsTool session)
        {
            if (session == null) throw new ArgumentNullException("session");
            HttpsTool = session;
            isLogged = true;
        }
        public bool IsLogged() { return isLogged; }
        public CookieTool GetCookieTool() { return HttpsTool.CookieTool; }
    }
}
