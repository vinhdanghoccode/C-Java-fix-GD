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
    public partial class FrmSuaGV : Form
    {
        private string maGV; // Mã giảng viên được chọn
        private DBConnection db = new DBConnection();

        public Action LoadLaiDanhSach; // Callback để reload danh sách ở form chính
        public FrmSuaGV(string maGiangVien)
        {
            InitializeComponent();
            this.maGV = maGiangVien;
            txtMgv.Text = maGV;        // hiện mã giảng viên
            txtMgv.ReadOnly = true;
        }
        private void FrmSuaGV_Load(object sender, EventArgs e)
        {
            LoadThongTinGV();
        }

        private void LoadThongTinGV()
        {
            string sql = $"SELECT * FROM giangvien WHERE magv = '{maGV}'";
            DataTable dt = db.GetDataTable(sql);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtMgv.Text = row["magv"].ToString();
                txtHvt.Text = row["tengv"].ToString();
                txtQq.Text = row["quequan"].ToString();
                txtSdt.Text = row["sodienthoai"].ToString();
                dtpNs.Value = Convert.ToDateTime(row["ngaysinh"]);

                if (row["gioitinh"].ToString() == "Nam") rbNam.Checked = true;
                else rbNu.Checked = true;
            }
        }

        private void btThem_Click(object sender, EventArgs e)
        {
            string ten = txtHvt.Text.Trim();
            string qq = txtQq.Text.Trim();
            string sdt = txtSdt.Text.Trim();
            string ns = dtpNs.Value.ToString("yyyy-MM-dd");
            string gt = rbNam.Checked ? "Nam" : "Nữ";

            string sql = $"UPDATE GiangVien SET tengv = N'{ten}', quequan = N'{qq}', " +
                         $"ngaysinh = '{ns}', gioitinh = N'{gt}', sodienthoai = '{sdt}' WHERE magv = '{maGV}'";

            int kq = db.ExecuteNonQuery(sql);

            if (kq > 0)
            {
                MessageBox.Show("Cập nhật thông tin giảng viên thành công!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadLaiDanhSach?.Invoke(); // gọi callback load lại danh sách
                this.Close();
            }
            else
            {
                MessageBox.Show("Không thể cập nhật giảng viên!", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmThem_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void rbNam_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtSdt_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtQq_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpNs_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtHvt_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMgv_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbNu_CheckedChanged(object sender, EventArgs e)
        {

        }

        
    }
}
