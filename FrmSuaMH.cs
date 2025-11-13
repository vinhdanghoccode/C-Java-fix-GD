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
    public partial class FrmSuaMH : Form
    {
        private string mamh; // Mã giảng viên được chọn
        private DBConnection db = new DBConnection();
        public Action LoadLaiDanhSach; // Callback để reload danh sách ở form chính

        public FrmSuaMH(string mamonhoc)
        {
            InitializeComponent();
            this.mamh = mamonhoc;
            txtMgv.Text = mamonhoc;        // hiện mã giảng viên
            txtMgv.ReadOnly = true;
        }
        private void FrmSuaGV_Load(object sender, EventArgs e)
        {
            LoadThongTinMH();
        }
        private void LoadThongTinMH()
        {
            string sql = $"SELECT * FROM monhoc WHERE mamon = '{mamh}'";
            DataTable dt = db.GetDataTable(sql);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                txtMgv.Text = row["mamonhoc"].ToString();
                txtHvt.Text = row["tenmon"].ToString();
                txtQq.Text = row["sotiet"].ToString();
                txtSdt.Text = row["sotinchi"].ToString();

            }
        }
        private void btThem_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu từ form
            string maMh = txtMgv.Text.Trim(); // Mã học kỳ (không cho sửa)
            string tenMH = txtHvt.Text.Trim();
            string soTiet = txtQq.Text.Trim();
            string soTinChi = txtSdt.Text.Trim();

            // 2. Kiểm tra trống
            if (string.IsNullOrWhiteSpace(maMh) ||
                string.IsNullOrWhiteSpace(tenMH) ||
                string.IsNullOrWhiteSpace(soTiet) ||
                string.IsNullOrWhiteSpace(soTinChi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin môn học.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Câu lệnh SQL cập nhật
            string sql = $"UPDATE monhoc SET tenmon = N'{tenMH}', " +
                         $"sotiet = '{soTiet}', sotinchi = '{soTinChi}' " +
                         $"WHERE mamonhoc = '{maMh}'";

            try
            {
                int kq = db.ExecuteNonQuery(sql);

                if (kq > 0)
                {
                    MessageBox.Show("Cập nhật thông tin môn học thành công!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadLaiDanhSach?.Invoke(); // Gọi callback load lại danh sách (nếu có)
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật môn học!", "Lỗi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật dữ liệu: " + ex.Message);
            }
        }
        public FrmSuaMH()
        {
            InitializeComponent();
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
