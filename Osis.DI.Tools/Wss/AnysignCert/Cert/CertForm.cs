using Osis.DI.Tools.Wss.AnysignCert.Cert.Engine.Interface;
using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Osis.DI.Tools.Wss.AnysignCert.Cert
{
    public partial class CertForm : Form
    {
        public IEngine Engine;
        private DataTable dtHarddiskCerts;
        private DataTable dtMovablediskCerts;
        private DataTable dtPhoneCerts;

        private int veryfyPwFailCount;
        private volatile string resultData;

        public CertForm(IEngine Engine)
        {
            try
            {
                InitializeComponent();
                SetComponents(Engine);
                this.veryfyPwFailCount = 0;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void CertForm_Load(object sender, EventArgs e)
        {
            //  한꺼번에 출력되기 위해서는 Load에 무거운 코드가 없어야 한다.
            this.dgvCertList.ClearSelection();
        }

        private void CertForm_Shown(object sender, EventArgs e)
        {
            //  한꺼번에 출력되기 위해서는 Shown에 무거운 코드가 없어야 한다.
        }

        private void SetComponents(IEngine Engine)
        {
            try
            {
                this.Engine = Engine;
                this.dgvCertList.AutoGenerateColumns = false;
                this.pbLocationType_HardDisk.BackColor = Color.Gainsboro;
                this.pbLocationType_MovableDisk.BackColor = Color.Gainsboro;
                this.pbLocationType_Phone.BackColor = Color.Gainsboro;
                this.btn인증서찾기.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                this.Load += CertForm_Load;
                this.Shown += CertForm_Shown;
                this.dgvCertList.CellFormatting += dgvCertList_CellFormatting;                

                // 비동기로 wss 연결하여 데이터 불러온다.
                System.Threading.Thread basicsettingThread = new System.Threading.Thread(() =>
                {
                    this.Engine.Connect();
                    string certList = this.Engine.GetHarddiskCertList();
                    this.dtHarddiskCerts = extractDatasource(certList);

                    while (!this.IsHandleCreated)
                    {
                        System.Threading.Thread.Sleep(1);
                    }
                    this.Invoke(new Action(() =>
                    {
                        pbLocationType_Click(this.pbLocationType_HardDisk, null);
                        this.btn인증서찾기.Enabled = true;
                    }));
                });
                basicsettingThread.Start();
            }
            catch { throw; }
        }
        
        private void pbLocationType_Click(object sender, EventArgs e)
        {
            PictureBox pictureBox = (PictureBox)sender;  // sender를 PictureBox로 캐스팅
            this.Cursor = Cursors.WaitCursor;

            if (pictureBox != null)  // PictureBox로 캐스팅이 성공했을 경우
            {
                switch (pictureBox.Name)  // Name 속성으로 구분
                {
                    case "pbLocationType_HardDisk":
                        if (this.dtHarddiskCerts == null)
                        {
                            this.dtHarddiskCerts = extractDatasource(this.Engine.GetHarddiskCertList());
                        }
                        this.dgvCertList.DataSource = this.dtHarddiskCerts;

                        this.pbLocationType_HardDisk.BackColor = Color.Gainsboro;
                        this.pbLocationType_MovableDisk.BackColor = Color.White;
                        this.pbLocationType_Phone.BackColor = Color.White;
                        break;
                    case "pbLocationType_MovableDisk":
                        if (this.dtMovablediskCerts == null)
                        {
                            this.dtMovablediskCerts = extractDatasource(this.Engine.GetMovableCertList());
                        }
                        this.dgvCertList.DataSource = this.dtMovablediskCerts;

                        this.pbLocationType_HardDisk.BackColor = Color.White;
                        this.pbLocationType_MovableDisk.BackColor = Color.Gainsboro;
                        this.pbLocationType_Phone.BackColor = Color.White;
                        break;
                    case "pbLocationType_Phone":
                        if (this.dtPhoneCerts == null)
                        {
                            this.dtPhoneCerts = null;
                        }
                        this.dgvCertList.DataSource = this.dtPhoneCerts;

                        this.pbLocationType_HardDisk.BackColor = Color.White;
                        this.pbLocationType_MovableDisk.BackColor = Color.White;
                        this.pbLocationType_Phone.BackColor = Color.Gainsboro;
                        break;
                }
                this.tbxPassword.Clear();
            }
            this.dgvCertList.ClearSelection();
            this.Cursor = Cursors.Default;
        }

        private void btn취소_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btn확인_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            if (this.tbxPassword.Text != null && !this.tbxPassword.Text.Equals(""))
            {
                // 첫 번째 선택된 행을 가져옵니다.
                DataGridViewRow selectedRow = this.dgvCertList.SelectedRows[0];

                // DataRow로부터 값을 추출합니다. DataGridView의 DataSource가 DataTable일 때.
                DataRow row = (selectedRow.DataBoundItem as DataRowView).Row;
                
                // 각 컬럼의 값을 가져옵니다.
                string certinfo = row[1].ToString();
                string certpw = this.tbxPassword.Text.Trim();

                //  유효기간 검증
                int todayDate = int.Parse(DateTime.Now.ToString("yyyyMMdd"));
                
                string availableDate = row[2].ToString();
                DateTime dt = DateTime.Parse(availableDate);
                int availDate = int.Parse(dt.ToString("yyyyMMdd"));

                if(todayDate > availDate)
                {
                    MessageBox.Show($"만료기간이 지난 인증서입니다.\n");
                    this.tbxPassword.Clear();
                    return;
                }

                //  인증서와 비번 검증
                bool verifyresult = this.Engine.VerifyPassword(row, certpw);

                //  각각 다른 인증서 row를 선택하여 pw검증 실패해도 전체적으로 카운트가 들어간다.
                if (!verifyresult)
                {
                    ++this.veryfyPwFailCount;
                    MessageBox.Show($"비밀번호가 옳지 않습니다.\n" +
                        $"암호 3회 오류시 재시도 해주시기 바랍니다.\n" +
                        $"(현재 {this.veryfyPwFailCount}회 오류)");//보통 3회 오류시 종료된다.
                    this.tbxPassword.Clear();
                    if (!this.veryfyPwFailCount.Equals(3))
                    {
                        this.Cursor = Cursors.Default;
                        return;
                    }
                    else
                    {
                        btn취소_Click(null, null);
                        return;
                    }
                }
                else // 비밀번호가 올바른 경우, 즉 0이 반환된 경우
                {
                    setResultData(certinfo, certpw);
                }

                this.DialogResult = DialogResult.OK;
                this.Cursor = Cursors.Default;
                this.Close();
            }
        }

        private void btn인증서찾기_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory = "C:\\";
                openFileDialog.Filter = "인증서/개인키 묶음파일 (*.pfx;*.p12)|*.pfx;*.p12";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string certinfo = openFileDialog.FileName;
                    string certpw = string.Empty;

                    //  허용된 확장자 배열
                    string[] allowedExtensions = { ".pfx", ".p12" };

                    //  파일 확장자 추출
                    string fileExtension = System.IO.Path.GetExtension(certinfo).ToLowerInvariant();

                    //  확장자가 허용된 목록에 포함되지 않은 경우 예외 발생
                    if (Array.IndexOf(allowedExtensions, fileExtension) < 0)
                    {
                        MessageBox.Show("인증서 파일이 아닙니다.");
                        this.Cursor = Cursors.Default;
                        return;
                    }

                    //  비밀번호 입력받는 창
                    PfxPasswordForm passwordForm = new PfxPasswordForm();
                    if (passwordForm.ShowDialog() == DialogResult.OK)
                    {
                        certpw = passwordForm.getPWD();

                        bool verifyresult = false;
                        switch (fileExtension)
                        {
                            case ".pfx":                                
                                verifyresult = this.Engine.VerifyPasswordPfx(certinfo, certpw);
                                break;
                            case ".p12":
                                MessageBox.Show("개발중입니다.");
                                this.Cursor = Cursors.Default;
                                return;
                        }

                        if (!verifyresult)//    비밀번호 실패 카운트는 인증서 찾기에서는 포함되지 않는다.
                        {
                            MessageBox.Show("비밀번호가 옳지 않습니다.");
                            this.Cursor = Cursors.Default;
                            return;
                        }
                        else
                        {
                            //  만료기간 검증
                            int todayDate = int.Parse(DateTime.Now.ToString("yyyyMMdd"));

                            DateTime dt = Osis.DI.Tools.Sign.SignTool.GetPfxNotAfterDate(certinfo, certpw);
                            int availDate = int.Parse(dt.ToString("yyyyMMdd"));

                            if (todayDate > availDate)
                            {
                                MessageBox.Show($"만료기간이 지난 인증서입니다.\n");
                                this.tbxPassword.Clear();
                                return;
                            }

                            //  Pfx 인증서 경로를 반환한다.
                            setResultData(certinfo, certpw);
                        }

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
        }

        private void dgvCertList_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (this.dgvCertList.Rows[e.RowIndex].DataBoundItem is DataRowView rowView)
            {
                DateTime today = DateTime.Today;
                if (rowView.DataView.Table.Columns.Contains("만료일"))
                {
                    var expireObj = rowView["만료일"];
                    if (expireObj != DBNull.Value && DateTime.TryParse(expireObj.ToString(), out DateTime expireDate))
                    {
                        if (expireDate < today)
                        {
                            // 만료된 인증서 - 회색 글씨 + 취소선 적용
                            e.CellStyle.ForeColor = Color.Gray;
                            e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Strikeout);
                        }
                    }
                }
            }
        }

        private DataTable extractDatasource(string strLocationCerts)
        {
            DataTable resultTable = createDatatable();
            string returnvalue = string.Empty;

            //  Wss 전용
            if (strLocationCerts.Contains("ReturnValue"))
            {
                // ReturnValue 내의 공인인증서 정보 추출
                // Regex 패턴을 사용하여 ReturnValue 추출
                string pattern = "\"ReturnValue\":\"(.*?)\"";  // "ReturnValue" 값 추출
                Match match = Regex.Match(strLocationCerts, pattern);


                if (match.Success)
                {
                    // 추출된 값에서 공백 문자 제거
                    returnvalue = match.Groups[1].Value.Trim();
                }
                // 정규식으로 Split
                returnvalue = returnvalue.Replace(@"\t\n", "\t\n");
            }
            else
            {
                returnvalue = strLocationCerts;
            }

            string[] certlist = returnvalue.Split(new[] { '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            System.Threading.Thread rowThread = new System.Threading.Thread(() => {
                foreach (string cert in certlist)
                {
                    string[] certvalues = cert.Split('$');
                    string certPath = string.Empty;
                    
                    //  WSS가 아닌 내 로직에서는 맨 마지막 칼럼에 정확한 인증서 위치를 추가한다.
                    string[] certvaluesofvalues = certvalues[5].Split(',');
                    resultTable.Rows.Add(
                                   certvalues[1],  // 인증서 유형 (확장자)
                                   certvalues[2].Split(',')[0].Split('=')[1],//certvalues[2],  // 인증서명 (파일명 기준)
                                   certvalues[4],  // 만료일
                                   certvalues[5].Split(',')[0].Split('=')[1],//certvalues[5],  // 발급자
                                   certvaluesofvalues[0].Split('=')[1],   //cn
                                   certvaluesofvalues[1].Split('=')[1],   //ou
                                   certvaluesofvalues[2].Split('=')[1],   //o
                                   certvaluesofvalues[3].Split('=')[1],   //c
                                   certvalues[6],   //serialnumber
                                   certPath
                               );
                }
            });
            rowThread.Start();
            rowThread.Join();
            return resultTable;
        }

        private DataTable createDatatable()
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

        public string getResultData()
        {
            return this.resultData;
        }

        private void setResultData(string certInfo, string certPw)
        {
            this.resultData = $@"<root><certInfo>{certInfo}</certInfo><certPw>{certPw}</certPw></root>";
        }
    }
}
