using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Data;
using Osis.DI.Con.Cert;
using Osis.DI.Con.Common;
using Osis.DI.Tools.SSV;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Web.Script.Serialization;

namespace Osis.DI.Manager.Workspace
{

    public partial class ServiceCallControl : UserControl
    {
        private readonly List<ServiceRecord> records = new List<ServiceRecord>();
        private bool refreshing;
        private bool uiReady;
        private TextBlock uiFooter;
        private TextBox uiSearchBox;
        private TreeView uiServiceTree;
        private TextBlock uiOrgText;
        private TextBlock uiCodeText;
        private TextBlock uiNameText;
        private TextBlock uiResultText;
        private TextBlock uiDatasetCount;
        private TextBlock uiElapsedText;
        private TextBox uiLogBox;
        private DataGrid uiInputGrid;
        private TreeView uiOutputTree;
        private T GetRequiredControl<T>(string name) where T : FrameworkElement
        {
            var control = FindName(name) as T;
            if (control == null) throw new InvalidOperationException("ServiceCallControl XAML: " + name);
            return control;
        }

        private ServiceRecord selected;
        private List<InputRow> inputRows = new List<InputRow>();
        public sealed class InputRow : INotifyPropertyChanged
        {
            public string TypeName { get { return "String"; } }
            public string Name { get; set; }
            public string Group { get; set; }
            public bool Required { get; set; }
            public string Evidence { get; set; }
            private string value;
            public string Value { get { return value; } set { if(this.value==value)return; this.value=value; var h=PropertyChanged; if(h!=null)h(this,new PropertyChangedEventArgs("Value")); } }
            public event PropertyChangedEventHandler PropertyChanged;
            public bool IsSecret { get { string n=(Name??"").ToLowerInvariant(); return n.Contains("pw") || n.Contains("password"); } }
        }
        private static string Normalize(string name) { return (name??"").Replace("_", "").Replace(".", "").ToUpperInvariant(); }
        private static bool CertInfoRow(InputRow r) { return Normalize(r.Name).EndsWith("CERTINFO"); }
        private static bool CertPwRow(InputRow r) { return Normalize(r.Name).EndsWith("CERTPW"); }
        private void Password_Loaded(object sender, RoutedEventArgs e)
        {
            var box=(PasswordBox)sender; var row=box.DataContext as InputRow;
            if(row!=null && row.IsSecret && box.Password!=(row.Value??"")) box.Password=row.Value??"";
        }
        private void Password_ContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var box = (PasswordBox)sender;
            var row = e.NewValue as InputRow;
            box.Password = row == null ? "" : row.Value ?? "";
        }
        private void Password_Changed(object sender, RoutedEventArgs e)
        {
            var box=(PasswordBox)sender; var row=box.DataContext as InputRow;
            if(row!=null && row.IsSecret && box.IsKeyboardFocusWithin) row.Value=box.Password;
        }
        private void Cert_Click(object sender, RoutedEventArgs e)
        {
            if(selected==null)return;
            try
            {
                var form = new CertForm { Owner = Window.GetWindow(this) };
                if (form.ShowDialog() != true) return;
                var result = form.getResultData();
                if (result == null) return;
                inputRows.First(CertInfoRow).Value = result.certInfo;
                inputRows.First(CertPwRow).Value = result.certPw;
                uiInputGrid.ItemsSource = null;
                uiInputGrid.ItemsSource = inputRows;
                Log("인증서 선택 완료 · CERTINFO, CERTPW 반영");
            }
            catch (Exception ex) { Log("인증서 도구 오류 · " + ex.GetType().Name); }
        }
        private void SetActionButtons(bool certificateEnabled, bool runEnabled)
        {
            var cert = FindName("CertButton") as Button;
            var run = FindName("RunButton") as Button;
            if (cert != null) cert.IsEnabled = certificateEnabled;
            if (run != null) run.IsEnabled = runEnabled;
        }

        private void Run_Click(object sender, RoutedEventArgs e)
        {
            if(selected==null)return;
            uiElapsedText.Text = uiDatasetCount.Text = "-";
            uiOutputTree.Items.Clear();
            uiInputGrid.CommitEdit(DataGridEditingUnit.Cell,true); uiInputGrid.CommitEdit(DataGridEditingUnit.Row,true);
            var missing=inputRows.Where(r=>r.Required && String.IsNullOrWhiteSpace(r.Value)).Select(r=>r.Name).ToList();
            if(missing.Count>0) { uiResultText.Text="입력 확인 필요"; uiResultText.Foreground=Brushes.Firebrick; Log("[WARN] 필수 입력 누락: "+String.Join(", ",missing.ToArray())); return; }
            var service = selected;
            var parameters = new ParameterList(inputRows.Select(row =>
                new Parameter(row.Name, row.Required, null, row.Value)));
            if (!String.Equals(parameters["orgCd"], service.Org, StringComparison.OrdinalIgnoreCase) ||
                !String.Equals(parameters["svcCd"], service.Code, StringComparison.OrdinalIgnoreCase))
            {
                uiResultText.Text = "코드 확인 필요";
                Log("입력한 기관·서비스 코드가 트리 선택과 다릅니다.");
                return;
            }
            Log("호출 Parameter " + parameters.Count + "개 설정");
            uiOutputTree.Items.Clear();
            uiResultText.Text = "실행 중";
            var owner = Window.GetWindow(this);
            CancelEventHandler waitForCall = delegate(object window, CancelEventArgs close) { close.Cancel = true; };
            if (owner != null) owner.Closing += waitForCall;
            IsEnabled = false;
            var timer = Stopwatch.StartNew();
            var worker = new BackgroundWorker();
            worker.DoWork += delegate(object source, DoWorkEventArgs args)
            {
                try { args.Result = Con.Api.ExecuteApi(service.Org, service.Code, parameters); }
                finally { timer.Stop(); parameters.Clear(); }
            };
            worker.RunWorkerCompleted += delegate(object source, RunWorkerCompletedEventArgs args)
            {
                worker.Dispose();
                if (owner != null) owner.Closing -= waitForCall;
                IsEnabled = true;
                if (!IsLoaded) return;
                uiElapsedText.Text = timer.Elapsed.TotalSeconds.ToString("0.00") + " 초";
                if (args.Error != null)
                {
                    uiResultText.Text = "호출 실패";
                    uiResultText.Foreground = Brushes.Firebrick;
                    Log("서비스 호출 실패 · " + args.Error.GetBaseException().GetType().Name);
                    return;
                }
                var result = (Result)args.Result;
                uiResultText.Text = result.success ? "성공" : "실패";
                uiResultText.Foreground = result.success ? Brushes.SeaGreen : Brushes.Firebrick;
                Log("서비스 처리 결과 · " + uiResultText.Text);
                try
                {
                    var tables = result.data as DataSet;
                    var table = result.data as DataTable;
                    var payload = result.data as string;
                    bool ssv = payload != null && payload.StartsWith("SSV:", StringComparison.OrdinalIgnoreCase);
                    if (ssv) tables = SsvCsvHelper.SsvToDataSet(payload);
                    var returned = tables == null ? Enumerable.Empty<DataTable>() :
                        tables.Tables.Cast<DataTable>().Where(t => !ssv || t.TableName != "__meta");
                    if (table != null) returned = new[] { table };
                    foreach (var item in returned)
                        ShowDataset(item.TableName, item.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
                    uiDatasetCount.Text = uiOutputTree.Items.Count + "개";
                    if (uiOutputTree.Items.Count == 0) uiOutputTree.Items.Add("반환된 Dataset 없음");
                }
                catch (Exception ex) { uiOutputTree.Items.Clear(); Log("출력 구조 해석 실패 · " + ex.GetType().Name); }
            };
            Log("서비스 실행 · " + service.Key);
            worker.RunWorkerAsync();
        }

        private void ShowDataset(string name, IEnumerable<string> fields)
        {
            var node = new TreeViewItem { Header = name, IsExpanded = true };
            foreach (var field in fields)
                node.Items.Add(new TreeViewItem { Header = (field + "    " + Describe(field)).TrimEnd() });
            uiOutputTree.Items.Add(node);
        }

        private static string Describe(string name)
        {
            switch (Normalize(name))
            {
                case "APPCD": return "애플리케이션 코드";
                case "ORGCD": return "기관 코드";
                case "SVCCD": return "서비스 코드";
                case "CERTINFO": return "인증서 정보";
                case "CERTPW": return "인증서 비밀번호";
                case "IDNUM": return "로그인 식별번호";
                case "MDTFIRMNM": return "수임 사업장명";
                case "MDTFIRMMGMTNO": return "수임 사업장 관리번호";
                case "UGROUPFG": return "사용자 세부 구분";
                case "USERGROUPFG": return "사용자 구분";
                case "DOCID": return "문서 종류";
                case "PROGSTAT": return "처리 상태";
                case "FROMDATE": return "조회 시작일";
                case "TODATE": return "조회 종료일";
                case "GOJIYYYYMM": return "고지 연월";
                case "GOJICHASU": return "고지 차수";
                case "WRTCHASU": return "작성 차수";
                case "WRTDUPSEQ": return "중복 작성 순번";
                default: return "";
            }
        }

        private void AddParameters(ParameterList definitions, string group, ServiceRecord record)
        {
            foreach (var definition in definitions)
            {
                if (inputRows.Any(row => String.Equals(row.Name, definition.Name, StringComparison.OrdinalIgnoreCase))) continue;
                var value = definition.DefaultValue;
                if (Normalize(definition.Name) == "ORGCD") value = record.Org;
                if (Normalize(definition.Name) == "SVCCD") value = record.Code;
                inputRows.Add(new InputRow { Name = definition.Name, Group = group, Required = definition.Required,
                    Evidence = Describe(definition.Name), Value = value });
            }
        }

        private string catalogWarning;
        public ServiceCallControl()
        {
            InitializeComponent();
            uiFooter = GetRequiredControl<TextBlock>("Footer");
            uiSearchBox = GetRequiredControl<TextBox>("SearchBox");
            uiServiceTree = GetRequiredControl<TreeView>("ServiceTree");
            uiOrgText = GetRequiredControl<TextBlock>("OrgText");
            uiCodeText = GetRequiredControl<TextBlock>("CodeText");
            uiNameText = GetRequiredControl<TextBlock>("NameText");
            uiResultText = GetRequiredControl<TextBlock>("ResultText");
            uiDatasetCount = GetRequiredControl<TextBlock>("DatasetCount");
            uiElapsedText = GetRequiredControl<TextBlock>("ElapsedText");
            uiLogBox = GetRequiredControl<TextBox>("LogBox");
            uiInputGrid = GetRequiredControl<DataGrid>("InputGrid");
            uiOutputTree = GetRequiredControl<TreeView>("OutputTree");
            uiReady = true;
            Unloaded += (s,e) => ClearSelection();
            Loaded += (s,e) => Reload();
        }
        private static string OrgName(string org)
        {
            switch (org.ToUpperInvariant()) { case "NHIS": return "건강보험공단"; case "NPS": return "국민연금공단"; case "COMWEL": return "근로복지공단"; case "HOMETAX": return "홈택스"; default: return org; }
        }
        private static string ServiceName(ServiceRecord r)
        {
            if (r.Code == "LOGIN") return "로그인";
            if (r.Org == "NHIS" && r.Code == "WETC_110") return "받은문서 목록 조회";
            if (r.Org == "NHIS" && r.Code == "WETC_111") return "가입자 고지 상세조회";
            if (r.Org == "NHIS" && r.Code == "WETC_115") return "문서별 고지 상세조회";
            if (r.Org == "COMWEL" && r.Code == "WL0502") return "보험료 조회 (HAR 초안)";
            return "서비스명 미확인";
        }
        private void Reload_Click(object sender, RoutedEventArgs e) { Reload(); }
        private void Reload()
        {
            records.Clear(); catalogWarning = null;
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SampleData", "ConServiceCatalog.json");
                var catalog = new JavaScriptSerializer().Deserialize<List<StoredRecord>>(File.ReadAllText(path));
                foreach (var r in catalog) records.Add(new ServiceRecord { Org=r.Org, Code=r.Code, Inputs=r.Inputs ?? new List<ParameterInfo>(), Outputs=r.Outputs ?? new List<DatasetInfo>(), ConRegistered=true });
            }
            catch (Exception ex) { catalogWarning = "Con 정의 목록 로드 실패: " + ex.GetType().Name; }
            try
            {
                var registered = Con.Api.GetOrgSvcDic();
                var catalog = records.ToList();
                records.Clear();
                foreach (var org in registered)
                    foreach (var code in org.Value)
                    {
                        var record = catalog.FirstOrDefault(x => x.Org == org.Key && x.Code == code)
                            ?? new ServiceRecord { Org = org.Key, Code = code };
                        records.Add(record);
                    }
            }
            catch (Exception ex) { records.Clear(); catalogWarning = "Con 서비스 목록 로드 실패 · " + ex.GetType().Name; }
            BuildTree();
        }
        private void Search_Changed(object sender, TextChangedEventArgs e) { if (uiReady) BuildTree(); }
        private void BuildTree()
        {
            refreshing=true;
            try
            {
                uiServiceTree.Items.Clear();
                string q=uiSearchBox.Text.Trim();
                foreach (string org in new[]{"NHIS","NPS","COMWEL","HOMETAX"}.Concat(records.Select(x=>x.Org)).Distinct())
                {
                    var matches=records.Where(x=>x.Org==org && (x.Code.IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0 || org.IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0 || OrgName(org).Contains(q))).OrderBy(x=>x.Code).ToList();
                    if (matches.Count==0 && q.Length>0) continue;
                    var parent=new TreeViewItem { Header=OrgName(org)+" ("+org+")", IsExpanded=true, FontWeight=FontWeights.Bold, Margin=new Thickness(2,5,0,2) };
                    foreach (var r in matches) parent.Items.Add(new TreeViewItem { Header=r.Code, Tag=r, FontWeight=FontWeights.Normal, Margin=new Thickness(3,4,0,4), ToolTip="Con 등록 서비스" });
                    uiServiceTree.Items.Add(parent);
                }
            }
            finally { refreshing=false; }
            ClearSelection();
        }
        private void ClearSelection()
        {
            selected=null; foreach(var row in inputRows)row.Value=null; inputRows.Clear(); SetActionButtons(false, false);
            uiOrgText.Text=uiCodeText.Text=uiNameText.Text="-"; uiResultText.Text="대기"; uiResultText.Foreground=Brushes.SlateGray; uiDatasetCount.Text=uiElapsedText.Text="-";
            uiInputGrid.ItemsSource=null; uiOutputTree.Items.Clear(); uiLogBox.Clear();
            if(catalogWarning!=null) Log(catalogWarning);
            uiFooter.Text="기관과 서비스를 선택하세요.";
        }
        private void Tree_Changed(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if(!uiReady || refreshing) return;
            var node=e.NewValue as TreeViewItem;
            var r=node==null?null:node.Tag as ServiceRecord;
            ClearSelection(); if(r==null)return;
            uiOrgText.Text = OrgName(r.Org);
            uiCodeText.Text = r.Code;
            uiNameText.Text = ServiceName(r);
            try
            {
                AddParameters(BaseParameters.GetParameterDefinitions(), "기본", r);
                if (Con.Api.GetServiceAttribute(r.Org, r.Code).NeedLogin)
                    AddParameters(Con.Api.GetSvcInfo(r.Org, "LOGIN").paramters, "로그인", r);
                AddParameters(Con.Api.GetSvcInfo(r.Org, r.Code).paramters, r.Code == "LOGIN" ? "로그인" : "업무", r);
                uiInputGrid.ItemsSource = inputRows;
                foreach (var ds in r.Outputs) ShowDataset(ds.Name, ds.Fields);
                if (r.Outputs.Count == 0) uiOutputTree.Items.Add("실행 후 출력 구조를 표시합니다.");
                selected = r;
                SetActionButtons(inputRows.Any(CertInfoRow) && inputRows.Any(CertPwRow), true);
                Log("Con 서비스 로드 · " + r.Key);
                Log("입력 Parameter " + inputRows.Count + "개 구성");
                uiFooter.Text = r.Key;
            }
            catch(Exception ex) { uiResultText.Text="로드 실패"; uiResultText.Foreground=Brushes.Firebrick; Log("[ERROR] "+ex.GetType().Name); }
        }
        private void Log(string message) { uiLogBox.AppendText("["+DateTime.Now.ToString("HH:mm:ss.fff")+"] "+message+Environment.NewLine); uiLogBox.ScrollToEnd(); }
    }
}
