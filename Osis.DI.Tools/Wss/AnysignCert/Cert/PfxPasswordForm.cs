using System;
using System.Windows.Forms;

namespace Osis.DI.Tools.Wss.AnysignCert.Cert
{
    internal partial class PfxPasswordForm : Form
    {
        //Adapter parentAdapter;
        public PfxPasswordForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(this.textBox1.Text.Trim().Equals(""))
            {
                MessageBox.Show("비밀번호를 입력해주세요.");
                return;
            }
            this.DialogResult = DialogResult.OK;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        public string getPWD()
        {
            return this.textBox1.Text;
        }
    }
}
