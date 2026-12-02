using System;

namespace Osis.DI.Con.Common
{
    // [Api("NHIS")]처럼 기관 API 클래스에 기관 코드를 표시하는 메타데이터.
    // Attribute 자체가 메서드를 실행하지는 않는다. Con.Api.FindApis()가 이를 읽어 등록한다.
    // 클래스에만 선언 가능, 같은 클래스에 중복 선언 불가, 상속되지 않는다.
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class ApiAttribute : Attribute
    {
        public string OrgCd { get; private set; }

        public ApiAttribute(string orgCd)
        {
            OrgCd = orgCd;
        }
    }
}