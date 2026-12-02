using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace Osis.DI.Manager.Workspace
{
    public sealed class ServiceRecord
    {
        public string Org { get; set; }
        public string Code { get; set; }
        public bool ConRegistered { get; set; }
        public bool IsLocalDraft { get; set; }
        public bool LoginRequired { get; set; }
        public string FeatureUrl { get; set; }
        public string HarPath { get; set; }
        public List<string> Screenshots { get; set; }
        public string GeneratedDirectory { get; set; }
        public List<ParameterInfo> Inputs { get; set; }
        public List<DatasetInfo> Outputs { get; set; }
        public List<WorkInfo> Works { get; set; }
        public ServiceRecord() { Screenshots = new List<string>(); Inputs = new List<ParameterInfo>(); Outputs = new List<DatasetInfo>(); Works = new List<WorkInfo>(); }
        public string Key { get { return Org + "/" + Code; } }
        public string Folder { get { return Path.Combine(GeneratedDirectory ?? ServiceStore.ServiceFolder(Org, Code), ""); } }
        public string ParameterPath { get { return Path.Combine(Folder, Code + ".Parameters.cs"); } }
        public string WorkPath { get { return Path.Combine(Folder, Code + ".Work.cs"); } }
        public string WorkflowPath { get { return Path.Combine(Folder, Code + ".WorkFlow.cs"); } }
        public string ServicePath { get { return Path.Combine(Folder, Code + ".Service.cs"); } }
        public string ViewPath { get { return Path.Combine(Folder, Code + "View.xaml"); } }
        public bool HasAnyOutput { get { return File.Exists(WorkPath) || File.Exists(WorkflowPath) || File.Exists(ServicePath) || File.Exists(ViewPath); } }
    }

    public sealed class ParameterInfo
    {
        public string Name { get; set; }
        public string Group { get; set; }
        public bool Required { get; set; }
        public string Evidence { get; set; }
    }
    public sealed class DatasetInfo
    {
        public string Name { get; set; }
        public List<string> Fields { get; set; }
        public DatasetInfo() { Fields = new List<string>(); }
    }
    public sealed class WorkInfo
    {
        public int Number { get; set; }
        public string Method { get; set; }
        public string UrlPath { get; set; }
    }
    public sealed class HarAnalysis
    {
        public List<ParameterInfo> Inputs { get; private set; }
        public List<DatasetInfo> Outputs { get; private set; }
        public List<WorkInfo> Works { get; private set; }
        public int RequestCount { get; set; }
        public HarAnalysis()
        {
            Inputs = new List<ParameterInfo>();
            Outputs = new List<DatasetInfo>();
            Works = new List<WorkInfo>();
        }
    }

    public sealed class StoredRecord
    {
        public bool IsLocalDraft { get; set; }
        public string Org { get; set; }
        public string Code { get; set; }
        public string FeatureUrl { get; set; }
        public string HarPath { get; set; }
        public List<string> Screenshots { get; set; }
        public List<ParameterInfo> Inputs { get; set; }
        public List<DatasetInfo> Outputs { get; set; }
        public List<WorkInfo> Works { get; set; }
    }

    public static class ServiceStore
    {
        public static string Root { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OSIS", "DI.Manager", "ServiceDrafts"); } }
        public static string ServiceFolder(string org, string svc) { return Path.Combine(Root, org, svc); }
        public static List<ServiceRecord> Load()
        {
            try
            {
                string file = Path.Combine(Root, "services.json");
                if (!File.Exists(file)) return new List<ServiceRecord>();
                var serializer = new JavaScriptSerializer { MaxJsonLength = 2 * 1024 * 1024 };
                var data = serializer.Deserialize<List<StoredRecord>>(File.ReadAllText(file, Encoding.UTF8));
                if (data == null) return new List<ServiceRecord>();
                return data.Where(x => x != null && SafeCode(x.Org) && SafeCode(x.Code))
                    .Select(x => new ServiceRecord { Org=x.Org, Code=x.Code, IsLocalDraft=x.IsLocalDraft, FeatureUrl=x.FeatureUrl, HarPath=x.HarPath, Screenshots=x.Screenshots ?? new List<string>(), Inputs=x.Inputs ?? new List<ParameterInfo>(), Outputs=x.Outputs ?? new List<DatasetInfo>(), Works=x.Works ?? new List<WorkInfo>(), GeneratedDirectory=ServiceFolder(x.Org,x.Code) }).ToList();
            }
            catch (Exception) { return new List<ServiceRecord>(); }
        }
        public static void Save(IEnumerable<ServiceRecord> records)
        {
            Directory.CreateDirectory(Root);
            var serializer = new JavaScriptSerializer { MaxJsonLength = 2 * 1024 * 1024 };
            string file = Path.Combine(Root, "services.json");
            string temp = file + ".tmp";
            File.WriteAllText(temp, serializer.Serialize(records.Select(x => new StoredRecord { Org=x.Org, Code=x.Code, IsLocalDraft=x.IsLocalDraft, FeatureUrl=x.FeatureUrl, HarPath=x.HarPath, Screenshots=x.Screenshots, Inputs=x.Inputs, Outputs=x.Outputs, Works=x.Works }).ToList()), Encoding.UTF8);
            if (File.Exists(file)) File.Replace(temp, file, null);
            else File.Move(temp, file);
        }
        public static bool SafeCode(string text)
        {
            return !String.IsNullOrEmpty(text) && text.Length <= 64 &&
                (Char.IsLetter(text[0]) || text[0] == '_') &&
                text.All(ch => ch == '_' || (ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9'));
        }
    }
}
