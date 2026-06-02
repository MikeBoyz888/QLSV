using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Data;
using System.Windows.Forms;

namespace QLSV
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new LoginForm());
            while (true)
            {
                using (LoginForm loginForm = new LoginForm())
                {
                    var loginResult = loginForm.ShowDialog();

                    if (loginResult != DialogResult.OK)
                    {
                        break;
                    }

                    if (LoginForm.CurrentUserRole == "HR")
                    {
                        using (HRForm hrForm = new HRForm())
                        {
                            hrForm.ShowDialog();
                        }
                    }
                    else
                    {
                        using (MainForm mainForm = new MainForm())
                        {
                            mainForm.ShowDialog();
                        }
                    }

                    if (!ShouldRelogin())
                    {
                        break;
                    }
                }
            }
        }
        private static bool ShouldRelogin()
        {
            return MessageBox.Show("Do you want to login again?", "Relogin", MessageBoxButtons.YesNo) == DialogResult.Yes;
        }
    }
}
