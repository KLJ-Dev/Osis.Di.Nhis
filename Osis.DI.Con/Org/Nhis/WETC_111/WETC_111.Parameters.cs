using Osis.DI.Con.Common;

namespace Osis.DI.Con.Nhis
{
    public partial class WETC_111
    {
        private ParameterList CreateParameters()
        {
            // 문서 종류(BMBB_320)는 이 서비스의 업무 코드로 고정. 내부 쿠키와 사업장 값은 입력받지 않음.
            return new ParameterList
            {
                new Parameter("PROG_STAT", false, ""),
                new Parameter("FROM_DATE", false, ""),
                new Parameter("TO_DATE", false, "")
            };
        }
    }
}
