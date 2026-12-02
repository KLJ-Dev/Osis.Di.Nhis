using System;
using Osis.DI.Tools.Https;
namespace Osis.DI.Con.Comwel.Common
{
    /// <summary>로그인별 독립된 쿠키와 인증 토큰을 보관한다. 전역 세션 사용 금지.</summary>
    public sealed class AuthManager
    {
        private bool isLogged;
        public HttpsTool HttpsTool { get; private set; }
        public string Ia { get; private set; }
        public string AccessToken { get; private set; }
        public string RefreshToken { get; private set; }
        public AuthManager() { Reset(); }
        public void Reset() { HttpsTool = new HttpsTool(); isLogged = false; Ia = AccessToken = RefreshToken = null; }
        internal void CompleteLogin(HttpsTool tool, string ia, string accessToken, string refreshToken)
        {
            if (tool == null || string.IsNullOrEmpty(accessToken) || string.IsNullOrEmpty(ia))
                throw new InvalidOperationException("COMWEL 로그인 응답에 필수 인증 토큰이 없습니다.");
            HttpsTool = tool; Ia = ia; AccessToken = accessToken; RefreshToken = refreshToken;
            isLogged = true;
        }
        public bool IsLogged() { return isLogged; }
        public CookieTool GetCookieTool() { return HttpsTool.CookieTool; }
    }
}
