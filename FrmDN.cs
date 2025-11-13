using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FrmDN : Form
    {
        public FrmDN()
        {
            InitializeComponent();
        }

        private void lblMk_Click(object sender, EventArgs e)
        {
            
        }

        private void FrmDN_Load(object sender, EventArgs e)
        {

        }

        private void btDn_Click(object sender, EventArgs e)
        {
            string user = txtTk.Text;
            string pass = txtMk.Text;

            // Ví dụ kiểm tra đơn giản
            if (user == "admin" && pass == "123")
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
