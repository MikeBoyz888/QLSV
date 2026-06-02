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
    public partial class SelectContact : Form
    {
        public delegate void SelectContactDelegate(DataRow row);
        public event SelectContactDelegate OnContactSelected;
        public SelectContact()
        {
            InitializeComponent();
            dataGridViewContacts.ReadOnly = true;
            dataGridViewContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewContacts.MultiSelect = false;
            dataGridViewContacts.AllowUserToAddRows = false;
            dataGridViewContacts.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void SelectContact_Load(object sender, EventArgs e)
        {
            var db = new MY_DB();
            using (var adapter = new SqlDataAdapter(
                "SELECT id, fname, lname, group_id, phone, email, address, pic FROM mycontact",
                db.getConnection))
            {
                var table = new DataTable();
                adapter.Fill(table);
                dataGridViewContacts.DataSource = table;
            }
        }

        private void buttonSelect_Click(object sender, EventArgs e)
        {
            if (dataGridViewContacts.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một contact.", "Chưa chọn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var drv = dataGridViewContacts.CurrentRow.DataBoundItem as DataRowView;
            if (drv != null)
            {
                // Invoke the subscribed event
                OnContactSelected?.Invoke(drv.Row);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
