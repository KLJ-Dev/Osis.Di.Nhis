using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace Osis.DI.Manager.Workspace
{
    /// <summary>HAR의 식별자·구조만 로컬에서 읽습니다. 원문 값, 쿠키 및 응답 본문은 산출물로 저장하지 않습니다.</summary>
    public static class HarDraftAnalyzer
    {
        private static Dictionary<string, object> Obj(object value) { return value as Dictionary<string, object>; }
        private static object Get(Dictionary<string, object> map, string key)
        { object val; return map != null && map.TryGetValue(key, out val) ? val : null; }
        private static string Str(object value) { return value == null ? "" : Convert.ToString(value); }
        private static object[] Arr(object value) { return value as object[] ?? new object[0]; }

        public static HarAnalysis Analyze(string harPath)
        {
            if (!File.Exists(harPath)) throw new FileNotFoundException("선택한 HAR 파일이 없습니다.", harPath);
            if (new FileInfo(harPath).Length > 30 * 1024 * 1024)
                throw new InvalidOperationException("30MB가 넘는 HAR은 이 초기 분석기에서 지원하지 않습니다.");
            var js = new JavaScriptSerializer { MaxJsonLength = 35 * 1024 * 1024, RecursionLimit = 90 };
            var root = Obj(js.DeserializeObject(File.ReadAllText(harPath, Encoding.UTF8)));
            var log = Obj(Get(root, "log"));
            if (log == null) throw new InvalidDataException("HAR log 객체가 없습니다.");
            var entries = Get(log, "entries") as object[];
            if (entries == null) throw new InvalidDataException("HAR log.entries 배열이 없습니다.");
            var result = new HarAnalysis { RequestCount = entries.Length };
            var inNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var outMap = new Dictionary<string, DatasetInfo>(StringComparer.OrdinalIgnoreCase);
            int step = 0;
            int requestIndex = 0;
            foreach (object item in entries.Take(600))
            {
                requestIndex++;
                var entry = Obj(item); var request = Obj(Get(entry,"request"));
                string method = Str(Get(request,"method"));
                string url = Str(Get(request,"url"));
                Uri uri;
                bool validUrl = Uri.TryCreate(url, UriKind.Absolute, out uri);
                string path = validUrl ? uri.AbsolutePath : "요청 경로 미확인";
                // CSS, JS, 이미지 등의 정적 리소스는 실행 Work 후보에서 제외합니다.
                string suffix = validUrl ? Path.GetExtension(uri.AbsolutePath).ToLowerInvariant() : "";
                bool staticFile = new[] {".js", ".css", ".png", ".jpg", ".jpeg", ".svg", ".ico", ".woff", ".woff2", ".map"}.Contains(suffix);
                if (!staticFile && !String.IsNullOrEmpty(method) && step < 60)
                {
                    step++;
                    // URL 경로 안에 있는 사업장 번호나 토큰도 생성 소스에 남기지 않습니다.
                    string initiator = Str(Get(Obj(Get(entry, "_initiator")), "type"));
                    if (!new[] {"script","parser","preload","other"}.Contains(initiator)) initiator = "미확인";
                    result.Works.Add(new WorkInfo { Number = step, Method = new[] {"GET","POST","PUT","PATCH","DELETE","HEAD","OPTIONS"}.Contains(method) ? method : "OTHER",
                        UrlPath = "HAR #" + requestIndex + " · Initiator " + initiator });
                }
                string evidence = "HAR #" + requestIndex + " ";
                foreach (object o in Arr(Get(request,"queryString"))) AddParam(Obj(o), evidence + "쿼리", inNames, result);
                var post = Obj(Get(request,"postData"));
                foreach (object o in Arr(Get(post,"params"))) AddParam(Obj(o), evidence + "요청", inNames, result);
                string postText = Str(Get(post,"text"));
                if (!String.IsNullOrWhiteSpace(postText) && postText.Length < 1024*1024)
                {
                    if (postText.TrimStart().StartsWith("{") || postText.TrimStart().StartsWith("["))
                    {
                        try { AnalyzeRequestObject(js.DeserializeObject(postText), inNames, result, 0, evidence); }
                        catch (ArgumentException) { }
                        catch (InvalidOperationException) { }
                    }
                    else if (postText.Contains("="))
                        foreach (var s in postText.Split('&').Take(100))
                        { var n = s.Split('=')[0]; if (n.Length < 60) AddInput(Uri.UnescapeDataString(n), evidence + "폼", inNames, result); }
                }
                var response = Obj(Get(entry,"response"));
                var content = Obj(Get(response,"content"));
                string body = Str(Get(content,"text"));
                if (String.Equals(Str(Get(content,"encoding")),"base64",StringComparison.OrdinalIgnoreCase))
                { try { if (body.Length < 4000000) body = Encoding.UTF8.GetString(Convert.FromBase64String(body)); else body = ""; } catch (FormatException) { body = ""; } }
                if (!String.IsNullOrWhiteSpace(body) && body.Length < 3*1024*1024 && (body.TrimStart().StartsWith("{") || body.TrimStart().StartsWith("[")))
                {
                    try { AnalyzeResponseObject(js.DeserializeObject(body), outMap, 0); }
                    catch (ArgumentException) { }
                    catch (InvalidOperationException) { }
                }
            }
            result.Outputs.AddRange(outMap.Values.OrderBy(x=>x.Name));
            return result;
        }
        private static bool ValidName(string name) { return name != null && System.Text.RegularExpressions.Regex.IsMatch(name, @"\A[A-Za-z_][A-Za-z0-9_]{0,47}\z"); }
        private static void AddParam(Dictionary<string, object> obj, string source, HashSet<string> known, HarAnalysis result)
        { if (obj != null) AddInput(Str(Get(obj,"name")), source, known, result); }
        private static void AddInput(string name, string source, HashSet<string> known, HarAnalysis result)
        {
            if (!ValidName(name) || result.Inputs.Count >= 100 || !known.Add(name)) return;
            result.Inputs.Add(new ParameterInfo { Name=name, Group="HAR 요청 필드", Evidence=source });
        }
        private static void AnalyzeRequestObject(object value, HashSet<string> known, HarAnalysis result, int depth, string evidence)
        {
            if (depth > 4) return;
            var obj = Obj(value);
            if (obj != null)
            {
                foreach (var pair in obj.Take(60))
                {
                    if (pair.Key.StartsWith("ds", StringComparison.OrdinalIgnoreCase))
                        AnalyzeRequestObject(pair.Value, known, result, depth+1, evidence);
                    else if (pair.Value is object[] || pair.Value is Dictionary<string,object>)
                        AnalyzeRequestObject(pair.Value,known,result,depth+1, evidence);
                    else AddInput(pair.Key,evidence + "POST 필드",known,result);
                }
            }
            else foreach(var item in Arr(value).Take(2)) AnalyzeRequestObject(item,known,result,depth+1, evidence);
        }
        private static void AnalyzeResponseObject(object value, Dictionary<string, DatasetInfo> outputs, int depth)
        {
            if (depth > 3 || outputs.Count >= 50) return;
            var map = Obj(value);
            if (map == null)
            {
                if (depth == 0 && value is object[])
                    AnalyzeResponseObject(new Dictionary<string,object> { { "rows", value } }, outputs, 1);
                return;
            }
            foreach(var pair in map.Take(80))
            {
                var values = pair.Value as object[];
                if (ValidName(pair.Key) && values != null && (pair.Key.StartsWith("ds",StringComparison.OrdinalIgnoreCase) || values.Take(3).Any(row => Obj(row) != null)))
                {
                    DatasetInfo ds;
                    if (!outputs.TryGetValue(pair.Key,out ds)) outputs[pair.Key] = ds = new DatasetInfo { Name=pair.Key };
                    foreach(var row in values.Take(3))
                    {
                        var fields = Obj(row); if (fields==null) continue;
                        foreach(var name in fields.Keys.Take(100)) if (ValidName(name) && ds.Fields.Count < 100 && !ds.Fields.Contains(name)) ds.Fields.Add(name);
                    }
                }
                else if (pair.Value is Dictionary<string,object>) AnalyzeResponseObject(pair.Value,outputs,depth+1);
            }
        }
    }
}
