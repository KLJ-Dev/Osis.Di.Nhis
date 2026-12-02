namespace Osis.DI.Con.Cert
{
    /// <summary>인증서 정보와 입력 암호. 검증 여부는 반환하는 창의 역할에 따른다.</summary>
    public class CertResult
    {
        /// <summary>로컬 인증서/PFX 경로 또는 엔진이 제공하는 인증서 식별 정보.</summary>
        public string certInfo { get; set; }

        /// <summary>입력한 암호 원문. 로그에 기록하지 않는다.</summary>
        public string certPw { get; set; }
    }
}
