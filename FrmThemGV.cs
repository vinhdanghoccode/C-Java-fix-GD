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
    public partial class FrmThemGV : Form
    {
        public Action LoadLaiDanhSach;
        DBConnection db = new DBConnection();
        public FrmThemGV()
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
        

        private void btThem_Click_1(object sender, EventArgs e)
        {
            // 1. Kiểm tra trống
            if (string.IsNullOrWhiteSpace(txtMgv.Text) ||
                string.IsNullOrWhiteSpace(txtHvt.Text) ||
                string.IsNullOrWhiteSpace(txtQq.Text) ||
                string.IsNullOrWhiteSpace(txtSdt.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            // 2. Lấy dữ liệu từ form
            string maGV = txtMgv.Text.Trim();
            string hoTen = txtHvt.Text.Trim();
            string queQuan = txtQq.Text.Trim();
            string sdt = txtSdt.Text.Trim();
            string gioiTinh = rbNam.Checked ? "Nam" : "Nu";
            string ngaySinh = dtpNs.Value.ToString("yyyy-MM-dd"); // format yyyy-MM-dd cho SQL

            // 3. Kiểm tra số điện thoại có đúng định dạng số không (optional)
            if (!long.TryParse(sdt, out _))
            {
                MessageBox.Show("Số điện thoại không hợp lệ.");
                return;
            }

            // 4. Câu lệnh SQL thêm giảng viên
            string sql = $"INSERT INTO GiangVien (magv, tengv, ngaysinh, gioitinh, quequan, sodienthoai) " +
                         $"VALUES ('{maGV}', N'{hoTen}', '{ngaySinh}', N'{gioiTinh}', N'{queQuan}', '{sdt}')";

            try
            {
                int kq = db.ExecuteNonQuery(sql);

                if (kq > 0)
                {
                    MessageBox.Show("Thêm giảng viên thành công!");

                    // Gọi form cha load lại ListView
                    LoadLaiDanhSach?.Invoke();

                    this.Close(); // đóng form thêm
                }
                else
                {
                    MessageBox.Show("Thêm thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dữ liệu: " + ex.Message);
            }
        }
    }
}
