namespace Osis.DI.Con.Common
{
    /// <summary>
    /// 모든 서비스 결과의 공통 정보와 직렬화 기능을 제공한다.
    /// </summary>
    public class Result : IResult
    {
        public string appCd { get; set; }
        public string orgCd { get; set; }
        public string svcCd { get; set; }

        public bool success { get; set; }
        public object data { get; set; }

        public string toXml()
        {
            return string.Empty;
        }
        public string toJson()
        {
            return string.Empty;
        }
    }
}
