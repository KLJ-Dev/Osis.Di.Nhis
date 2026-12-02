using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace Osis.DI.Tools.Https
{
    public class HttpsTool
    {
        //----------Headers-----------//
        public string Url;
        public Headers Header;
        public CookieTool CookieTool;

        //----------Body----------//
        public string Body;

        

        public HttpsTool()
        {
            this.Header = new Headers();
            this.CookieTool = new CookieTool();
        }

        public HttpsTool(string url)
        {
            this.Url = url;
            this.Header = new Headers();
            this.CookieTool = new CookieTool();
        }

        public string Send(bool onlyresponse = true)
        {
            string result = string.Empty;
            try
            {
                result = Send(this.Body, onlyresponse);
            }
            catch
            {
                throw;
            }
            return result;
        }

        public string Send(string body, bool onlyresponse=true)
        {
            string result = string.Empty;
            try
            {
                //  1. HttpWebRequest 생성
                var req = CreateHttpWebRequest(this.Url, this.Header.GetHeaderDic(), this.CookieTool);

                //  2. body 전송
                if (!string.IsNullOrEmpty(body))
                {
                    req.Method = "POST";
                    var dataBytes = Encoding.UTF8.GetBytes(body);
                    if (!req.SendChunked) req.ContentLength = dataBytes.Length;

                    using (var rs = req.GetRequestStream())
                    {
                        rs.Write(dataBytes, 0, dataBytes.Length);
                    }
                }
                else
                {
                    req.Method = "GET";
                    req.ContentLength = 0;
                }

                //  3. 응답 수신
                using (var resp = (HttpWebResponse)req.GetResponse())
                using (var s = resp.GetResponseStream())
                using (var reader = new StreamReader(s, Encoding.UTF8))
                {
                    if (!onlyresponse)
                    {
                        foreach (string key in resp.Headers.AllKeys)
                        {
                            result += $"{key}: {resp.Headers[key]}\r\n";
                        }
                        result += "\r\n";
                    }
                    result = reader.ReadToEnd();
                }

                //  4. 다음 전송을 위해 속성 초기화
                ClearProperties();
            }
            catch
            {
                throw;
            }
            return result;
        }

        public void Download(string downloadPath)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.Url))
                {
                    Download(this.Url, downloadPath);
                }
                else
                {
                    throw new Exception("다운로드 대상 Url이 null 입니다.");
                }
            }
            catch { throw; }
        }

        public void Download(string targeturl, string downloadPath)
        {
            HttpWebResponse response = null;
            Stream remoteStream = null;
            FileStream localStream = null;

            try
            {
                // 1. 요청 생성
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(targeturl);
                request.Method = "GET";

                // 필요시 타임아웃 설정 (예: 30초)
                request.Timeout = 30000;

                // 2. 응답 받기
                response = (HttpWebResponse)request.GetResponse();

                // 3. 저장할 폴더가 없으면 생성
                string directory = Path.GetDirectoryName(downloadPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // 4. 스트림 연결
                remoteStream = response.GetResponseStream();
                localStream = new FileStream(downloadPath, FileMode.Create, FileAccess.Write);

                // 5. 버퍼를 사용하여 파일 쓰기 (4KB 씩 읽음)
                byte[] buffer = new byte[4096];
                int bytesRead;

                // 스트림 끝까지 읽어서 로컬 파일에 씀
                while ((bytesRead = remoteStream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    localStream.Write(buffer, 0, bytesRead);
                }
            }
            catch
            {
                // 실패 시 생성된 0바이트 파일 등이 있다면 삭제하는 로직 추가 가능
                if (File.Exists(downloadPath)) File.Delete(downloadPath);
                throw;
            }
            //  finally 블록은 catch 블록 안에서 throw를 하더라도 무조건 실행되도록 보장되어 있다.
            finally
            {
                // 6. 리소스 해제 (중요)
                if (localStream != null) localStream.Close();
                if (remoteStream != null) remoteStream.Close();
                if (response != null) response.Close();
            }
        }

        private HttpWebRequest CreateHttpWebRequest(string url, Dictionary<string,string>headerDic, CookieContainer cookietool)
        {
            HttpWebRequest req = null;
            try
            {
                //  1. Url 검사
                if (string.IsNullOrEmpty(url))
                {
                    throw new Exception("Url is Null!");
                }

                //  2. HttpWebRequest 제작 시작
                req = (HttpWebRequest)WebRequest.Create(url);

                //  2.1. Header 채우기
                if (headerDic != null)
                {
                    if (headerDic.Count != 0)
                    {
                        foreach (KeyValuePair<string, string> kv in headerDic)
                        {
                            switch (kv.Key.ToLower().Replace("-",""))
                            {
                                //  httpwebrequest.header에 넣으면 안되는 key는 막는다.
                                case "method":
                                    req.Method = kv.Value.ToUpper();
                                    break;
                                case "accept":
                                    req.Accept = kv.Value;
                                    break;
                                case "contenttype":
                                    req.ContentType = kv.Value;
                                    break;
                                case "connection":
                                case "contentlength":
                                case "expect":
                                case "range":
                                case "keepalive":
                                    break;
                                case "referer":
                                    req.Referer = kv.Value;
                                    break;
                                case "ifmodifiedsince":
                                    req.IfModifiedSince = DateTime.Parse(kv.Value);
                                    break;
                                case "useragent":
                                    req.UserAgent = kv.Value;
                                    break;
                                case "host":
                                    req.Host = kv.Value;
                                    break;
                                default:
                                    try
                                    {
                                        req.Headers.Add(kv.Key, kv.Value);
                                    }
                                    catch
                                    {
                                        throw new Exception($"{kv.Key} 는 HttpWebRequest의 헤더에 추가할 수 없습니다. 속성에 추가해주세요.");
                                    }
                                    break;
                            }
                        }
                    }
                }

                if (cookietool != null)
                {
                    req.CookieContainer = cookietool;
                }
            }
            catch
            {
                throw;
            }
            return req;
        }
        private void ClearProperties()
        {
            this.Url = string.Empty;
            this.Header = new Headers();
            this.Body = string.Empty;
        }
    }
}
