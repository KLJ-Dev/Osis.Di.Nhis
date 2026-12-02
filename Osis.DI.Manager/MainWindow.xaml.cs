using System;
using System.Windows;
using Osis.DI.Manager.Workspace;

namespace Osis.DI.Manager
{
    public partial class MainWindow : Window
    {
        private Window builder;
        private Window caller;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenFeature_Click(object sender, RoutedEventArgs e)
        {
            if (builder == null)
            {
                builder = new Window {
                    Owner = this, Title = "OSIS.DI.Manager · HAR 서비스 제작",
                    Width = 1440, Height = 880, MinWidth = 980, MinHeight = 600,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Content = new ServiceWorkspaceControl()
                };
                builder.Closed += (s, args) => builder = null;
                builder.Show();
                return;
            }
            // 이미 열어 둔 작업창을 활성화해 입력 중인 내용을 유지합니다.
            if (builder.WindowState == WindowState.Minimized) builder.WindowState = WindowState.Normal;
            builder.Activate();
        }

        private void OpenCall_Click(object sender, RoutedEventArgs e)
        {
            if (caller == null)
            {
                caller = new Window { Owner = this, Title = "OSIS.DI.Manager · 기관별 서비스 호출",
                    Width = 1500, Height = 880, MinWidth = 1000, MinHeight = 600,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Content = new ServiceCallControl() };
                caller.Closed += (s, args) => caller = null;
                caller.Show();
                return;
            }
            if (caller.WindowState == WindowState.Minimized) caller.WindowState = WindowState.Normal;
            caller.Activate();
        }

        private void Exit_Click(object sender, RoutedEventArgs e) { Close(); }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(this, "서비스 제작 열에서 [HAR 기반 서비스 제작]을 선택하세요.", "사용 안내");
        }
    }
}
