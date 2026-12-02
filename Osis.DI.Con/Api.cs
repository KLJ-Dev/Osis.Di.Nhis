
using System;
using System.Collections.Generic;
using System.Reflection;
using Osis.DI.Con.Common;
using Osis.DI.Tools.Lang;

namespace Osis.DI.Con
{
    /// <summary>
    /// Con에 등록된 기관 API와 서비스를 찾아 호출하는 공통 진입점.
    /// Attribute는 실행 로직이 아니라 "이 클래스가 어떤 기관/서비스에 해당하는지"를 표시하는 메타데이터다.
    /// 최초 타입 검색 결과를 Dictionary에 저장하고 이후에는 코드(Key)로 검색한다.
    /// 검색 대상은 이 Api 클래스가 포함된 어셈블리(Osis.Con) 내부다.
    /// </summary>
    public static class Api
    {
        // 정적 필드 초기화 시 FindApis()를 호출해 [Api("기관코드")]가 붙은 클래스를 검색한다.
        private static readonly Dictionary<string, Type> apiTypes = FindApis();

        // [Service("기관코드", "서비스코드", 로그인필요여부)]가 붙은 IService 구현 클래스를 검색한다.
        private static readonly Dictionary<string, Type> serviceTypes
            = FindServices();

        /// <summary>
        /// orgCd와 svcCd로 이미 등록된 서비스 Type을 찾고 [Service] 메타데이터를 읽는다.
        /// </summary>
        public static ServiceAttribute GetServiceAttribute(string orgCd, string svcCd)
        {
            Type serviceType;
            string key = MakeKey(orgCd, svcCd);
            if (!serviceTypes.TryGetValue(key, out serviceType))
                throw new NotSupportedException("지원하지 않는 서비스입니다: " + key);

            // Attribute.GetCustomAttribute는 클래스 선언부의 [Service(...)] 값만 읽는다.
            // 마지막 false는 상속된 클래스의 Attribute까지 탐색하지 않겠다는 뜻이다.
            return (ServiceAttribute)Attribute.GetCustomAttribute(
                serviceType, typeof(ServiceAttribute), false);
        }

        /// <summary>
        /// 기관 코드로 [Api]가 붙은 기관 클래스의 Type을 조회하고
        /// public static Result Execute(string, ParameterList)를 Reflection으로 호출한다.
        /// 예: ExecuteApi("NHIS", "WETC_110", parameters)
        /// -> Nhis.Api.Execute("WETC_110", parameters).
        /// 실제 로그인 여부 판단/서비스 실행은 해당 기관 API가 담당한다.
        /// </summary>
        public static Result ExecuteApi(string orgCd, string svcCd, ParameterList parameters)
        {
            if (parameters == null) throw new ArgumentNullException("parameters");
            string organization = LangTool.Normalize(orgCd, LangTool.CaseMode.Upper);
            Type apiType;
            if (!apiTypes.TryGetValue(organization, out apiType))
                throw new NotSupportedException("기관 API가 등록되지 않았습니다: " + organization);

            // 등록된 Type에서 이름/접근 제한자/매개변수 타입이 정확히 일치하는 메서드를 찾는다.
            // Attribute에 메서드 정보가 저장된 것은 아니므로 이 시그니처를 유지해야 한다.
            MethodInfo execute = apiType.GetMethod("Execute", BindingFlags.Public | BindingFlags.Static,
                null, new Type[] { typeof(string), typeof(ParameterList) }, null);
            if (execute == null || execute.ReturnType != typeof(Result))
                throw new InvalidOperationException("기관 API에 Execute(string, ParameterList) 메서드가 없습니다: " + apiType.FullName);

            try
            {
                // static 메서드이므로 첫 인자(호출 인스턴스)는 null이다.
                // 두 번째 인자는 Execute에 전달할 실제 인자 배열이다.
                Result result = (Result)execute.Invoke(null, new object[] { svcCd, parameters });
                if (result == null)
                    throw new InvalidOperationException("기관 API가 null Result를 반환했습니다: " + organization);
                return result;
            }
            // Reflection 호출 중 기관 API 내부 예외는 TargetInvocationException에 감싸질 수 있다.
            // 원래 발생한 내부 예외를 다시 전달한다.
            catch (TargetInvocationException ex)
            {
                if (ex.InnerException != null) throw ex.InnerException;
                throw;
            }
        }

        /// <summary>
        /// 현재 Osis.Con 어셈블리에서 [Api]가 선언된 static class를 자동 등록한다.
        /// 1) GetTypes()로 모든 타입 조회
        /// 2) static class인지 확인(C# static class는 abstract + sealed)
        /// 3) [Api]가 없으면 건너뜀
        /// 4) Attribute의 OrgCd를 대문자로 정규화하여 코드 -> Type으로 등록
        /// 같은 기관 코드가 중복 등록되면 예외를 발생시킨다.
        /// </summary>
        private static Dictionary<string, Type> FindApis()
        {
            Dictionary<string, Type> result = new Dictionary<string, Type>(StringComparer.Ordinal);
            foreach (Type type in typeof(Api).Assembly.GetTypes())
            {
                // C#의 static class는 Reflection에서 IsAbstract && IsSealed로 표현된다.
                if (!type.IsClass || !type.IsAbstract || !type.IsSealed) continue;
                // [Api("NHIS")] 선언이 있으면 OrgCd="NHIS" 값을 가진 Attribute 객체를 얻는다.
                ApiAttribute attribute = (ApiAttribute)Attribute.GetCustomAttribute(
                    type, typeof(ApiAttribute), false);
                if (attribute == null) continue;
                string orgCd = LangTool.Normalize(attribute.OrgCd, LangTool.CaseMode.Upper);
                if (result.ContainsKey(orgCd))
                    throw new InvalidOperationException("중복된 기관 API입니다: " + orgCd);
                result.Add(orgCd, type);
            }
            return result;
        }

        /// <summary>
        /// [Api] Attribute가 선언된 기관 코드 목록 조회
        /// orgCd가 없으면 전체 기관을 반환하고,
        /// orgCd가 있으면 해당 기관이 등록되어 있는지 확인하여 반환한다.
        /// </summary>
        public static List<string> GetOrgList(string orgCd = null)
        {
            List<string> result = new List<string>();

            // 입력된 기관 코드 대문자 정규화
            string filter = string.IsNullOrWhiteSpace(orgCd)
                ? null
                : LangTool.Normalize(orgCd, LangTool.CaseMode.Upper);

            // 기관 코드가 지정되었다면 해당 기관만 조회
            if (filter != null)
            {
                if (apiTypes.ContainsKey(filter))
                    result.Add(filter);
            }
            else
            {
                // FindApis()에서 등록한 전체 기관 코드 조회
                result.AddRange(apiTypes.Keys);
            }

            result.Sort(StringComparer.Ordinal);

            return result;
        }

        /// <summary>
        /// 특정 기관의 서비스 코드 목록 조회
        /// svcCd가 없으면 전체 조회, 있으면 해당 서비스만 조회
        /// </summary>
        public static List<string> GetSvcList(string orgCd, string svcCd = null)
        {
            if (string.IsNullOrWhiteSpace(orgCd))
                throw new ArgumentException("orgCd가 유효하지 않습니다.", "orgCd");

            string organization =
                LangTool.Normalize(orgCd, LangTool.CaseMode.Upper);

            string service = string.IsNullOrWhiteSpace(svcCd)
                ? null
                : LangTool.Normalize(svcCd, LangTool.CaseMode.Upper);

            List<string> result = new List<string>();

            foreach (string key in serviceTypes.Keys)
            {
                int index = key.IndexOf(':');

                string currentOrgCd = key.Substring(0, index);

                if (!string.Equals(
                    currentOrgCd,
                    organization,
                    StringComparison.Ordinal))
                    continue;

                string currentSvcCd = key.Substring(index + 1);

                // svcCd가 지정되었다면 해당 서비스만 조회
                if (service != null &&
                    !string.Equals(
                        currentSvcCd,
                        service,
                        StringComparison.Ordinal))
                    continue;

                result.Add(currentSvcCd);
            }

            result.Sort(StringComparer.Ordinal);

            return result;
        }

        /// <summary>
        /// 전체 기관 및 서비스 목록 조회
        /// </summary>
        public static Dictionary<string, List<string>> GetOrgSvcDic()
        {
            Dictionary<string, List<string>> result =
                new Dictionary<string, List<string>>(
                    StringComparer.Ordinal);

            foreach (string orgCd in GetOrgList())
            {
                result.Add(orgCd, GetSvcList(orgCd));
            }

            return result;
        }

        /// <summary>
        /// 서비스 인스턴스 생성
        /// </summary>
        public static IService GetSvcInfo(string orgCd, string svcCd)
        {
            return GetSvcInfo(orgCd, svcCd, null);
        }

        /// <summary>
        /// [Service]로 찾아 둔 Type의 인스턴스를 Reflection으로 생성한다.
        /// session이 전달되면 전달 객체의 실제 타입과 정확히 일치하는 public 생성자를 호출한다.
        /// session이 없으면 public 기본 생성자를 호출한다.
        /// GetServiceAttribute와 달리 여기서는 실제 IService 객체가 생성된다.
        /// </summary>
        public static IService GetSvcInfo(string orgCd, string svcCd, object session)
        {
            string key = MakeKey(orgCd, svcCd);

            Type serviceType;

            if (!serviceTypes.TryGetValue(key, out serviceType))
                throw new NotSupportedException(
                    "지원하지 않는 서비스입니다: " + key);

            if (session != null)
            {
                ConstructorInfo sessionConstructor = serviceType.GetConstructor(
                    new Type[] { session.GetType() });
                if (sessionConstructor == null)
                    throw new InvalidOperationException(
                        "전달한 세션을 받는 생성자가 없습니다: " + serviceType.FullName);
                return (IService)sessionConstructor.Invoke(new object[] { session });
            }

            ConstructorInfo constructor =
                serviceType.GetConstructor(Type.EmptyTypes);

            if (constructor == null)
                throw new InvalidOperationException(
                    "매개변수 없는 public 생성자가 필요합니다: "
                    + serviceType.FullName);

            return (IService)constructor.Invoke(new object[0]);
        }

        /// <summary>
        /// IService 구현 클래스 검색.
        /// 현재 Osis.Con 어셈블리의 클래스 중 IService 구현 + [Service] 선언 조건을 만족하는
        /// 구체 클래스만 등록한다. 추상 클래스/열린 제네릭/Attribute 미선언 클래스는 제외한다.
        /// 등록 키는 MakeKey(OrgCd, SvcCd) -> "NHIS:WETC_110" 형식이다.
        /// </summary>
        private static Dictionary<string, Type> FindServices()
        {
            Dictionary<string, Type> result =
                new Dictionary<string, Type>(
                    StringComparer.Ordinal);

            Type[] types = typeof(Api).Assembly.GetTypes();

            foreach (Type type in types)
            {
                if (!type.IsClass
                    || type.IsAbstract
                    || type.ContainsGenericParameters
                    || !typeof(IService).IsAssignableFrom(type))
                    continue;

                // [Service("NHIS", "WETC_110", true)]에서 코드와 NeedLogin 설정을 읽는다.
                // 여기서는 코드만 등록 키로 사용하고 NeedLogin은 GetServiceAttribute에서 조회한다.
                ServiceAttribute attribute =
                    (ServiceAttribute)Attribute.GetCustomAttribute(
                        type,
                        typeof(ServiceAttribute),
                        false);

                if (attribute == null)
                    continue;

                string key = MakeKey(
                    attribute.OrgCd,
                    attribute.SvcCd);

                if (result.ContainsKey(key))
                    throw new InvalidOperationException(
                        "서비스 코드가 중복되었습니다: " + key);

                result.Add(key, type);
            }

            return result;
        }

        /// <summary>
        /// 기관 + 서비스 Key 생성
        /// </summary>
        private static string MakeKey(string orgCd, string svcCd)
        {
            string organization =
                LangTool.Normalize(
                    orgCd,
                    LangTool.CaseMode.Upper);

            string service =
                LangTool.Normalize(
                    svcCd,
                    LangTool.CaseMode.Upper);

            return organization + ":" + service;
        }
    }
}
