using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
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

            using (FrmDangNhap loginForm = new FrmDangNhap())
            {
                if (loginForm.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new FrmMain());
        }
    }
}
