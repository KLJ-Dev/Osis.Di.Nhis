using Osis.DI.Con.Common;

namespace Osis.DI.Con.Nhis
{
    public partial class WETC_115
    {
        private ParameterList CreateParameters()
        {
            // 개발자 전용: 문서 식별값을 별도의 공개 파라미터로 재입력받지 않는다.
            // WETC_111이 전달하는 DataRow와 NhisDocumentQueryContext를 사용한다.
            return new ParameterList();
        }
    }
}
