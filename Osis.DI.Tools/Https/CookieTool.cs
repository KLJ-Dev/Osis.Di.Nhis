using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;

namespace Osis.DI.Tools.Https
{
    /// <summary>
    /// HttpWebRequest에 배정하면 자동으로 쿠키가 갱신된다고 가정하는 CookieContainer 파생 클래스.
    /// - GetCookie(name): 동일한 이름의 모든 쿠키 반환(도메인/경로 상관없이 전부)
    /// - GetCookie_NameValueFormat(): 모든 유효 쿠키를 "a=aa; b=bb" 문자열로 반환(헤더 직삽입용)
    /// </summary>
    public class CookieTool : CookieContainer
    {
        private readonly object _sync = new object();

        public CookieTool() : base() { }
        public CookieTool(int capacity, int perDomain, int maxCookieSize)
            : base(capacity, perDomain, maxCookieSize) { }

        /// <summary>
        /// 동일한 key(쿠키명)를 가진 모든 쿠키를 반환합니다.
        /// </summary>
        public List<Cookie> GetCookie(string key)
        {
            if (string.IsNullOrEmpty(key))
                return new List<System.Net.Cookie>();

            lock (_sync)
            {
                return GetAllCookies()
                    .Where(c => string.Equals(c.Name, key, StringComparison.Ordinal))
                    .ToList();
            }
        }

        /// <summary>
        /// 모든 유효 쿠키를 "a=aa; b=bb; c=cc" 형식으로 결합해 반환합니다.
        /// - 만료된(Expired=true) 쿠키는 제외
        /// - 동일 이름이 여러 개면 "마지막으로 관찰된 것"이 승리(일반적으로 가장 최근 요청에서 설정된 값이 뒤에 위치)
        ///   * 필요 시 정책을 바꿔(Path가 가장 긴 것 우선 등) 아래 로직을 조정하세요.
        /// </summary>
        public string GetAllCookies_NameValueFormat()
        {
            lock (_sync)
            {
                var all = GetAllCookies();

                var pick = new Dictionary<string, System.Net.Cookie>(StringComparer.Ordinal);
                foreach (var c in all)
                {
                    if (c == null) continue;
                    if (c.Expired) continue; // 만료 제외 (DateTime.Now 기준)
                    // 필요하면 Secure/HttpOnly/Domain/Path 정책 추가 가능
                    pick[c.Name] = c; // 동일 이름은 마지막 항목이 남도록
                }

                var sb = new StringBuilder();
                bool first = true;
                foreach (var kv in pick)
                {
                    if (!first) sb.Append("; ");
                    first = false;

                    // 값에는 원본 그대로 사용(특수문자 인코딩 안함: 브라우저도 보통 그대로 보냄)
                    // 필요 시 RFC6265 대응 인코딩을 직접 추가하세요.
                    sb.Append(kv.Key)
                      .Append("=")
                      .Append(kv.Value != null ? kv.Value.Value ?? string.Empty : string.Empty);
                }
                return sb.ToString();
            }
        }

        /// <summary>
        /// CookieContainer 내부 전체 쿠키 열거(도메인/경로별 컬렉션 모두).
        /// .NET 4.0의 비공개 필드를 리플렉션으로 접근합니다.
        /// </summary>
        private List<System.Net.Cookie> GetAllCookies()
        {
            var list = new List<System.Net.Cookie>();

            var table = GetDomainTable();      // Hashtable: domain -> PathList(내부형)
            if (table == null) return list;

            foreach (DictionaryEntry entry in table)
            {
                var pathListObj = entry.Value;
                if (pathListObj == null) continue;

                foreach (var cc in GetCookieCollectionsFromPathList(pathListObj))
                {
                    if (cc == null) continue;
                    foreach (System.Net.Cookie c in cc)
                    {
                        list.Add(c);
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// CookieContainer의 m_domainTable(Hashtable)을 얻습니다.
        /// </summary>
        private Hashtable GetDomainTable()
        {
            // 필드명: m_domainTable (.NET 2.0~4.x에서 동일하게 사용됨)
            var flags = BindingFlags.NonPublic | BindingFlags.Instance;
            var fi = typeof(CookieContainer).GetField("m_domainTable", flags);
            if (fi == null) return null;
            return fi.GetValue(this) as Hashtable;
        }

        /// <summary>
        /// 내부 PathList에서 CookieCollection들을 뽑아냅니다.
        /// PathList 내부에는 SortedList m_list(또는 _list)가 있으며
        /// 값(Value)들이 CookieCollection입니다.
        /// </summary>
        private IEnumerable<CookieCollection> GetCookieCollectionsFromPathList(object pathListObj)
        {
            var flags = BindingFlags.NonPublic | BindingFlags.Instance;
            var t = pathListObj.GetType();

            // .NET 4.0에서는 일반적으로 'm_list'
            var fi = t.GetField("m_list", flags) ?? t.GetField("_list", flags);
            if (fi != null)
            {
                var sorted = fi.GetValue(pathListObj) as SortedList;
                if (sorted != null)
                {
                    foreach (DictionaryEntry e in sorted)
                    {
                        var cc = e.Value as CookieCollection;
                        if (cc != null) yield return cc;
                    }
                    yield break;
                }
            }

            // 혹시 모를 변형 대비: Values 프로퍼티 시도 (일부 구현에서 존재할 수 있음)
            var piValues = t.GetProperty("Values", BindingFlags.Public | BindingFlags.Instance);
            if (piValues != null)
            {
                var values = piValues.GetValue(pathListObj, null) as ICollection;
                if (values != null)
                {
                    foreach (var v in values)
                    {
                        var cc = v as CookieCollection;
                        if (cc != null) yield return cc;
                    }
                }
            }
        }
    }
}
