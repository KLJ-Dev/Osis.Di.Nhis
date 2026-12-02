namespace Osis.DI.Con.Common
{
    /// <summary>
    /// 검증 및 서비스 실행 결과의 공통 계약.
    /// 각 처리 단계는 자신의 결과를 반환한다. 공유 결과 객체를 인수로 받아 수정하지 않는다.
    /// </summary>
    public interface IResult
    {
        /// <summary>요청한 애플리케이션 코드. 파싱 전에 실패하면 없을 수 있다.</summary>
        string appCd { get; set; }

        /// <summary>요청 대상 기관 코드. 예: NHIS.</summary>
        string orgCd { get; set; }

        /// <summary>요청 대상 서비스 코드. 예: WETC_110.</summary>
        string svcCd { get; set; }

        /// <summary>
        /// 이 결과를 반환한 단계의 성공 여부.
        /// 검증 성공은 서비스 실행 성공을 의미하지 않는다.
        /// 최종 응답에서는 전체 요청 처리의 성공 여부를 나타낸다.
        /// </summary>
        bool success { get; set; }

        /// <summary>
        /// 서비스가 반환한 실제 데이터. 예: 조회 목록, 원문 문자열, 로그인 결과, 에러메세지
        /// 반환할 데이터가 없거나 실패한 경우 기본적으로 null을 사용한다.
        /// </summary>
        object data { get; set; }
    }
}
