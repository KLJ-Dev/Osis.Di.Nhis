using System;
using System.Windows;

namespace Osis.DI.Con.Cert
{
    internal partial class PfxPasswordForm : Window
    {
        private readonly string certInfo;
        private CertResult resultData;

        public PfxPasswordForm(string certInfo)
        {
            if (string.IsNullOrWhiteSpace(certInfo))
                throw new ArgumentException("PFX 인증서 경로가 필요합니다.", "certInfo");
            this.certInfo = certInfo;
            InitializeComponent();
            Loaded += delegate { PasswordInput.Focus(); };
            Closed += delegate
            {
                PasswordInput.Clear();
                if (DialogResult != true) resultData = null;
            };
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (PasswordInput.Password.Length == 0)
            { MessageBox.Show(this, "비밀번호를 입력해주세요."); return; }
            resultData = new CertResult
            {
                certInfo = certInfo,
                certPw = PasswordInput.Password
            };
            DialogResult = true;
        }

        /// <summary>입력 결과이며 아직 검증 전이다. 검증은 CertForm이 수행한다.</summary>
        public CertResult getResultData() { return resultData; }

        // 호출자가 결과를 받은 후 창 내부의 결과 참조를 해제한다.
        public void ClearPassword()
        {
            PasswordInput.Clear();
            resultData = null;
        }
    }
}
