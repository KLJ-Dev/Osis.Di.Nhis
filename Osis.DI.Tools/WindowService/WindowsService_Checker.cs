using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Xml;

namespace Osis.DI.Tools.WindowsService
{
    /*
        윈도우 서비스를 등록하여 여기서 업데이트 로직 점검을 시도했었다.
        비록 사용하진 않지만 windows service 구성완료한 기록이기에 남겨둔다.
     */
    public class WindowsService_Checker
    {
        private string rootUri;
        private string applicationDir;
        private string updaterName;
        private string updaterPath;
        private string versioninfoName;
        private string tempPath;

        public WindowsService_Checker(Dictionary<string, object> dicInfo)
        {
            this.rootUri = dicInfo["ROOT_URI"].ToString();
            this.applicationDir = dicInfo["COMMON_PATH"].ToString();
            this.updaterName = dicInfo["UPDTR_NAME"].ToString();
            this.updaterPath = dicInfo["UPDTR_PATH"].ToString();
            this.versioninfoName = dicInfo["VERSIONINFO_NAME"].ToString();
            this.tempPath = dicInfo["TEMP_PATH"].ToString();
        }
        public bool UpdateUpdtr()
        {
            try
            {
                string tempPath = Path.GetTempPath();
                Uri uri = new Uri(new Uri(this.rootUri), this.updaterName);
                string serverUpdtrPath = Path.Combine(tempPath, uri.Segments.Last());
                string localFilePath = this.updaterPath;

                using (HttpWebResponse response = (HttpWebResponse)WebRequest.Create(uri).WithMethod("HEAD").GetResponse())
                {
                    long serverSize = response.ContentLength;
                    DateTime serverModified = DateTime.Parse(response.Headers["Last-Modified"]).ToUniversalTime();

                    bool needUpdate = !File.Exists(localFilePath)
                        || new FileInfo(localFilePath).Length != serverSize
                        || new FileInfo(localFilePath).LastWriteTimeUtc != serverModified;

                    if (needUpdate)
                    {
                        using (WebClient client = new WebClient())
                            client.DownloadFile(uri.AbsoluteUri, serverUpdtrPath);

                        File.Copy(serverUpdtrPath, localFilePath, true);
                        File.SetLastWriteTimeUtc(localFilePath, serverModified);
                        File.Delete(serverUpdtrPath);
                        return true;
                    }
                    return false;
                }
            }
            catch { throw; }
        }
        public bool NeedUpdate()
        {
            if (!File.Exists(this.updaterPath))
                throw new Exception($"{updaterPath} 가 존재하지 않습니다.");
            return needUpdate();
        }
        private bool needUpdate()
        {
            string localViPath = Path.Combine(this.applicationDir, this.versioninfoName);
            string serverViPath = Path.Combine(this.tempPath, this.versioninfoName);
            Uri uri = null;
            try
            {
                uri = new Uri(new Uri(this.rootUri), this.versioninfoName);
                using (HttpWebResponse response = (HttpWebResponse)WebRequest.Create(uri).WithMethod("HEAD").GetResponse())
                {
                    long serverSize = response.ContentLength;
                    DateTime serverModified = DateTime.Parse(response.Headers["Last-Modified"]).ToUniversalTime();

                    bool detailCheck = !File.Exists(localViPath)
                        || new FileInfo(localViPath).Length != serverSize
                        || new FileInfo(localViPath).LastWriteTimeUtc != serverModified;

                    if (!detailCheck)
                    {
                        return false;
                    }
                    else
                    {
                        using (WebClient client = new WebClient())
                            client.DownloadFile(uri, serverViPath);

                        if (!File.Exists(serverViPath)) throw new Exception($"{uri.AbsoluteUri} download fail.");

                        return XmlFilesAreDifferent(serverViPath, localViPath);
                    }
                }
            }
            catch (Exception ex) { throw new Exception($"{uri} {ex.Message}"); }
            finally
            {
                if (File.Exists(serverViPath)) File.Delete(serverViPath);
            }
        }
        private bool XmlFilesAreDifferent(string path1, string path2)
        {
            XmlDocument d1 = new XmlDocument(); d1.Load(path1);
            XmlDocument d2 = new XmlDocument(); d2.Load(path2);

            var nodes1 = d1.SelectNodes("//파일리스트");
            var nodes2 = d2.SelectNodes("//파일리스트");

            Dictionary<string, XmlNode> dict1 = nodes1.Cast<XmlNode>()
                .Select(n => new { Node = n, Name = n.SelectSingleNode("파일명")?.InnerText?.Trim() })
                .Where(x => !string.IsNullOrEmpty(x.Name))
                .ToDictionary(x => x.Name, x => x.Node);

            Dictionary<string, XmlNode> dict2 = nodes2.Cast<XmlNode>()
                .Select(n => new { Node = n, Name = n.SelectSingleNode("파일명")?.InnerText?.Trim() })
                .Where(x => !string.IsNullOrEmpty(x.Name))
                .ToDictionary(x => x.Name, x => x.Node);

            if (dict1.Count != dict2.Count) return true;

            foreach (var fileName in dict1.Keys)
            {
                if (!dict2.ContainsKey(fileName)) return true;

                var children1 = dict1[fileName].ChildNodes;
                var children2 = dict2[fileName].ChildNodes;
                if (children1.Count != children2.Count) return true;

                for (int i = 0; i < children1.Count; i++)
                {
                    if (children1[i].Name != children2[i].Name ||
                        children1[i].InnerText.Trim() != children2[i].InnerText.Trim())
                        return true;
                }
            }
            return false;
        }
    }
    public static class WebRequestExtensions
    {
        public static HttpWebRequest WithMethod(this WebRequest req, string method)
        {
            ((HttpWebRequest)req).Method = method;
            return (HttpWebRequest)req;
        }
    }
}
