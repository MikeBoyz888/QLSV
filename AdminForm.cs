using Microsoft.Identity.Client.NativeInterop;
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
    public partial class AdminForm : Form
    {
        ACCOUNT account = new ACCOUNT();
        public AdminForm()
        {
            InitializeComponent();
        }
        private void AdminForm_Load(object sender, EventArgs e)
        {
            dataGridViewAccount.ReadOnly = true;
            dataGridViewAccount.RowTemplate.Height = 50; // chỉnh cao 1 dòng cho đẹp
            dataGridViewAccount.DataSource = account.getAccounts(); // lấy danh sách account

            dataGridViewAccount.AllowUserToAddRows = false; // không cho thêm dòng trắng

            // Đặt tên cột dễ nhìn
            dataGridViewAccount.Columns["username"].HeaderText = "Tên Đăng Nhập";
            dataGridViewAccount.Columns["password"].HeaderText = "Mật Khẩu";
            dataGridViewAccount.Columns["status"].HeaderText = "Trạng Thái";
            dataGridViewAccount.Columns["role"].HeaderText = "Quyền";

            // Căn giữa dữ liệu ở 1 số cột cho đẹp
            dataGridViewAccount.Columns["status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewAccount.Columns["role"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Tùy chỉnh tự động vừa cột
            dataGridViewAccount.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void loadAccountList()
        {
            dataGridViewAccount.DataSource = account.getAccounts();
        }

        private void buttonAccept_Click(object sender, EventArgs e)
        {
            if (dataGridViewAccount.CurrentRow != null)
            {
                string username = dataGridViewAccount.CurrentRow.Cells["username"].Value.ToString();
                if (account.updateStatus(username, "Active"))
                {
                    loadAccountList();
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewAccount.CurrentRow != null)
            {
                string username = dataGridViewAccount.CurrentRow.Cells["username"].Value.ToString();
                if (account.deleteAccount(username))
                {
                    loadAccountList();
                }
            }
        }
    }
}
