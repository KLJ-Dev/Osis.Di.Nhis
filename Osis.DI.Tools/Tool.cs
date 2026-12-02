using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;

namespace Osis.DI.Tools
{
    public class Tool
    {
        //  DNS 초기 조회 실패 또는 네트워크 인터페이스 지연 문제 대비로직
        public static void NetworkResourceWarmup(string address)
        {
            NetworkResourceWarmup(address, 3, 500);
        }

        public static void NetworkResourceWarmup(string address, int maxretry ,int waitmilliseconds)
        {
            int retry = 0;
            while (retry < maxretry)
            {
                try
                {
                    Uri uri = new Uri(address);
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(address);
                    request.Method = "GET";
                    request.AllowAutoRedirect = false; // 리디렉션 처리 필요 없음
                    request.Timeout = 2000;

                    using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                    {
                        // 응답이 오기만 하면 충분, 여기선 별도 체크 불필요
                        break;
                    }
                }
                catch
                {
                    retry++;
                    Thread.Sleep(waitmilliseconds);
                }
            }
        }
    }
}
