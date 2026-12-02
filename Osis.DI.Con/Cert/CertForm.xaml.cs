using System;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using Osis.DI.Con.Cert.Engine.Interface;

namespace Osis.DI.Con.Cert
{
    /// <summary>STA UI 스레드에서 ShowDialog로 여는 WPF 인증서 선택 창.</summary>
    public partial class CertForm : Window
    {
        public IEngine Engine { get; private set; }
        private bool connected;
        private bool busy;
        private bool closed;
        private int passwordFailures;
        private CertResult resultData;

        public CertForm() : this(new Osis.DI.Con.Cert.Engine.WithoutWss.Engine()) { }
        public CertForm(IEngine engine)
        {
            if (engine == null) throw new ArgumentNullException("engine");
            InitializeComponent();
            Engine = engine;
        }
        private void Window_Loaded(object sender, RoutedEventArgs e) { LoadCertificates(false); }
        private void Window_Closed(object sender, EventArgs e)
        {
            closed = true;
            if (DialogResult != true) resultData = null;
            PasswordInput.Clear();
        }
        private void Harddisk_Click(object sender, RoutedEventArgs e) { LoadCertificates(false); }
        private void Movable_Click(object sender, RoutedEventArgs e) { LoadCertificates(true); }
        private void CertGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) { PasswordInput.Clear(); }
        private void SetBusy(bool value)
        {
            busy = value;
            LocationPanel.IsEnabled = !value;
            BrowseButton.IsEnabled = !value;
            ConfirmButton.IsEnabled = !value;
            CertGrid.IsEnabled = !value;
            PasswordInput.IsEnabled = !value;
            Cursor = value ? Cursors.Wait : null;
        }
        // .NET Framework 4.0: async/await 대신 BackgroundWorker 사용.
        private void LoadCertificates(bool removable)
        {
            if (busy) return;
            PasswordInput.Clear();
            CertGrid.ItemsSource = null;
            SetBusy(true);
            StatusText.Text = "인증서를 검색하고 있습니다.";
            BackgroundWorker worker = new BackgroundWorker();
            worker.DoWork += delegate(object sender, DoWorkEventArgs e)
            {
                if (!connected) { Engine.Connect(); connected = true; }
                string data = removable ? Engine.GetMovableCertList() : Engine.GetHarddiskCertList();
                e.Result = ExtractDataSource(data);
            };
            worker.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs e)
            {
                worker.Dispose();
                if (closed) return;
                SetBusy(false);
                if (e.Error != null) { StatusText.Text = "인증서 검색 실패: " + e.Error.Message; return; }
                DataTable table = (DataTable)e.Result;
                CertGrid.ItemsSource = table.DefaultView;
                StatusText.Text = table.Rows.Count == 0 ? "검색된 인증서가 없습니다." : "인증서 선택 후 암호를 입력해주세요.";
            };
            worker.RunWorkerAsync();
        }
        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (busy) return;
            DataRowView selected = CertGrid.SelectedItem as DataRowView;
            if (selected == null) { StatusText.Text = "인증서를 선택해주세요."; return; }
            string password = PasswordInput.Password;
            if (password.Length == 0) { StatusText.Text = "비밀번호를 입력해주세요."; return; }
            if (((DateTime)selected.Row["만료일"]).Date < DateTime.Today)
            { StatusText.Text = "만료된 인증서입니다."; PasswordInput.Clear(); return; }
            SetBusy(true);
            try
            {
                if (!Engine.VerifyPassword(selected.Row, password))
                {
                    HandlePasswordFailure();
                    return;
                }
                string info = Engine is Osis.DI.Con.Cert.Engine.WithoutWss.Engine
                    ? selected.Row["위치"].ToString() : selected.Row["사용자"].ToString();
                SetResult(info, password);
                DialogResult = true;
            }
            catch (Exception error)
            {
                PasswordInput.Clear();
                StatusText.Text = "인증서를 확인하지 못했습니다. 오류 안내를 확인해주세요.";
                MessageBox.Show(this, "인증서 처리 중 오류가 발생했습니다.\n" + error.Message,
                    "인증서 오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally { if (!closed) SetBusy(false); }
        }
        // 인증서/저장매체를 바꿔도 창을 닫기 전까지 누적한다.
        private void HandlePasswordFailure()
        {
            passwordFailures++;
            PasswordInput.Clear();
            StatusText.Text = "비밀번호 검증 실패 (" + passwordFailures + "/3)";
            string message = "비밀번호가 옳지 않습니다.\n"
                + "암호 3회 오류 시 다시 시도해주시기 바랍니다.\n"
                + "(현재 " + passwordFailures + "회 오류)";
            if (passwordFailures >= 3)
                message += "\n인증서 창을 종료합니다.";
            MessageBox.Show(this, message, "비밀번호 확인",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            if (passwordFailures >= 3)
            {
                resultData = null;
                DialogResult = false;
            }
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            if (busy) return;
            OpenFileDialog dialog = new OpenFileDialog
            { Filter = "PFX 인증서 (*.pfx)|*.pfx", CheckFileExists = true, Multiselect = false };
            if (dialog.ShowDialog(this) != true) return;
            if (!string.Equals(Path.GetExtension(dialog.FileName), ".pfx", StringComparison.OrdinalIgnoreCase))
            { StatusText.Text = "PFX 인증서 파일을 선택해주세요."; return; }
            PfxPasswordForm passwordDialog = new PfxPasswordForm(dialog.FileName) { Owner = this };
            if (passwordDialog.ShowDialog() != true) return;
            CertResult pfxResult = passwordDialog.getResultData();
            string password = pfxResult.certPw;
            passwordDialog.ClearPassword();
            SetBusy(true);
            try
            {
                if (!Engine.VerifyPasswordPfx(pfxResult.certInfo, password))
                {
                    // 원본 정책: 인증서 찾기(PFX)는 3회 누적에 포함하지 않는다.
                    StatusText.Text = "PFX 비밀번호가 올바르지 않습니다.";
                    MessageBox.Show(this, "비밀번호가 옳지 않습니다.", "비밀번호 확인",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (Osis.DI.Tools.Sign.SignTool.GetPfxNotAfterDate(pfxResult.certInfo, password).Date < DateTime.Today)
                { StatusText.Text = "만료된 인증서입니다."; return; }
                SetResult(pfxResult.certInfo, password);
                DialogResult = true;
            }
            catch (Exception error) { StatusText.Text = "PFX 검증 실패: " + error.Message; }
            finally { if (!closed) SetBusy(false); }
        }
        /// <summary>검증 성공 결과. 확인 전 또는 취소 시 null을 반환한다.</summary>
        public CertResult getResultData() { return resultData; }
        private void SetResult(string info, string password)
        {
            resultData = new CertResult { certInfo = info, certPw = password };
        }
        private DataTable ExtractDataSource(string strLocationCerts)
        {
            DataTable resultTable = CreateDataTable();
            string returnvalue = string.Empty;

            //  Wss 전용
            if ((strLocationCerts ?? string.Empty).Contains("ReturnValue"))
            {
                string pattern = "\"ReturnValue\":\"(.*?)\"";  // "ReturnValue" 값 추출
                Match match = Regex.Match(strLocationCerts, pattern);
                if (match.Success)
                {
                    returnvalue = match.Groups[1].Value.Trim();
                }
                // 정규식으로 Split
                returnvalue = returnvalue.Replace(@"\t\n", "\t\n");
            }
            else
            {
                returnvalue = strLocationCerts ?? string.Empty;
            }

            string[] certlist = returnvalue.Split(new[] { '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);


                foreach (string cert in certlist)
                {
                    if (string.IsNullOrEmpty(cert)) continue;

                    string[] certvalues = cert.Split('$');
                    if (certvalues.Length < 7) continue; // 방어코드

                    string certPath = string.Empty;

                    //  WSS가 아닌 내 로직에서는 맨 마지막 칼럼에 정확한 인증서 위치를 추가한다.
                    if (this.Engine is Osis.DI.Con.Cert.Engine.WithoutWss.Engine && certvalues.Length > 7)
                    {
                        certPath = certvalues[7];
                    }

                    // 발급자/주체 파싱 (예: "CN=...,OU=...,O=...,C=...")
                    string[] certvaluesofvalues = certvalues[5].Split(',');
                    if (certvaluesofvalues.Length < 4) continue; // 방어코드

                    // 각 항목에서 '=' 뒤의 값만 안전하게 추출
                    string cn = SplitAfterEqual(certvaluesofvalues[0]); // CN
                    string ou = SplitAfterEqual(certvaluesofvalues[1]); // OU
                    string o = SplitAfterEqual(certvaluesofvalues[2]); // O
                    string c = SplitAfterEqual(certvaluesofvalues[3]); // C
                    string serial = certvalues[6];

                    // ✅ DataTable에서 중복 검사 (CN + SERIALNUMBER)
                    bool duplicated = false;
                    foreach (DataRow row in resultTable.Rows)
                    {
                        string rowCn = row["CN"] != null ? row["CN"].ToString() : "";
                        string rowSerial = row["SERIALNUMBER"] != null ? row["SERIALNUMBER"].ToString() : "";

                        if (string.Equals(rowCn, cn, StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(rowSerial, serial, StringComparison.OrdinalIgnoreCase))
                        {
                            duplicated = true;
                            break;
                        }
                    }
                    if (duplicated) continue;

                    // 인증서명(파일명 기준)과 발급자(대표값) 추출
                    string certName = ExtractFirstValueAfterEqual(certvalues[2]); // 예: "CN=파일명,..." 형태일 때 앞의 값
                    string issuer = ExtractFirstValueAfterEqual(certvalues[5]); // 예: "CN=...,OU=...,O=..."에서 첫 항목 값

                    // 만료일
                    DateTime expire;
                    if (!DateTime.TryParse(certvalues[4], out expire)) continue;

                    // 유형(확장자)
                    string type = certvalues[1];

                    // 행 추가
                    resultTable.Rows.Add(
                        type,           // 인증서 유형 (확장자)
                        certName,       // 인증서명 (파일명 기준)
                        expire,         // 만료일
                        issuer,         // 발급자 (대표값)
                        cn,             // CN
                        ou,             // OU
                        o,              // O
                        c,              // C
                        serial,         // SERIALNUMBER
                        certPath        // 인증서 실제 경로(비-WSS일 때)
                    );
                }

            return resultTable;
        }

        /// <summary>
        /// "KEY=VALUE" 또는 "KEY=VALUE,..." 형태 문자열에서 VALUE만 안전하게 추출
        /// 잘못된 형식이면 원문을 그대로 반환
        /// </summary>
        private static string SplitAfterEqual(string kv)
        {
            if (string.IsNullOrEmpty(kv)) return string.Empty;
            int idx = kv.IndexOf('=');
            if (idx < 0 || idx + 1 >= kv.Length) return kv.Trim();
            return kv.Substring(idx + 1).Trim();
        }

        /// <summary>
        /// "CN=aaa,OU=bbb,..." 같은 콤마 구분 문자열에서
        /// 첫 항목("CN=aaa")의 VALUE("aaa")만 추출
        /// </summary>
        private static string ExtractFirstValueAfterEqual(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            int comma = s.IndexOf(',');
            string first = (comma >= 0) ? s.Substring(0, comma) : s;
            return SplitAfterEqual(first);
        }


        private DataTable CreateDataTable()
        {
            // 데이터 테이블 생성
            DataTable dataTable = new DataTable();

            // 열 추가
            dataTable.Columns.Add("구분", typeof(string));
            dataTable.Columns.Add("사용자", typeof(string));
            dataTable.Columns.Add("만료일", typeof(DateTime));
            dataTable.Columns.Add("발급자", typeof(string));
            dataTable.Columns.Add("cn", typeof(string));
            dataTable.Columns.Add("ou", typeof(string));
            dataTable.Columns.Add("o", typeof(string));
            dataTable.Columns.Add("c", typeof(string));
            dataTable.Columns.Add("serialnumber", typeof(string));
            dataTable.Columns.Add("위치", typeof(string));

            return dataTable;
        }

    }
}
