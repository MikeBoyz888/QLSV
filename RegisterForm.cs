using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace QLSV
{
    public partial class RegisterForm : Form
    {
        MY_DB myDB = new MY_DB();
        int time = 60;
        string randomCode;
        public static string to;
        public RegisterForm()
        {
            InitializeComponent();
            radioButtonStudent.CheckedChanged += RadioButton_CheckedChanged;
            radioButtonHR.CheckedChanged += RadioButton_CheckedChanged;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSendCode_Click(object sender, EventArgs e)
        {
            if (textBoxEmail.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your email address", "Add Account",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existEmail() == true)
            {
                MessageBox.Show("Email already used, please enter another email",
                    "Add Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string from, pass, messageBody;
            Random rand = new Random();
            randomCode = (rand.Next(999999)).ToString();
            MailMessage message = new MailMessage();
            to = textBoxEmail.Text.Trim();
            from = ConfigurationManager.AppSettings["EmailAccount"];
            pass = ConfigurationManager.AppSettings["EmailPassword"];
            messageBody = "Code: " + randomCode;
            message.To.Add(to);
            message.From = new MailAddress(from);
            message.Body = messageBody;
            message.Subject = "Account creation code";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com");
            smtp.EnableSsl = true;
            smtp.Port = 587;
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtp.Credentials = new NetworkCredential(from, pass);

            try
            {
                smtp.Send(message);
                MessageBox.Show("Code send successfully", "Code",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                timerSendCode.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private bool checkCode()
        {
            if (textBoxCode.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your code", "Forget Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (randomCode == textBoxCode.Text.ToString())
            {
                to = textBoxEmail.Text;
                return true;
            }
            else
            {
                MessageBox.Show("Wrong code");
                return false;
            }
        }
        private void timerSendCode_Tick(object sender, EventArgs e)
        {
            if (time >= 0)
            {
                buttonSendCode.Enabled = false;
                labelNotice.Text = "Resend code in " + time + " seconds";
                time--;
            }
            else
            {
                labelNotice.Text = "";
                time = 60;
                buttonSendCode.Enabled = true;
                timerSendCode.Enabled = false;
            }
        }
        private void buttonConfirm_Click(object sender, EventArgs e)
        {
            MY_DB myDB = new MY_DB();

            // Thêm tham số @role vào câu lệnh SQL
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO login (username, password, email, role) VALUES (@username, @password, @email, @role)",
                myDB.getConnection);

            cmd.Parameters.Add("@username", SqlDbType.Char).Value = textBoxUsername.Text;
            cmd.Parameters.Add("@password", SqlDbType.Char).Value = textBoxPassword.Text;
            cmd.Parameters.Add("@email", SqlDbType.NChar).Value = textBoxEmail.Text;

            // Thêm giá trị role dựa trên RadioButton được chọn
            cmd.Parameters.Add("@role", SqlDbType.NVarChar).Value =
                radioButtonStudent.Checked ? "Student" : "HR";

            if (checkInfor())
            {
                if (!radioButtonStudent.Checked && !radioButtonHR.Checked)
                {
                    MessageBox.Show("Please select your role (Student or HR)",
                        "Create Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (checkCode() == false)
                {
                    return;
                }

                if (textBoxPassword.Text != textBoxRepassword.Text)
                {
                    MessageBox.Show("Password authentication is wrong, please check again",
                        "Create Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBoxRepassword.Text = "";
                    return;
                }

                myDB.openConnection();
                if (checkUserExist(textBoxUsername.Text.ToString().Trim()) == false)
                {
                    MessageBox.Show("This username has already existed", "Create Account",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cmd.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Account successfully created", "Create Account",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (radioButtonStudent.Checked)
                    {
                        try
                        {
                            MessageBox.Show("It's seem you're a new student! Register your information HERE!");
                            AddStudentForm addStudentForm = new AddStudentForm();
                            addStudentForm.Show();
                            this.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi mở form: " + ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Registration error", "Create Account",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                myDB.closeConnection();
            }
            else
            {
                MessageBox.Show("Please do not leave information blank", "Create Account",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void ClearForm()
        {
            textBoxUsername.Text = "";
            textBoxPassword.Text = "";
            textBoxRepassword.Text = "";
            textBoxEmail.Text = "";
            textBoxCode.Text = "";
            radioButtonStudent.Checked = false;
            radioButtonHR.Checked = false;
        }
        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            // Tự động bỏ chọn RadioButton còn lại
            if (sender == radioButtonStudent && radioButtonStudent.Checked)
            {
                radioButtonHR.Checked = false;
            }
            else if (sender == radioButtonHR && radioButtonHR.Checked)
            {
                radioButtonStudent.Checked = false;
            }
        }
        private bool checkUserExist(string usn)
        {
            MY_DB myDB = new MY_DB();
            myDB.openConnection();

            SqlCommand cmd = new SqlCommand("Select * from login where username = @username", myDB.getConnection);
            cmd.Parameters.Add("@username", SqlDbType.NChar).Value = usn;

            var result = cmd.ExecuteReader();
            if (result.HasRows)
            {
                myDB.closeConnection();
                return false;
            }
            myDB.closeConnection();
            return true;
        }
        private bool checkInfor()
        {
            if (textBoxUsername.Text.Trim() == "" ||
                textBoxPassword.Text.Trim() == "" ||
                textBoxRepassword.Text.Trim() == "" ||
                textBoxCode.Text.Trim() == "")
            {
                return false;
            }
            return true;
        }
        private bool existEmail()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("select * from login where email = '" +
                    textBoxEmail.Text.Trim() + "'", myDB.getConnection);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable tb = new DataTable();
                adapter.Fill(tb);
                if (tb.Rows.Count > 0)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR: " + ex.Message, "Add Account",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
