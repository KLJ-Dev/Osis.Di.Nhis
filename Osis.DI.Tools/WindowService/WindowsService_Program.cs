using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Osis.DI.Tools.WindowsService
{
    /*
        윈도우 서비스를 등록하여 여기서 업데이트 로직 점검을 시도했었다.
        비록 사용하진 않지만 windows service 구성완료한 기록이기에 남겨둔다.
     */
    static class WindowsService_Program
    {
        /// <summary>
        /// 해당 WindowsService 애플리케이션의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ServiceBase.Run(new ServiceBase[] { new Osis.DI.Tools.WindowsService.WindowsService_Service() });
        }
    }
}
