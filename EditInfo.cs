using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QLSV
{
    public partial class EditInfo : Form
    {
        private string originalUsername;
        public EditInfo(string username)
        {
            InitializeComponent();
            originalUsername = username;
            textBoxUsername.Text = username;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            string newUsername = textBoxUsername.Text.Trim();
            string newPassword = textBoxPassword.Text.Trim();

            if (string.IsNullOrEmpty(newUsername) || string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Username và Password không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MY_DB db = new MY_DB();
            string query = "UPDATE hr SET uname = @newUname, pwd = @newPwd WHERE uname = @oldUname";

            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                cmd.Parameters.AddWithValue("@newUname", newUsername);
                cmd.Parameters.AddWithValue("@newPwd", newPassword);
                cmd.Parameters.AddWithValue("@oldUname", originalUsername);

                try
                {
                    db.openConnection();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Cập nhật thông tin thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        originalUsername = newUsername; // cập nhật username mới
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    db.closeConnection();
                }
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
