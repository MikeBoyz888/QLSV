using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.Logging;

namespace QLSV
{
    public partial class ContactListForm: Form
    {
        public ContactListForm()
        {
            InitializeComponent();
            dataGridViewContacts.ReadOnly = true;
            dataGridViewContacts.AllowUserToAddRows = false;
            dataGridViewContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Event handlers
            this.Load += ContactListForm_Load;
            dataGridViewContacts.AutoGenerateColumns = false;
            SetupDataGridViewColumns();
        }
        private void SetupDataGridViewColumns()
        {
            dataGridViewContacts.Columns.Clear();

            dataGridViewContacts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colFName",
                DataPropertyName = "fname", 
                HeaderText = "First Name",  
                Width = 120,
                ReadOnly = true           
            });

            dataGridViewContacts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colLName",
                DataPropertyName = "lname",
                HeaderText = "Last Name",
                Width = 120,
                ReadOnly = true
            });

            dataGridViewContacts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colPhone",
                DataPropertyName = "phone",
                HeaderText = "Phone Number",
                Width = 100,
                ReadOnly = true
            });

            dataGridViewContacts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colEmail",
                DataPropertyName = "email",
                HeaderText = "Email Address",
                Width = 180,
                ReadOnly = true
            });

            dataGridViewContacts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colAddress",
                DataPropertyName = "address",
                HeaderText = "Address",
                Width = 200,
                ReadOnly = true
            });

            dataGridViewContacts.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colID",
                DataPropertyName = "id",
                HeaderText = "ID",
                Visible = false 
            });

            dataGridViewContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewContacts.AllowUserToAddRows = false;
            dataGridViewContacts.ReadOnly = true;
            dataGridViewContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        private void ContactListForm_Load(object sender, EventArgs e)
        {
            LoadGroups();
        }

        private void LoadGroups()
        {
            MY_DB db = new MY_DB();
            using (var cmd = new SqlCommand("SELECT id, name FROM mygroups WHERE userid = @uid", db.getConnection))
            {
                cmd.Parameters.AddWithValue("@uid", LoginForm.CurrentUserID);

                try
                {
                    db.openConnection();
                    var dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    listBoxGroups.DisplayMember = "name";
                    listBoxGroups.ValueMember = "id";
                    listBoxGroups.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading groups: " + ex.Message);
                }
            }
        }

        private void listBoxGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxGroups.SelectedValue != null)
            {
                LoadContacts((int)listBoxGroups.SelectedValue);
            }
        }

        private void LoadContacts(int groupId)
        {
            MY_DB db = new MY_DB();
            using (var cmd = new SqlCommand(
                "SELECT userid, fname, lname, phone, email, address FROM mycontact " +
                "WHERE group_id = @gid", db.getConnection))
            {
                cmd.Parameters.AddWithValue("@gid", groupId);

                try
                {
                    db.openConnection();
                    var dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    dataGridViewContacts.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading contacts: " + ex.Message);
                }
            }
        }
    }
}
