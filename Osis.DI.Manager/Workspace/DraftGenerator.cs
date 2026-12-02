using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Osis.DI.Manager.Workspace
{
    /// <summary>외부 네트워크 호출 없이 증거에서 확인된 이름만 이용해 검토용 산출물을 생성합니다.</summary>
    public static class DraftGenerator
    {
        private static string EscXml(string s) { return SecurityElement.Escape(s ?? "") ?? ""; }
        private static string EscCs(string s) { return (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " "); }
        private static string Identifier(string source)
        {
            string r = new String((source ?? "").Select(c => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_' ? c : '_').ToArray());
            return String.IsNullOrEmpty(r) || Char.IsDigit(r[0]) ? "Service_" + r : r;
        }
        public static Dictionary<string,string> Generate(ServiceRecord r)
        {
            if (r == null || !ServiceStore.SafeCode(r.Org) || !ServiceStore.SafeCode(r.Code)) throw new InvalidOperationException("기관/서비스 코드 형식이 유효하지 않습니다.");

            string identifier = Identifier(r.Code);
            var works = r.Works ?? new List<WorkInfo>();
            var output = r.Outputs ?? new List<DatasetInfo>();
            var input = r.Inputs ?? new List<ParameterInfo>();
            var workCode = new StringBuilder();
            workCode.AppendLine("// OSIS.DI.Manager 생성 초안 · 실행 코드 아님");
            workCode.AppendLine("// HAR에서 관찰한 요청 순서만 반영하였습니다. 인증, 요청 본문, 응답 파싱은 검증 후 개발이 필요합니다.");
            workCode.AppendLine("using System;");
            workCode.AppendLine("namespace Osis.DI.Con." + r.Org + " { internal static class " + identifier + "Work {");
            for (int i = 0; i < works.Count; i++)
            {
                var w = works[i];
                workCode.AppendLine("    // HAR 후보 #" + (i+1) + ": " + EscCs(w.Method) + " " + EscCs(w.UrlPath));
                workCode.AppendLine("    public static void Step" + (i+1) + "() { throw new NotSupportedException(\"요청·인증 로직 미구현: 검토 필요\"); }");
            }
            if (works.Count == 0) workCode.AppendLine("    // HAR에서 Work 후보를 식별하지 못했습니다.");
            workCode.AppendLine("} }");
            var flow = new StringBuilder();
            flow.AppendLine("// OSIS.DI.Manager WorkFlow 순서 초안 · 실제 호출/로그인 로직 없음");
            flow.AppendLine("using System;");
            flow.AppendLine("namespace Osis.DI.Con." + r.Org + " { internal static class " + identifier + "WorkFlow {");
            flow.AppendLine("    public static void Execute() {");
            foreach (var w in works.Select((value, index) => new { value, index }))
            {
                flow.AppendLine("        // " + (w.index+1) + ". " + EscCs(w.value.Method) + " " + EscCs(w.value.UrlPath));

            }
            flow.AppendLine("        throw new NotSupportedException(\"의존 관계 미확인 · 실행 전 개발자 검토 필요\");");
            flow.AppendLine("    }");flow.AppendLine("} }");
            var service = new StringBuilder();
            service.AppendLine("// OSIS.DI.Manager 메타데이터 초안 · Con 서비스 자동 등록 불가 / 실행 불가");
            service.AppendLine("namespace Osis.DI.Con." + r.Org + " { public static class " + identifier + "Draft {");
            service.AppendLine("    public const string OrgCode = \"" + EscCs(r.Org) + "\";");
            service.AppendLine("    public const string ServiceCode = \"" + EscCs(r.Code) + "\";");
            service.AppendLine("    public static readonly string[] InputParameters = new string[] { " + String.Join(", ", input.Select(x => "\"" + EscCs(x.Name) + "\"")) + " };");
            service.AppendLine("    public static readonly string[] OutputDatasets = new string[] { " + String.Join(", ", output.Select(x => "\"" + EscCs(x.Name) + "\"")) + " };");
            service.AppendLine("} }");
            string parameters = "namespace Osis.DI.Con." + r.Org + " { internal static class " + identifier +
                "Parameters { public static readonly string[] Candidates = new string[] { " +
                String.Join(", ", input.Select(x => "\"" + EscCs(x.Name) + "\"")) + " }; } }";
            return new Dictionary<string,string> { {r.WorkPath, workCode.ToString()}, {r.WorkflowPath, flow.ToString()},
                {r.ServicePath, service.ToString()}, {r.ParameterPath, parameters} };
        }
        public static string BuildXaml(ServiceRecord r)
        {
            var b = new StringBuilder();
            b.AppendLine("<!-- OSIS.DI.Manager에서 생성한 데이터 구조 기반 WPF View 초안입니다. 스크린샷의 시각적 재현이 아닙니다. -->");
            b.AppendLine("<UserControl xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">");
            b.AppendLine("  <ScrollViewer VerticalScrollBarVisibility=\"Auto\"><StackPanel Margin=\"18\">");
            b.AppendLine("    <TextBlock FontSize=\"20\" FontWeight=\"Bold\" Text=\"" + EscXml(r.Org + " / " + r.Code) + "\" Margin=\"0,0,0,12\" />");
            b.AppendLine("    <TextBlock Text=\"구조 기반 화면 초안 · 서비스 요청 미연결\" Foreground=\"#718096\" Margin=\"0,0,0,15\" />");
            b.AppendLine("    <GroupBox Header=\"입력 Parameter\" Padding=\"12\" Margin=\"0,0,0,14\"><StackPanel>");
            foreach (var p in (r.Inputs ?? new List<ParameterInfo>()).Take(80))
            {
                b.AppendLine("      <DockPanel Margin=\"0,0,0,7\"><TextBlock DockPanel.Dock=\"Left\" Width=\"180\" VerticalAlignment=\"Center\" Text=\"" + EscXml(p.Name) + "\"/><TextBox IsReadOnly=\"True\" Text=\"\" ToolTip=\"초안 미연결\" /></DockPanel>");
            }
            b.AppendLine("    </StackPanel></GroupBox>");
            foreach(var d in (r.Outputs ?? new List<DatasetInfo>()).Take(40))
            {
                b.AppendLine("    <GroupBox Header=\"" + EscXml(d.Name) + "\" Padding=\"8\" Margin=\"0,0,0,12\"><StackPanel>");
                b.AppendLine("      <TextBlock Text=\"데이터 연결 전 · 컬럼 구조만 확인\" Foreground=\"#718096\" Margin=\"0,0,0,6\"/>");
                b.AppendLine("      <DataGrid AutoGenerateColumns=\"False\" IsReadOnly=\"True\" Height=\"84\">");
                b.AppendLine("        <DataGrid.Columns>");
                foreach (var field in d.Fields.Take(30)) b.AppendLine("          <DataGridTextColumn Header=\"" + EscXml(field) + "\" Width=\"SizeToHeader\" />");
                b.AppendLine("        </DataGrid.Columns></DataGrid></StackPanel></GroupBox>");
            }
            b.AppendLine("  </StackPanel></ScrollViewer>");
            b.AppendLine("</UserControl>");
            return b.ToString();
        }
        public static FrameworkElement BuildPreview(ServiceRecord r)
        {
            var view = new StackPanel { Margin = new Thickness(20) };
            view.Children.Add(new TextBlock { Text = r.Org + " / " + r.Code, FontSize = 20, FontWeight=FontWeights.Bold, Foreground=Brushes.DarkSlateGray, Margin=new Thickness(0,0,0,9) });
            view.Children.Add(new TextBlock { Text = "구조 기반 WPF 초안 · 스크린샷 자동 재현 아님 · 실제 조회 비활성", Foreground = Brushes.SlateGray, Margin=new Thickness(0,0,0,17) });
            var box = new StackPanel { Margin=new Thickness(10) };
            foreach(var p in (r.Inputs ?? new List<ParameterInfo>()).Take(60))
            {
                var line = new DockPanel { Margin=new Thickness(0,0,0,8) };
                var lbl = new TextBlock { Text=p.Name, Width=190, VerticalAlignment=VerticalAlignment.Center, ToolTip=p.Group + " / " + p.Evidence };
                DockPanel.SetDock(lbl,Dock.Left); line.Children.Add(lbl);
                line.Children.Add(new TextBox { IsReadOnly=true, MinWidth=160, ToolTip="입력 컨트롤 초안 · 실제 서비스 연결되지 않음" });
                box.Children.Add(line);
            }
            view.Children.Add(new GroupBox { Header="입력 Parameter", Content=box, Margin=new Thickness(0,0,0,16) });
            foreach(var ds in (r.Outputs ?? new List<DatasetInfo>()).Take(40))
            {
                var dg=new DataGrid { Height=95, IsReadOnly=true, AutoGenerateColumns=false };
                foreach(var f in ds.Fields.Take(30)) dg.Columns.Add(new DataGridTextColumn { Header=f, Width=DataGridLength.SizeToHeader });
                view.Children.Add(new GroupBox { Header=ds.Name + " · 결과 미조회", Content=dg, Padding=new Thickness(6), Margin=new Thickness(0,0,0,12) });
            }
            if ((r.Outputs ?? new List<DatasetInfo>()).Count == 0)
                view.Children.Add(new TextBlock { Text="HAR에서 Dataset 구조를 확인하지 못했습니다.", Foreground=Brushes.SlateGray });
            return new ScrollViewer { Content=view, HorizontalScrollBarVisibility=ScrollBarVisibility.Auto, VerticalScrollBarVisibility=ScrollBarVisibility.Auto };
        }
    }
}
