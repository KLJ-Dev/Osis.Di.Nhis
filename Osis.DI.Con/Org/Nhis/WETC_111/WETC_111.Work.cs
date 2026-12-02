using System.Data;

namespace Osis.DI.Con.Nhis
{
    public partial class WETC_111
    {
        private static DataTable ReadReceivedDocumentRows(string ssv)
        {
            return WETC_110.ParseReceivedDocumentRows(ssv);
        }
    }
}
