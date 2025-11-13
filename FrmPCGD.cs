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
    public partial class FrmPCGD : Form
    {
        private FrmThemPC themPCForm = null;
        private FrmSuaPC suaPCForm = null;
        DBConnection db = new DBConnection();
        public FrmPCGD()
        {
            InitializeComponent();

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Khóa SplitContainer (nếu cần)
            splitContainer1.IsSplitterFixed = true;
            AddPlaceholder(txttimkiem, "Nhập mã tìm kiếm phân công");
            LoadPhanCong();
        }
        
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
            FrmThemPC f = new FrmThemPC();
            f.LoadLaiDanhSach = LoadPhanCong; // Gán callback  để load lại danh sách sau khi thêm
            f.ShowDialog(); // chỉ cần dòng này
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
            FrmKTLTGD frmKTLTGD = new FrmKTLTGD();
            frmKTLTGD.FormClosed += (s, args) => this.Close();
            frmKTLTGD.Show();
            this.Hide();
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

        private void btSua_Click(object sender, EventArgs e)
        {
            if (lstvGv.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phân công cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maPC = lstvGv.SelectedItems[0].SubItems[0].Text;

            FrmSuaPC f = new FrmSuaPC(maPC);
            f.LoadLaiDanhSach = LoadPhanCong; // Callback để cập nhật lại danh sách
            f.ShowDialog();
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
        private void LoadPhanCong()
        {
            lstvGv.Items.Clear();
            string sql = "SELECT * FROM ctpc";
            DataTable dt = db.GetDataTable(sql);

            foreach (DataRow row in dt.Rows)
            {
                ListViewItem item = new ListViewItem(row["mapc"].ToString());
                item.SubItems.Add(row["mahocky"].ToString());
                item.SubItems.Add(row["mamonhoc"].ToString());
                item.SubItems.Add(row["tietbatdau"].ToString());
                item.SubItems.Add(row["tietketthuc"].ToString());
                item.SubItems.Add(Convert.ToDateTime(row["ngayday"]).ToString("yyyy-MM-dd"));
                lstvGv.Items.Add(item);
            }
        }

        private void btXoa_Click(object sender, EventArgs e)
        {
            // 1️⃣ Kiểm tra có chọn dòng nào chưa
            if (lstvGv.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phân công cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ Lấy đầy đủ khóa chính từ dòng được chọn
            string maPC = lstvGv.SelectedItems[0].SubItems[0].Text;
            string maHK = lstvGv.SelectedItems[0].SubItems[1].Text;
            string maMH = lstvGv.SelectedItems[0].SubItems[2].Text;
            string tietBD = lstvGv.SelectedItems[0].SubItems[3].Text;
            string tietKT = lstvGv.SelectedItems[0].SubItems[4].Text;

            // 3️⃣ Xác nhận xóa
            DialogResult dr = MessageBox.Show(
                $"Bạn có chắc muốn xóa phân công:\n- Mã PC: {maPC}\n- Học kỳ: {maHK}\n- Môn học: {maMH}\n- Tiết: {tietBD} - {tietKT} ?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                try
                {
                    // 4️⃣ Câu lệnh SQL xóa chính xác theo khóa chính
                    string sql = $@"
                    DELETE FROM ctpc 
                    WHERE mapc = '{maPC}'
                    AND mahocky = '{maHK}'
                    AND mamonhoc = '{maMH}'
                    AND tietbatdau = '{tietBD}'
                    AND tietketthuc = '{tietKT}'";

                    int kq = db.ExecuteNonQuery(sql);

                    if (kq > 0)
                    {
                        MessageBox.Show("Xóa phân công thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPhanCong(); // Load lại danh sách
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy phân công cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }
        private void TimKiemPhanCong(string keyword)
        {
            lstvGv.Items.Clear();

            string sql = $"SELECT * FROM ctpc WHERE mapc LIKE '%{keyword}%'";

            DataTable dt = db.GetDataTable(sql);

            foreach (DataRow row in dt.Rows)
            {
                ListViewItem item = new ListViewItem(row["mapc"].ToString());
                item.SubItems.Add(row["mahocky"].ToString());
                item.SubItems.Add(row["mamonhoc"].ToString());
                item.SubItems.Add(row["tietbatdau"].ToString());
                item.SubItems.Add(row["tietketthuc"].ToString());
                item.SubItems.Add(Convert.ToDateTime(row["ngayday"]).ToString("yyyy-MM-dd"));
                lstvGv.Items.Add(item);
            }
        }

        private void btTimkiem_Click(object sender, EventArgs e)
        {
            string keyword = txttimkiem.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                LoadPhanCong();

            }
            else
            {
                TimKiemPhanCong(keyword);

            }
        }
    }
}
