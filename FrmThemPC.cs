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
    public partial class FrmThemPC : Form
    {
        public Action LoadLaiDanhSach;
        DBConnection db = new DBConnection();
        public FrmThemPC()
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
            if (string.IsNullOrWhiteSpace(txtMpc.Text) ||
                string.IsNullOrWhiteSpace(txtMhk.Text) ||
                string.IsNullOrWhiteSpace(txtMh.Text) ||
                string.IsNullOrWhiteSpace(txtTbd.Text) ||
                string.IsNullOrWhiteSpace(txtTkt.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin học kỳ!");
                return;
            }

            // 2. Lấy dữ liệu từ form
            string maPC = txtMpc.Text.Trim();
            string maHK = txtMhk.Text.Trim();
            string maMH = txtMh.Text.Trim();
            string tietBD = txtTbd.Text.Trim();
            string tietKT = txtTkt.Text.Trim();
            string ngayD = dtpNday.Value.ToString("yyyy-MM-dd");



            // 4. Câu lệnh SQL thêm học kỳ
            string sql = $"INSERT INTO ctpc (mapc, mahocky, mamonhoc, tietbatdau, tietketthuc, ngayday) " +
                         $"VALUES ('{maPC}', '{maHK}', '{maMH}', '{tietBD}','{tietKT}','{ngayD}')";

            try
            {
                int kq = db.ExecuteNonQuery(sql);

                if (kq > 0)
                {
                    MessageBox.Show("Thêm phân công thành công!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Gọi hàm callback load lại danh sách ở form chính (nếu có)
                    LoadLaiDanhSach?.Invoke();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không thể thêm phân công!", "Lỗi",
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
