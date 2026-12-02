using System.Collections.Generic;

namespace Osis.DI.Manager.Workspace
{
    public sealed class ServiceRecord
    {
        public string Org { get; set; }
        public string Code { get; set; }
        public bool ConRegistered { get; set; }
        public List<ParameterInfo> Inputs { get; set; }
        public List<DatasetInfo> Outputs { get; set; }
        public ServiceRecord() { Inputs = new List<ParameterInfo>(); Outputs = new List<DatasetInfo>(); }
        public string Key { get { return Org + "/" + Code; } }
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
    public sealed class StoredRecord
    {
        public string Org { get; set; }
        public string Code { get; set; }
        public List<ParameterInfo> Inputs { get; set; }
        public List<DatasetInfo> Outputs { get; set; }
    }
}
