using System;
using Osis.DI.Tools.Https;

namespace Osis.DI.Con.Nhis.Common
{
    /// <summary>
    /// NHIS 세션 한 개의 HTTP 객체, 쿠키, 로그인 상태를 관리한다.
    /// LOGIN과 후속 서비스를 같은 인스턴스로 순차 실행한다. 전역 static 공유 금지.
    /// </summary>
    public sealed class AuthManager
    {
        private bool isLogged;

        public HttpsTool HttpsTool { get; private set; }

        public AuthManager()
        {
            Reset();
        }

        /// <summary>
        /// Login이 성공한 HTTP 객체를 쿠키 복사 없이 그대로 인계한다.
        /// 임의의 외부 호출로 로그인 상태를 설정하지 않도록 internal로 제한한다.
        /// </summary>
        internal void CompleteLogin(HttpsTool authenticatedTool)
        {
            if (authenticatedTool == null)
                throw new ArgumentNullException("authenticatedTool");
            HttpsTool = authenticatedTool;
            isLogged = true;
        }

        /// <summary>로컬 세션을 초기화한다. 서버 로그아웃은 Edi_Logout을 사용한다.</summary>
        public void Reset()
        {
            isLogged = false;
            HttpsTool = new HttpsTool();
        }

        /// <summary>필수 쿠키 조회. 기존 쿠키 선택 규칙을 유지한다.</summary>
        public string GetCookieValue(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("쿠키 이름이 필요합니다.", "name");
            var cookies = HttpsTool.CookieTool.GetCookie(name);
            if (cookies == null || cookies.Count == 0 ||
                string.IsNullOrEmpty(cookies[0].Value))
                throw new InvalidOperationException("필수 세션 쿠키가 없습니다: " + name);
            return cookies[0].Value;
        }

        public string Edi_Logout()
        {
            string result = string.Empty;
            try
            {
                string url = "https://edi.nhis.or.kr/homeapp/wep/login/logout.xx";

                // 원문 헤더 그대로 반영
                this.HttpsTool.Url = url;
                this.HttpsTool.Header.Add("User-Agent", NhisSettings.UserAgent);
                this.HttpsTool.Header.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
                this.HttpsTool.Header.Add("Content-Type", "application/x-www-form-urlencoded");

                result = this.HttpsTool.Send();
            }
            catch (Exception ex)
            {
                throw new Exception("logout fail. " + ex.Message, ex);
            }
            finally
            {
                Reset();
            }
            return result;
        }

        /// <summary>마지막 로그인 처리 결과. 서버 세션 유효성을 실시간 조회하지 않는다.</summary>
        public bool IsLogged()
        {
            return this.isLogged;
        }

        public Osis.DI.Tools.Https.CookieTool GetCookieTool()
        {
            return this.HttpsTool.CookieTool;
        }
    }
}
