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
    public partial class FrmThemHK : Form
    {
        public Action LoadLaiDanhSach;
        DBConnection db = new DBConnection();
        public FrmThemHK()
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

        private void btThem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra trống
            if (string.IsNullOrWhiteSpace(txtMhk.Text) ||
                string.IsNullOrWhiteSpace(txtThk.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin học kỳ!");
                return;
            }

            // 2. Lấy dữ liệu từ form
            string maHK = txtMhk.Text.Trim();
            string tenHK = txtThk.Text.Trim();
            string ngayBD = dtpNbd.Value.ToString("yyyy-MM-dd");
            string ngayKT = dtpNkt.Value.ToString("yyyy-MM-dd");

            // 3. Kiểm tra logic ngày (optional)
            if (DateTime.Parse(ngayKT) < DateTime.Parse(ngayBD))
            {
                MessageBox.Show("Ngày kết thúc phải sau ngày bắt đầu!");
                return;
            }

            // 4. Câu lệnh SQL thêm học kỳ
            string sql = $"INSERT INTO hocky (mahocky, tenhocky, ngaybatdau, ngayketthuc) " +
                         $"VALUES ('{maHK}', N'{tenHK}', '{ngayBD}', '{ngayKT}')";

            try
            {
                int kq = db.ExecuteNonQuery(sql);

                if (kq > 0)
                {
                    MessageBox.Show("Thêm học kỳ thành công!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Gọi hàm callback load lại danh sách ở form chính (nếu có)
                    LoadLaiDanhSach?.Invoke();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không thể thêm học kỳ!", "Lỗi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dữ liệu: " + ex.Message, "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
