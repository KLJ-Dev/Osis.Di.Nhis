using System;

namespace Osis.DI.Con.Common
{
    // [Service("NHIS", "WETC_110", true)]처럼 서비스의 소속/코드/로그인 필요 여부를 표시한다.
    // FindServices()가 OrgCd+SvcCd를 등록하고, GetServiceAttribute()가 NeedLogin을 읽는다.
    // 이 Attribute만으로 서비스가 자동 실행되는 것은 아니다.
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class ServiceAttribute : Attribute
    {
        public string OrgCd { get; private set; }
        public string SvcCd { get; private set; }
        public bool NeedLogin { get; private set; }

        public ServiceAttribute(string orgCd, string svcCd, bool needLogin)
        {
            OrgCd = orgCd;
            SvcCd = svcCd;
            NeedLogin = needLogin;
        }
    }
}