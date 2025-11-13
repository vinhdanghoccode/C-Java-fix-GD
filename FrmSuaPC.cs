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
    public partial class FrmSuaPC : Form
    {
        private string mapc; // Mã giảng viên được chọn
        private string old_maHK;
        private string old_maMH;
        private int old_tbd;
        private int old_tkt;

        private DBConnection db = new DBConnection();
        public Action LoadLaiDanhSach; // Callback để reload danh sách ở form chính
        public FrmSuaPC(string mapc)
        {
            InitializeComponent();
            this.mapc = mapc;
            txtMpc.Text = mapc;        // hiện mã giảng viên
            txtMpc.ReadOnly = true;
        }
        

        private void FrmThem_Load(object sender, EventArgs e)
        {
            LoadThongTinPC();
        }

        private void LoadThongTinPC()
        {
            string sql = $"SELECT * FROM ctpc WHERE mapc = '{mapc}'";
            DataTable dt = db.GetDataTable(sql);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                txtMpc.Text = row["mapc"].ToString();
                txtMhk.Text = row["mahocky"].ToString();
                txtMh.Text = row["mamonhoc"].ToString();
                txtTbd.Text = row["tietbatdau"].ToString();
                txtTkt.Text = row["tietketthuc"].ToString();
                dtpNday.Value = Convert.ToDateTime(row["ngayday"]);

                old_maHK = row["mahocky"].ToString();
                old_maMH = row["mamonhoc"].ToString();
                old_tbd = Convert.ToInt32(row["tietbatdau"]);
                old_tkt = Convert.ToInt32(row["tietketthuc"]);
            }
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
            // 1. Lấy dữ liệu từ form
            string maPC = txtMpc.Text.Trim();//khong sửa
            string maHK = txtMhk.Text.Trim();
            string maMH = txtMh.Text.Trim();
            int tietBD = int.Parse(txtTbd.Text);
            int tietKT = int.Parse(txtTkt.Text);
            string ngayD = dtpNday.Value.ToString("yyyy-MM-dd");

            // 2. Kiểm tra trống
            if (string.IsNullOrWhiteSpace(maHK) ||
                string.IsNullOrWhiteSpace(maMH) )
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin phân công.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            string sql = $@"
                UPDATE ctpc SET 
                    mahocky = '{maHK}', 
                    mamonhoc = '{maMH}', 
                    tietbatdau = {tietBD}, 
                    tietketthuc = {tietKT}, 
                    ngayday = '{ngayD}'
                WHERE mapc = '{maPC}' 
                  AND mahocky = '{old_maHK}'
                  AND mamonhoc = '{old_maMH}'
                  AND tietbatdau = {old_tbd}
                  AND tietketthuc = {old_tkt};";

            try
            {
                int kq = db.ExecuteNonQuery(sql);

                if (kq > 0)
                {
                    MessageBox.Show("Cập nhật thông tin phân công thành công!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadLaiDanhSach?.Invoke(); // Gọi callback load lại danh sách (nếu có)
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật phân công!", "Lỗi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật dữ liệu: " + ex.Message);
            }
        }
    }
}
