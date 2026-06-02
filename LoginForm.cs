using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Data.SqlClient;
using Microsoft.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Diagnostics;

namespace QLSV
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            toolTip1 = new ToolTip();
            toolTip1.AutoPopDelay = 60000;
            toolTip1.InitialDelay = 100;
            toolTip1.ShowAlways = true;

            // Gán ToolTip
            toolTip1.SetToolTip(textBoxUsername, "Input your Username here");
            toolTip1.SetToolTip(textBoxPassword, "Input your Password here");
            toolTip1.SetToolTip(ButtonLogin, "Click to Login your account");
            toolTip1.SetToolTip(ButtonCancel, "Click to Cancel the form");
            toolTip1.SetToolTip(buttonRegister, "Click to Register new account");

            // ẩn ToolTip khi người dùng nhập hoặc nhấn
            textBoxUsername.TextChanged += HideToolTip;
            textBoxPassword.TextChanged += HideToolTip;
            ButtonLogin.Click += HideToolTip;
            ButtonCancel.Click += HideToolTip;
            buttonRegister.Click += HideToolTip;

            // Initialize radio buttons
            radioButtonStudent.CheckedChanged += RadioButton_CheckedChanged;
            radioButtonHR.CheckedChanged += RadioButton_CheckedChanged;
        }

        private (bool success, int userId) VerifyLogin(string username, string password, bool isHumanResource)
        {
            MY_DB db = new MY_DB();

            // Xác định bảng và cột tương ứng
            string tableName = isHumanResource ? "hr" : "login";
            string usernameColumn = isHumanResource ? "uname" : "username";
            string passwordColumn = isHumanResource ? "pwd" : "password";
            string requiredRole = isHumanResource ? "HR" : "Student";

            // Chỉ lấy uid nếu là HR
            string selectColumns = isHumanResource ? "uid" : "1";
            string query = $"SELECT {selectColumns} FROM {tableName} WHERE {usernameColumn} = @User AND {passwordColumn} = @Pass AND role = @Role";

            try
            {
                using (SqlCommand command = new SqlCommand(query, db.getConnection))
                {
                    command.Parameters.Add("@User", SqlDbType.VarChar).Value = username;
                    command.Parameters.Add("@Pass", SqlDbType.VarChar).Value = password;
                    command.Parameters.Add("@Role", SqlDbType.VarChar).Value = requiredRole;

                    db.getConnection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userId = isHumanResource ? reader.GetInt32(0) : 0; // Chỉ lấy uid nếu là HR
                            Debug.WriteLine($"Login successful. UserID: {userId}");
                            return (true, userId);
                        }
                        return (false, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Database Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return (false, 0);
            }
            finally
            {
                if (db.getConnection.State == ConnectionState.Open)
                    db.getConnection.Close();
            }
        }
        public static string CurrentUsername;
        public static string CurrentUserRole;
        public static string CurrentUserID;

        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb != null && rb.Checked)
            {
                // Uncheck the other radio button
                if (rb == radioButtonStudent)
                {
                    radioButtonHR.Checked = false;
                }
                else if (rb == radioButtonHR)
                {
                    radioButtonStudent.Checked = false;
                }
            }
        }

        private void ButtonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ButtonLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxUsername.Text) ||
        string.IsNullOrEmpty(textBoxPassword.Text))
            {
                MessageBox.Show("Please enter both username and password",
                              "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isHR = radioButtonHR.Checked;
            bool isStudent = radioButtonStudent.Checked;

            if (!isHR && !isStudent)
            {
                MessageBox.Show("Please select a role (Student or HR)",
                              "Role Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var (success, userId) = VerifyLogin(textBoxUsername.Text, textBoxPassword.Text, isHR);

            if (success)
            {
                // Lưu thông tin user
                CurrentUsername = textBoxUsername.Text;
                CurrentUserRole = isHR ? "HR" : "Student";
                CurrentUserID = isHR ? userId.ToString() : null; // Chỉ lưu ID nếu là HR

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid username, password or role",
                              "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Reset màu khi bắt đầu nhập lại
        private void TextBoxUsername_TextChanged(object sender, EventArgs e)
        {
            textBoxUsername.BackColor = Color.White;
        }

        private void TextBoxPassword_TextChanged(object sender, EventArgs e)
        {
            textBoxPassword.BackColor = Color.White;
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show(this);
        }

        private void checkBoxShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            textBoxPassword.PasswordChar = checkBoxShowPassword.Checked ? '\0' : '*';
        }

        private void HideToolTip(object sender, EventArgs e)
        {
            toolTip1.Hide(this);
        }

        private void labelForgotPassword_Click(object sender, EventArgs e)
        {
            ForgotPassword forgotPassword = new ForgotPassword();
            forgotPassword.Show(this);
        }
    }
}