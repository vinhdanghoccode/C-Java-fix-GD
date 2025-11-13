using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace WindowsFormsApp1
{
    public partial class FrmKTLTGD : Form
    {
        public FrmKTLTGD()
        {
            InitializeComponent();

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Khóa SplitContainer (nếu cần)
            splitContainer1.IsSplitterFixed = true;
        }
        private void AddPlaceholder(System.Windows.Forms.TextBox txt, string placeholder)
        {
            // Đặt text và màu ban đầu
            txt.Text = placeholder;
            txt.ForeColor = Color.Gray;

            // Khi focus (người dùng click vào)
            txt.GotFocus += (s, e) =>
            {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;
                }
            };

            // Khi mất focus (người dùng rời khỏi)
            txt.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = placeholder;
                    txt.ForeColor = Color.Gray;
                }
            };
        }
        private FrmPhanCongLai themPCForm = null;
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txttentangsv_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btThem_Click(object sender, EventArgs e)
        {
            // Nếu chưa tạo hoặc đã đóng
            if (themPCForm == null || themPCForm.IsDisposed)
            {
                themPCForm = new FrmPhanCongLai();
                themPCForm.MdiParent = this.MdiParent; // Gán FrmQLGV làm form cha
                themPCForm.Show();
            }
            else
            {
                themPCForm.Activate(); // Đưa form con lên trên
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void pnlThongtin_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btQlgv_Click(object sender, EventArgs e)
        {
            FrmQLGV frmQLGV = new FrmQLGV();
            frmQLGV.FormClosed += (s, args) => this.Close();
            frmQLGV.Show();
            this.Hide();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btktlh_Click(object sender, EventArgs e)
        {
            
        }

        private void btDangxuat_Click(object sender, EventArgs e)
        {
            DialogResult cc = MessageBox.Show("Bạn có muốn đăng xuất", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if ( cc == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btQlhk_Click(object sender, EventArgs e)
        {
            FrmQLHK frmQLHK = new FrmQLHK();
            frmQLHK.FormClosed += (s, args) => this.Close();
            frmQLHK.Show();
            this.Hide();
        }

        private void btQlmh_Click(object sender, EventArgs e)
        {
            FrmQLMH frmQLMH = new FrmQLMH();
            frmQLMH.FormClosed += (s, args) => this.Close();
            frmQLMH.Show();
            this.Hide();
        }

        private void btQltk_Click(object sender, EventArgs e)
        {
            FrmQLTK frmQLTK = new FrmQLTK();
            frmQLTK.FormClosed += (s, args) => this.Close();
            frmQLTK.Show();
            this.Hide();
        }

        private void btPcgd_Click(object sender, EventArgs e)
        {
            FrmPCGD frmPCGD = new FrmPCGD();
            frmPCGD.FormClosed += (s, args) => this.Close();
            frmPCGD.Show();
            this.Hide();
        }

        private void btTctt_Click(object sender, EventArgs e)
        {
            FrmTCTT frmTCTT = new FrmTCTT();
            frmTCTT.FormClosed += (s, args) => this.Close();
            frmTCTT.Show();
            this.Hide();
        }

        private void bttk_xbc_Click(object sender, EventArgs e)
        {
            FrmTKVBC frmTKVBC = new FrmTKVBC();
            frmTKVBC.FormClosed += (s, args) => this.Close();
            frmTKVBC.Show();
            this.Hide();
        }

        private void lstvGv_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
