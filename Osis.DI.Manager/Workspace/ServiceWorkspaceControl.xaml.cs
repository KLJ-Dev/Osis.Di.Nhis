using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Markup;
using System.Xml.Linq;
using System.ComponentModel;
using System.Text;

namespace Osis.DI.Manager.Workspace
{
    public partial class ServiceWorkspaceControl : UserControl
    {
        private readonly List<ServiceRecord> services = new List<ServiceRecord>();
        private ServiceRecord selected;
        private bool refreshing;
        private List<string> availableOrganizations = new List<string>();
        private string pendingView;
        private Dictionary<string,string> draftFiles;

        public ServiceWorkspaceControl()
        {
            InitializeComponent();
            Loaded += (s,e) => { if (services.Count == 0) RefreshServices(null); };
        }
        private Window OwnerWindow { get { return Window.GetWindow(this); } }
        private void RefreshServices(string selectKey)
        {
            refreshing=true;
            try
            {
                services.Clear();
                services.AddRange(ServiceStore.Load());
                availableOrganizations = new List<string> { "NHIS", "NPS", "COMWEL", "HOMETAX" };
                // 확정 시안의 서비스 목록은 로컬 초안의 시작점입니다.
                foreach (var key in new[] { "NHIS/LOGIN", "NHIS/WETC_110", "COMWEL/LOGIN", "COMWEL/WL0502", "NPS/LOGIN", "HOMETAX/LOGIN" })
                {
                    string[] id = key.Split('/');
                    if (!services.Any(item => String.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase)))
                        services.Add(new ServiceRecord { Org = id[0], Code = id[1] });
                }
                services.Sort((a,b)=> { int org=String.Compare(a.Org,b.Org,StringComparison.OrdinalIgnoreCase); return org!=0?org:String.Compare(a.Code,b.Code,StringComparison.OrdinalIgnoreCase); });
                selected=selectKey==null?null:services.FirstOrDefault(x=>String.Equals(x.Key,selectKey,StringComparison.OrdinalIgnoreCase));
                RefreshTree();
                ShowSelected();
                TreeStatus.Text = "서비스 " + services.Count + "개";
            }
            finally { refreshing=false; }
        }
        private void RefreshTree()
        {
            if (ServiceTree==null)return;
            refreshing=true;
            ServiceTree.Items.Clear();
            string q=(SearchBox==null?"":SearchBox.Text ?? "").Trim();
            foreach(var group in services.GroupBy(x=>x.Org).OrderBy(x=>x.Key))
            {
                var filtered=group.Where(x=>x.Code.IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0 || x.Org.IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0).ToList();
                if(filtered.Count==0)continue;
                var orgNode=new TreeViewItem { Header=group.Key+"  ("+filtered.Count+")", IsExpanded=true, FontWeight=FontWeights.SemiBold, Foreground=new SolidColorBrush(Color.FromRgb(44,69,105)), Margin=new Thickness(2,5,0,1) };
                foreach(var s in filtered)
                {
                    var leaf=new TreeViewItem { Tag=s, FontWeight=FontWeights.Normal, Foreground=new SolidColorBrush(Color.FromRgb(48,69,91)), Margin=new Thickness(3,4,0,4) };
                    var row=new StackPanel { Orientation=Orientation.Horizontal };
                    row.Children.Add(new TextBlock { Text=s.Code.Equals("LOGIN",StringComparison.OrdinalIgnoreCase)?"🔐":"◇", FontSize=14, Width=27, Foreground=Brushes.SteelBlue });
                    row.Children.Add(new TextBlock { Text=s.Code, FontFamily=new FontFamily("Consolas"), FontWeight=FontWeights.SemiBold });
                    if(s.HasAnyOutput) row.Children.Add(new TextBlock { Text="  ◇ 파일 초안", Foreground=Brushes.SteelBlue, FontSize=10 });
                    leaf.Header=row;orgNode.Items.Add(leaf);
                    if(selected!=null && String.Equals(selected.Key,s.Key,StringComparison.OrdinalIgnoreCase))leaf.IsSelected=true;
                }
                ServiceTree.Items.Add(orgNode);
            }
            refreshing=false;
        }
        private void ServiceTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (refreshing)return;
            var node=ServiceTree.SelectedItem as TreeViewItem;
            var record=node==null?null:node.Tag as ServiceRecord;
            if(record==null)return;
            selected=record;ShowSelected();
        }
        private void ShowSelected()
        {
            draftFiles=null;
            pendingView = null;
            DraftApprovalCheck.IsChecked=false; SaveDraftButton.IsEnabled=false;
            PreviewHost.Content=null;PreviewEmpty.Visibility=Visibility.Collapsed;
            ScreenshotImage.Source=null;ScreenshotEmpty.Visibility=Visibility.Visible;
            InputPanel.Children.Clear();OutputPanel.Children.Clear();
            if(selected==null)
            {
                ServiceNameText.Text="선택된 서비스 없음";ServiceDetailText.Text="기관 / 서비스 정보";SelectedSummary.Text="서비스를 선택하세요";
                AssetsText.Text="HAR 없음 · 스크린샷 0장"; BuildHelp.Text="서비스를 선택하고 HAR를 등록하세요.";
                WorkSummary.Text="미생성"; FlowSummary.Text="미생성";
                foreach(var t in new[]{ParameterPathText,WorkPathText,FlowPathText,ServicePathText,ViewPathText})t.Text="서비스 미선택";
                foreach(var t in new[]{StateService,StateParameter,StateWork,StateFlow,StateView}) SetStatus(t,false);
                EvidenceProgress.Value=0; PreviewStatus.Text="VIEW 없음 · 초기 작업공간"; FooterText.Text="서비스 선택 대기";
                return;
            }
            ServiceNameText.Text=selected.Code; ServiceDetailText.Text=selected.Org+" / "+selected.Code+(selected.LoginRequired?" · 로그인 필요":"");
            SelectedSummary.Text=selected.Key;
            ParameterPathText.Text=selected.ParameterPath;
            string har=String.IsNullOrWhiteSpace(selected.HarPath)?"없음":Path.GetFileName(selected.HarPath);
            int count=selected.Screenshots==null?0:selected.Screenshots.Count;
            AssetsText.Text="HAR: "+har+" · 스크린샷 "+count+"장";
            BuildHelp.Text="등록한 HAR에서 화면과 코드 초안을 제작합니다.";
            EvidenceProgress.Value=(File.Exists(selected.HarPath)?1:0)+(count>0?1:0)+(selected.Inputs.Count>0?1:0)+(File.Exists(selected.ViewPath)?1:0);
            SetStatus(StateService,File.Exists(selected.ServicePath));
            var inputList=selected.Inputs;
            SetStatus(StateParameter,inputList.Count>0);
            SetStatus(StateWork,File.Exists(selected.WorkPath));SetStatus(StateFlow,File.Exists(selected.WorkflowPath));SetStatus(StateView,File.Exists(selected.ViewPath));
            RenderInputs(inputList);
            RenderOutputs(selected.Outputs);
            WorkSummary.Text=selected.Works.Count==0?"Work 후보 없음":String.Join("\n",selected.Works.Take(16).Select(x=>String.Format("{0:00}. {1} {2}",x.Number,x.Method,x.UrlPath)).ToArray());
            FlowSummary.Text=selected.Works.Count==0?"Workflow 후보 없음":"HAR 요청순서 후보 "+selected.Works.Count+"단계 (입출력 의존관계 검토 필요)";
            ShowPath(WorkPathText,selected.WorkPath);ShowPath(FlowPathText,selected.WorkflowPath);ShowPath(ServicePathText,selected.ServicePath);ShowPath(ViewPathText,selected.ViewPath);
            if (File.Exists(selected.ViewPath))
            {
                PreviewEmpty.Visibility=Visibility.Collapsed;
                // 저장된 View의 XAML과 중앙 미리보기가 서로 다르지 않도록 동일 파일을 읽습니다.
                try { PreviewHost.Content = LoadReviewedView(selected.ViewPath); }
                catch(Exception ex) { PreviewHost.Content=null; PreviewStatus.Text="저장 View 로딩 실패: "+ex.Message; }
                if(PreviewHost.Content!=null)
                    PreviewStatus.Text="저장된 WPF View 초안 · 검토용 / 실데이터 바인딩 없음";
            }
            else
            {
                PreviewStatus.Text="VIEW 없음 · 생성 전 / 중앙 빈 화면";
            }
            string image=selected.Screenshots.FirstOrDefault(File.Exists);
            if(image!=null)
            {
                try
                {
                    var bitmap=new BitmapImage();bitmap.BeginInit();bitmap.CacheOption=BitmapCacheOption.OnLoad;bitmap.UriSource=new Uri(image,UriKind.Absolute);bitmap.EndInit();bitmap.Freeze();
                    ScreenshotImage.Source=bitmap;ScreenshotEmpty.Visibility=Visibility.Collapsed;
                }
                catch(Exception) { ScreenshotImage.Source=null;ScreenshotEmpty.Visibility=Visibility.Visible; }
            }
            FooterText.Text=selected.Key+" · 로컬 초안 작업공간";
        }
        private static void SetStatus(TextBlock block,bool exists)
        { block.Text=exists?"✓":"○";block.Foreground=exists?Brushes.SeaGreen:Brushes.SlateGray;block.ToolTip=exists?"정의 또는 파일 확인됨":"없음 또는 미생성"; }
        private static void ShowPath(TextBlock block,string path)
        { block.Text=(File.Exists(path)?"생성됨 · ":"미생성 · 예정 경로: ")+path;block.ToolTip=path; }
        private void RenderInputs(IEnumerable<ParameterInfo> inputs)
        {
            var items=inputs.ToList();
            if(items.Count==0) { InputPanel.Children.Add(Hint("정의된 입력값 없음 · HAR 분석 필요"));return; }
            foreach(var g in items.GroupBy(x=>x.Group).OrderBy(x=>x.Key=="공통"?0:x.Key=="로그인"?1:x.Key=="서비스"?2:3))
            {
                InputPanel.Children.Add(Heading(g.Key+" ("+g.Count()+")"));
                foreach(var p in g.Take(65)) InputPanel.Children.Add(Row(p.Name,(p.Required?"필수 · ":"")+p.Evidence));
            }
        }
        private void RenderOutputs(IEnumerable<DatasetInfo> outputs)
        {
            var sets=outputs.ToList();
            if(sets.Count==0) { OutputPanel.Children.Add(Hint("Dataset 미확인 · HAR 분석 필요"));return; }
            foreach(var ds in sets)
            {
                OutputPanel.Children.Add(Heading(ds.Name+"  · "+ds.Fields.Count+"개 필드"));
                foreach(var field in ds.Fields.Take(60))OutputPanel.Children.Add(Row(field,"조회 전"));
                if(ds.Fields.Count==0)OutputPanel.Children.Add(Hint("HAR에서 필드가 확인되지 않음"));
            }
        }
        private static TextBlock Hint(string text) { return new TextBlock { Text=text, TextWrapping=TextWrapping.Wrap, Foreground=Brushes.SlateGray, FontSize=11, Margin=new Thickness(2,4,2,7) }; }
        private static TextBlock Heading(string text) { return new TextBlock { Text=text, FontWeight=FontWeights.Bold, Foreground=Brushes.SteelBlue, Margin=new Thickness(2,8,0,5) }; }
        private static FrameworkElement Row(string left,string right)
        {
            var grid=new Grid { Margin=new Thickness(3,0,2,4) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(1,GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(110) });
            grid.Children.Add(new TextBlock { Text=left, FontFamily=new FontFamily("Consolas"), FontSize=11, TextTrimming=TextTrimming.CharacterEllipsis, ToolTip=left });
            var value=new TextBlock { Text=right, FontSize=10, Foreground=Brushes.SlateGray, HorizontalAlignment=HorizontalAlignment.Right, TextTrimming=TextTrimming.CharacterEllipsis, ToolTip=right };
            Grid.SetColumn(value,1);grid.Children.Add(value);return grid;
        }
        private void SaveAll()
        {
            try { ServiceStore.Save(services.Where(x=>x.IsLocalDraft || !String.IsNullOrWhiteSpace(x.HarPath) || x.Screenshots.Count>0 || x.HasAnyOutput)); }
            catch(Exception ex) { MessageBox.Show(OwnerWindow,"작업 정보 저장 실패: "+ex.Message,"저장 오류"); }
        }
        private void NewService_Click(object sender,RoutedEventArgs e)
        {
            var dialog=new ServiceDraftEditor(null,availableOrganizations) { Owner=OwnerWindow };
            if(dialog.ShowDialog()!=true)return;
            var duplicate=services.FirstOrDefault(x=>String.Equals(x.Key,dialog.Result.Key,StringComparison.OrdinalIgnoreCase));
            if(duplicate!=null) { MessageBox.Show(OwnerWindow,"이미 등록된 서비스입니다. 해당 서비스를 선택한 뒤 [서비스 수정]을 이용하세요.");return; }
            dialog.Result.IsLocalDraft=true;services.Add(dialog.Result);SaveAll();RefreshServices(dialog.Result.Key);
        }
        private void EditService_Click(object sender,RoutedEventArgs e)
        {
            if(selected==null) { MessageBox.Show(OwnerWindow,"수정할 서비스를 먼저 선택하세요.");return; }
            var dialog=new ServiceDraftEditor(selected,availableOrganizations) { Owner=OwnerWindow };
            if(dialog.ShowDialog()!=true)return;
            SaveAll();RefreshServices(selected.Key);
        }
        private void Build_Click(object sender, RoutedEventArgs e)
        {
            if (selected == null) { MessageBox.Show(OwnerWindow, "서비스를 선택하세요."); return; }
            if (String.IsNullOrWhiteSpace(selected.HarPath) || !File.Exists(selected.HarPath))
            { MessageBox.Show(OwnerWindow, "[서비스 수정]에서 HAR 파일을 등록하세요."); return; }
            try
            {
                var result = HarDraftAnalyzer.Analyze(selected.HarPath);
                selected.Inputs = result.Inputs; selected.Outputs = result.Outputs; selected.Works = result.Works;
                ShowSelected(); RefreshTree();
                draftFiles = DraftGenerator.Generate(selected);
                string markup = DraftGenerator.BuildXaml(selected);
                PreviewHost.Content = LoadReviewedMarkup(markup);
                pendingView = markup;
                PreviewTabs.SelectedIndex = 0;
                PreviewStatus.Text = "HAR 구조 기반 미리보기 · 검토 전";
                BuildHelp.Text = String.Format("Work 후보 {0}개 · 요청 필드 {1}개 · Dataset {2}개", result.Works.Count, result.Inputs.Count, result.Outputs.Count);
            }
            catch (Exception ex) { MessageBox.Show(OwnerWindow, "HAR 분석 실패: " + ex.Message, "분석 오류"); }
        }

        private void DraftApprovalChanged(object sender, RoutedEventArgs e)
        {
            if (SaveDraftButton != null)
                SaveDraftButton.IsEnabled = DraftApprovalCheck.IsChecked == true &&
                    selected != null && draftFiles != null && pendingView != null;
        }

        // View 저장은 명시적인 사용자 검토 동의 후에만 실행합니다.
        private void SaveDraft_Click(object sender, RoutedEventArgs e)
        {
            if (selected == null || draftFiles == null || DraftApprovalCheck.IsChecked != true) return;
            try
            {
                Directory.CreateDirectory(selected.Folder);
                var files = new Dictionary<string,string>(draftFiles);
                if (pendingView != null) files[selected.ViewPath] = pendingView;
                foreach (var pair in files)
                {
                    string temp = pair.Key + "." + Guid.NewGuid().ToString("N") + ".tmp";
                    try {
                        File.WriteAllText(temp, pair.Value, new UTF8Encoding(false));
                        if (File.Exists(pair.Key)) File.Replace(temp, pair.Key, null);
                        else File.Move(temp, pair.Key);
                    } finally { if (File.Exists(temp)) File.Delete(temp); }
                }
                SaveAll();
                pendingView=null;
                ShowSelected(); RefreshTree();
                BuildHelp.Text="검토한 초안 저장 완료 · "+selected.Folder;
                FooterText.Text="저장 완료 · 실행/바인딩 미검증";
            }
            catch(Exception ex) { MessageBox.Show(OwnerWindow,"XAML 저장 실패: "+ex.Message); }
        }

        // 파일의 XAML과 실제 미리보기는 같은 내용을 사용합니다.
        internal static FrameworkElement LoadReviewedView(string path)
        { return LoadReviewedMarkup(File.ReadAllText(path, Encoding.UTF8)); }
        internal static FrameworkElement LoadReviewedMarkup(string markup)
        {
            // 생성기에서 사용한 WPF 요소만 허용. 임의 x:Class, EventSetter 등은 거부합니다.
            var options = new System.Xml.XmlReaderSettings { DtdProcessing = System.Xml.DtdProcessing.Prohibit,
                XmlResolver = null, MaxCharactersInDocument = 4 * 1024 * 1024 };
            XDocument doc;
            using (var input = new StringReader(markup))
            using (var reader = System.Xml.XmlReader.Create(input, options)) doc = XDocument.Load(reader);

            string ns = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
            var allowed = new HashSet<string> { "UserControl", "ScrollViewer", "Border", "StackPanel",
                "TextBlock", "TextBox", "DataGrid", "DataGrid.Columns", "DataGridTextColumn", "GroupBox", "DockPanel" };
            var properties = new HashSet<string> { "MinWidth", "VerticalScrollBarVisibility", "HorizontalScrollBarVisibility", "Background", "Margin", "Text", "FontSize", "FontWeight", "Foreground", "Orientation", "Width", "VerticalAlignment", "Height", "Padding", "Tag", "ToolTip", "AutoGenerateColumns", "IsReadOnly", "CanUserAddRows", "MinHeight", "Header", "DockPanel.Dock" };
            if (doc.Root == null || doc.Root.Name != XName.Get("UserControl", ns) || doc.DocumentType != null)
                throw new FormatException("UserControl 문서만 열 수 있습니다.");
            foreach (var element in doc.Root.DescendantsAndSelf())
            {
                if (element.Nodes().OfType<XText>().Any(t => !String.IsNullOrWhiteSpace(t.Value)))
                    throw new FormatException("텍스트 속성 이외의 화면 값은 지원하지 않습니다.");
                if (element.Name.NamespaceName != ns || !allowed.Contains(element.Name.LocalName))
                    throw new InvalidOperationException("허용되지 않은 XAML 요소: " + element.Name);
                foreach (var attr in element.Attributes())
                {
                    if (attr.IsNamespaceDeclaration) {
                        if (attr.Value != ns && attr.Value != "http://schemas.microsoft.com/winfx/2006/xaml")
                            throw new FormatException("외부 XAML 네임스페이스를 열 수 없습니다.");
                        continue;
                    }
                    if ((attr.Name.LocalName == "Background" || attr.Name.LocalName == "Foreground") &&
                        !System.Text.RegularExpressions.Regex.IsMatch(attr.Value, @"\A#[0-9A-Fa-f]{6}\z"))
                        throw new FormatException("화면 색상 형식 오류");
                    if (!properties.Contains(attr.Name.LocalName) || attr.Name.NamespaceName.Length > 0 || attr.Value.TrimStart().StartsWith("{", StringComparison.Ordinal))
                        throw new InvalidOperationException("허용되지 않은 XAML 속성: " + attr.Name);
                }
            }
            return XamlReader.Parse(doc.Root.ToString()) as FrameworkElement
                ?? throw new FormatException("WPF 화면 컨트롤을 만들지 못했습니다.");
        }

        private void OpenCode_Click(object sender,RoutedEventArgs e)
        {
            if(selected==null)return;
            string tag=(sender as FrameworkElement).Tag as string;
            string path=tag=="Parameter"?selected.ParameterPath:tag=="Work"?selected.WorkPath:tag=="Workflow"?selected.WorkflowPath:tag=="Service"?selected.ServicePath:selected.ViewPath;
            string candidate;
            if (tag=="View" && pendingView!=null) ShowTextFile(path,pendingView);
            else if(draftFiles!=null && draftFiles.TryGetValue(path,out candidate)) ShowTextFile(path,candidate);
            else ShowTextFile(path);
        }
        private void ShowTextFile(string path,string candidate=null)
        {
            if(candidate==null && !File.Exists(path)) { MessageBox.Show(OwnerWindow,"아직 생성되지 않은 파일입니다.\n예정 경로: "+path);return; }
            try
            {
                var window=new Window { Owner=OwnerWindow, Title=Path.GetFileName(path)+" · "+path, Width=1020, Height=720, MinWidth=700, MinHeight=400, WindowStartupLocation=WindowStartupLocation.CenterOwner, Background=Brushes.White };
                var dock=new DockPanel { Margin=new Thickness(12) };
                var label=new TextBox { Text=path, IsReadOnly=true, Margin=new Thickness(0,0,0,10) };
                DockPanel.SetDock(label,Dock.Top);dock.Children.Add(label);
                dock.Children.Add(new TextBox { Text=candidate ?? File.ReadAllText(path), FontFamily=new FontFamily("Consolas"), FontSize=12, IsReadOnly=true, AcceptsReturn=true, AcceptsTab=true, TextWrapping=TextWrapping.NoWrap, VerticalScrollBarVisibility=ScrollBarVisibility.Auto, HorizontalScrollBarVisibility=ScrollBarVisibility.Auto });
                window.Content=dock;window.ShowDialog();
            }
            catch(Exception ex) { MessageBox.Show(OwnerWindow,ex.Message,"파일 열기 실패"); }
        }
        private void FullPreview_Click(object sender,RoutedEventArgs e)
        {
            if(selected==null || (pendingView == null && !File.Exists(selected.ViewPath))) { MessageBox.Show(OwnerWindow,"검토할 WPF View가 없습니다.");return; }
            FrameworkElement content;
            try { content = pendingView != null ? LoadReviewedMarkup(pendingView) : LoadReviewedView(selected.ViewPath); }
            catch(Exception ex) { MessageBox.Show(OwnerWindow, ex.Message, "WPF 미리보기 오류"); return; }
            var window=new Window { Owner=OwnerWindow, Title="WPF View 초안 · "+selected.Key, Width=1100, Height=760, WindowStartupLocation=WindowStartupLocation.CenterOwner, Content=content };
            window.ShowDialog();
        }
        private void Reload_Click(object sender,RoutedEventArgs e) { RefreshServices(selected==null?null:selected.Key); }
        private void Search_TextChanged(object sender,TextChangedEventArgs e) { if (ServiceTree!=null && services.Count>0)RefreshTree(); }
        private void Expand_Click(object sender,RoutedEventArgs e) { foreach(var item in ServiceTree.Items.OfType<TreeViewItem>())item.IsExpanded=true; }
        private void Collapse_Click(object sender,RoutedEventArgs e) { foreach(var item in ServiceTree.Items.OfType<TreeViewItem>())item.IsExpanded=false; }
    }
}
