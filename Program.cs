using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Tạo form đăng nhập
            FrmDN frmLogin = new FrmDN();

            // Nếu đăng nhập thành công, mở Main Form
            if (frmLogin.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new FrmQLGV());
            }
            //Application.Run(new FrmQLGV());
        }
    }
}
