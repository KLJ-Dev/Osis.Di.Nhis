using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Osis.DI.Manager.Workspace
{
    /// <summary>HAR·참고 스크린샷의 경로만 등록. 원문 쿠키나 인증정보는 저장하지 않는다.</summary>
    public sealed class ServiceDraftEditor : Window
    {
        private TextBox orgBox, codeBox, harBox;
        private ListBox images;
        private List<string> screenshots = new List<string>();
        public ServiceRecord Result { get; private set; }
        public ServiceDraftEditor(ServiceRecord initial, IEnumerable<string> organizations)
        {
            Title = initial == null ? "서비스 만들기 · HAR 자료 등록" : "서비스 수정 · HAR 자료 변경";
            Width=610; Height=540; MinWidth=510; MinHeight=460;
            WindowStartupLocation=WindowStartupLocation.CenterOwner;
            Background=System.Windows.Media.Brushes.White; FontFamily=new System.Windows.Media.FontFamily("Malgun Gothic"); FontSize=12;
            var root = new DockPanel { Margin=new Thickness(18) };
            var save = new Button { Content="저장", Width=95, Padding=new Thickness(10,7,10,7), Margin=new Thickness(7,0,0,0), IsDefault=true };
            var cancel = new Button { Content="취소", Width=95, Padding=new Thickness(10,7,10,7), IsCancel=true };
            var bottom=new StackPanel { Orientation=Orientation.Horizontal, HorizontalAlignment=HorizontalAlignment.Right, Margin=new Thickness(0,18,0,0) };
            bottom.Children.Add(cancel); bottom.Children.Add(save); DockPanel.SetDock(bottom,Dock.Bottom); root.Children.Add(bottom);
            var content=new StackPanel();
            content.Children.Add(new TextBlock { Text="기관 코드", FontWeight=FontWeights.Bold, Margin=new Thickness(0,0,0,4) });
            orgBox = new TextBox { Text = initial != null ? initial.Org : (organizations.FirstOrDefault() ?? "COMWEL"), Height=29, Padding=new Thickness(5) };
            content.Children.Add(orgBox);
            content.Children.Add(new TextBlock { Text="서비스 코드", FontWeight=FontWeights.Bold, Margin=new Thickness(0,12,0,4) });
            codeBox=new TextBox { Text=initial == null ? "" : initial.Code, Height=29, Padding=new Thickness(5) };
            if(initial != null) { orgBox.IsReadOnly=true; codeBox.IsReadOnly=true; }
            content.Children.Add(codeBox);
            content.Children.Add(new TextBlock { Text = "기능 URL (선택 · 쿼리 및 업무 식별값 제외)" });
            var feature = new TextBox { Text = initial == null ? "" : initial.FeatureUrl };
            content.Children.Add(feature);
            content.Children.Add(new TextBlock { Text="HAR 파일", FontWeight=FontWeights.Bold, Margin=new Thickness(0,12,0,4) });
            var harLine=new DockPanel();
            var openHar=new Button { Content="찾아보기", Width=86, Padding=new Thickness(8,5,8,5) };
            DockPanel.SetDock(openHar,Dock.Right); harLine.Children.Add(openHar);
            harBox=new TextBox { Text=initial == null ? "" : (initial.HarPath ?? ""), Height=29, Padding=new Thickness(5) };
            harLine.Children.Add(harBox); content.Children.Add(harLine);
            openHar.Click += (s,e) => { var d=new OpenFileDialog { Filter="HAR 파일 (*.har;*.json)|*.har;*.json|모든 파일 (*.*)|*.*" }; if(d.ShowDialog(this)==true) harBox.Text=d.FileName; };
            content.Children.Add(new TextBlock { Text="참고 스크린샷 (여러 장 가능)", FontWeight=FontWeights.Bold, Margin=new Thickness(0,12,0,4) });
            if (initial != null && initial.Screenshots != null) screenshots.AddRange(initial.Screenshots);
            images=new ListBox { Height=135, ItemsSource=screenshots.ToArray() }; content.Children.Add(images);
            var imageBtns=new StackPanel { Orientation=Orientation.Horizontal, Margin=new Thickness(0,7,0,0) };
            var add = new Button { Content="+ 이미지 추가", Padding=new Thickness(8,5,8,5) };
            var remove = new Button { Content="선택 삭제", Margin=new Thickness(8,0,0,0), Padding=new Thickness(8,5,8,5) };
            imageBtns.Children.Add(add);imageBtns.Children.Add(remove);content.Children.Add(imageBtns);
            foreach (int delta in new[] { -1, 1 })
            {
                int direction = delta;
                var move = new Button { Content = direction < 0 ? "위로" : "아래로", Margin = new Thickness(6,0,0,0) };
                imageBtns.Children.Add(move);
                move.Click += (o,e) => {
                    int index = images.SelectedIndex, next = index + direction;
                    if (index < 0 || next < 0 || next >= screenshots.Count) return;
                    string path = screenshots[index];
                    screenshots.RemoveAt(index); screenshots.Insert(next, path);
                    images.ItemsSource = screenshots.ToArray(); images.SelectedIndex = next;
                };
            }
            add.Click += (s,e)=> { var d=new OpenFileDialog { Multiselect=true, Filter="이미지 (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp" }; if(d.ShowDialog(this)!=true)return; foreach(var p in d.FileNames) if(!screenshots.Contains(p) && screenshots.Count<30) screenshots.Add(p); images.ItemsSource=screenshots.ToArray(); };
            remove.Click+=(s,e)=> { var p=images.SelectedItem as string; if(p==null)return; screenshots.Remove(p);images.ItemsSource=screenshots.ToArray(); };
            content.Children.Add(new TextBlock { Text="개인정보·쿠키·인증 토큰이 포함된 HAR은 공유하지 마세요. 현재 단계에서는 HAR 내용이 자동으로 기관 서버에 전송되지 않습니다.", TextWrapping=TextWrapping.Wrap, Foreground=System.Windows.Media.Brushes.SlateGray, Margin=new Thickness(0,12,0,0) });
            root.Children.Add(new ScrollViewer { Content=content, VerticalScrollBarVisibility=ScrollBarVisibility.Auto });
            Content=root;
            save.Click+=(s,e)=> {
                string org=(orgBox.Text??"").Trim().ToUpperInvariant(), code=(codeBox.Text??"").Trim().ToUpperInvariant();
                if(!ServiceStore.SafeCode(org) || !ServiceStore.SafeCode(code)) { MessageBox.Show(this,"기관/서비스 코드는 영문자·숫자·밑줄만 사용해야 합니다. 첫 글자는 문자 또는 밑줄입니다.");return; }
                if (!String.IsNullOrWhiteSpace(harBox.Text) && !File.Exists(harBox.Text)) { MessageBox.Show(this,"HAR 파일 경로를 확인하세요.");return; }
                if (screenshots.Any(p=>!File.Exists(p))) { MessageBox.Show(this,"등록된 스크린샷 중 찾을 수 없는 파일이 있습니다.");return; }
                string url = feature.Text.Trim();
                Uri uri;
                if (url.Length > 0 && (!Uri.TryCreate(url, UriKind.Absolute, out uri) ||
                    (uri.Scheme != "https" && uri.Scheme != "http") || uri.UserInfo.Length > 0 || uri.Query.Length > 0 || uri.Fragment.Length > 0))
                { MessageBox.Show(this,"계정, 쿼리, fragment 없는 HTTP(S) 주소를 입력하세요."); return; }
                Result = initial ?? new ServiceRecord();
                Result.FeatureUrl=url;Result.Org=org;Result.Code=code;Result.HarPath=(harBox.Text??"").Trim();Result.Screenshots=screenshots.ToList();
                Result.GeneratedDirectory=ServiceStore.ServiceFolder(org,code);
                DialogResult=true;
            };
        }
    }
}
