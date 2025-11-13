using System;
using System.Data;
using System.Data.SqlClient;

namespace WindowsFormsApp1
{
    public class DBConnection
    {
        private readonly string connectionString =
            "Data Source=Admin-PC;Initial Catalog=quanly_baocao;Integrated Security=True;Encrypt=False";
        private SqlConnection conn;

        // Mở kết nối
        public void OpenConn()
        {
            if (conn == null)
                conn = new SqlConnection(connectionString);

            if (conn.State == ConnectionState.Closed)
                conn.Open();
        }

        // Đóng kết nối
        public void CloseConn()
        {
            if (conn != null && conn.State == ConnectionState.Open)
                conn.Close();
        }

        // Hàm thực thi SELECT, trả về DataTable
        public DataTable GetDataTable(string query)
        {
            DataTable dt = new DataTable();
            OpenConn();

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            CloseConn();
            return dt;
        }

        // Hàm thực thi INSERT, UPDATE, DELETE
        public int ExecuteNonQuery(string query)
        {
            OpenConn();

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                int result = cmd.ExecuteNonQuery();
                CloseConn();
                return result;
            }
        }
    }
}
