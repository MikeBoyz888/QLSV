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
    public partial class ForgotPassword : Form
    {
        string randomCode;
        public static string to;
        public ForgotPassword()
        {
            InitializeComponent();
        }

        private void buttonSendCode_Click(object sender, EventArgs e)
        {
            if (textBoxEmail.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your email address", "Forgot Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            message.Subject = "Password resetting code";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com")
            {
                EnableSsl = true,
                Port = 587,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Credentials = new NetworkCredential(from, pass)
            };

            try
            {
                smtp.Send(message);
                MessageBox.Show("Code sent successfully", "Code",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonVerifyCode_Click(object sender, EventArgs e)
        {
            if (textBoxCode.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your code", "Forgot Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (randomCode == textBoxCode.Text.ToString())
            {
                to = textBoxEmail.Text;
                MY_DB db = new MY_DB();
                string connectionString = db.getConnection.ConnectionString;
                ChangePassword changePassword = new ChangePassword(connectionString);
                this.Hide();

                if (changePassword.ShowDialog() == DialogResult.Cancel)
                    this.Show();
            }
            else
            {
                MessageBox.Show("Wrong code");
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
