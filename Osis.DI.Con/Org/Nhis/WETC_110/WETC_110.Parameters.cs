using Osis.DI.Con.Common;

namespace Osis.DI.Con.Nhis
{
    public partial class WETC_110
    {
        // 서비스정의서 WETC_110: 문서 종류·상태·조회기간 (인증서는 LOGIN에서 처리).
        private ParameterList CreateParameters()
        {
            return new ParameterList
            {
                new Parameter("DOCID", false, "00000000"),
                new Parameter("PROG_STAT", false, ""),
                new Parameter("FROM_DATE", false, ""),
                new Parameter("TO_DATE", false, "")
            };
        }
    }
}
