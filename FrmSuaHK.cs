using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FrmSuaHK : Form
    {
        private string mahk; // Mã giảng viên được chọn
        private DBConnection db = new DBConnection();
        public Action LoadLaiDanhSach; // Callback để reload danh sách ở form chính
        public FrmSuaHK(string mahocky)
        {
            InitializeComponent();
            this.mahk = mahocky;
            txtMhk.Text = mahocky;        // hiện mã giảng viên
            txtMhk.ReadOnly = true;
        }
        private void FrmSuaGV_Load(object sender, EventArgs e)
        {
            LoadThongTinHK();
        }
        private void LoadThongTinHK()
        {
            string sql = $"SELECT * FROM hocky WHERE mahocky = '{mahk}'";
            DataTable dt = db.GetDataTable(sql);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                txtMhk.Text = row["mahocky"].ToString();
                txtThk.Text = row["tenhocky"].ToString();

                // Chuyển đổi ngày bắt đầu và kết thúc
                dtpNbd.Value = Convert.ToDateTime(row["ngaybatdau"]);
                dtpNkt.Value = Convert.ToDateTime(row["ngayketthuc"]);
            }
        }
        private void btThem_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu từ form
            string maHK = txtMhk.Text.Trim(); // Mã học kỳ (không cho sửa)
            string tenHK = txtThk.Text.Trim();
            string ngayBatDau = dtpNbd.Value.ToString("yyyy-MM-dd");
            string ngayKetThuc = dtpNkt.Value.ToString("yyyy-MM-dd");

            // 2. Kiểm tra trống
            if (string.IsNullOrWhiteSpace(maHK) ||
                string.IsNullOrWhiteSpace(tenHK))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin học kỳ.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Câu lệnh SQL cập nhật
            string sql = $"UPDATE hocky SET tenhocky = N'{tenHK}', " +
                         $"ngaybatdau = '{ngayBatDau}', ngayketthuc = '{ngayKetThuc}' " +
                         $"WHERE mahocky = '{maHK}'";

            try
            {
                int kq = db.ExecuteNonQuery(sql);

                if (kq > 0)
                {
                    MessageBox.Show("Cập nhật thông tin học kỳ thành công!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadLaiDanhSach?.Invoke(); // Gọi callback load lại danh sách (nếu có)
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật học kỳ!", "Lỗi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật dữ liệu: " + ex.Message);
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
