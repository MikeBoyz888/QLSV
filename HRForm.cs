using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.Logging;

namespace QLSV
{
    public partial class HRForm : Form
    {
        public HRForm()
        {
            InitializeComponent();
        }
        private void LoadGroupList(ComboBox cb)
        {
            MY_DB db = new MY_DB();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT id, name FROM mygroups", db.getConnection);
            DataTable table = new DataTable();
            adapter.Fill(table);

            cb.DataSource = table;
            cb.DisplayMember = "name";
            cb.ValueMember = "id";
        }

        private void HRForm_Load(object sender, EventArgs e)
        {
            LoadGroupList(comboBoxGroupEdit);
            LoadGroupList(comboBoxGroupRemove);
            labelWelcome.Text = $"Welcome {GetLastName(LoginForm.CurrentUsername)}";
        }
        private string GetLastName(string username)
        {
            string lastName = "";
            MY_DB db = new MY_DB();
            string query = "SELECT l_name FROM hr WHERE uname = @username";
            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                cmd.Parameters.AddWithValue("@username", username);
                try
                {
                    db.openConnection();
                    var result = cmd.ExecuteScalar();
                    if (result != null)
                        lastName = result.ToString();
                }
                finally
                {
                    db.closeConnection();
                }
            }
            return lastName;
        }
        private void RefreshAllGroupComboboxes()
        {
            LoadGroupList(comboBoxGroupEdit);
            LoadGroupList(comboBoxGroupRemove);
        }

        private void ClearAllTextboxes()
        {
            textBoxGroupName.Clear();
            textBoxNewName.Clear();
        }

        private void buttonContactAdd_Click(object sender, EventArgs e)
        {
            AddContact addcontact = new AddContact();
            addcontact.Show(this);
        }

        private void buttonContactEdit_Click(object sender, EventArgs e)
        {
            EditContact editcontact = new EditContact();
            editcontact.Show(this);
        }

        private void buttonSelect_Click(object sender, EventArgs e)
        {
            using (var selectForm = new SelectContact())
            {
                // Subscribe to the selection event
                selectForm.OnContactSelected += row =>
                {
                    textBoxID.Text = row["id"].ToString();
                };

                // Show as modal dialog to wait for selection
                selectForm.ShowDialog(this);
            }
        }

        private void buttonContactRemove_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxID.Text, out int contactId))
            {
                MessageBox.Show("Please enter valid ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Delete Contact with ID = " + contactId + "?", "Confirmation",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            MY_DB db = new MY_DB();

            using (var cmd = new SqlCommand("DELETE FROM mycontact WHERE id = @id", db.getConnection))
            {
                cmd.Parameters.AddWithValue("@id", contactId);
                try
                {
                    db.openConnection();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Delete Successfully." : "Contact not avalable.",
                                    "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBoxID.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    db.closeConnection();
                }
            }
        }

        private void buttonShowList_Click(object sender, EventArgs e)
        {
            ContactListForm contactListForm = new ContactListForm();
            contactListForm.Show(this);
        }

        private void buttonLabelEdit_Click(object sender, EventArgs e)
        {
            EditInfo editInfo = new EditInfo(LoginForm.CurrentUsername);
            editInfo.Show(this);
        }

        private void buttonGroupAdd_Click(object sender, EventArgs e)
        {
            string groupName = textBoxGroupName.Text.Trim();

            if (string.IsNullOrEmpty(groupName))
            {
                MessageBox.Show("Please enter group name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MY_DB db = new MY_DB();

            string query = "INSERT INTO mygroups (name, userid) VALUES (@name, @uid)";
            SqlCommand cmd = new SqlCommand(query, db.getConnection);
            cmd.Parameters.AddWithValue("@name", groupName);
            cmd.Parameters.AddWithValue("@uid", LoginForm.CurrentUserID);

            try
            {
                db.openConnection();
                int result = cmd.ExecuteNonQuery();
                db.closeConnection();

                if (result > 0)
                {
                    MessageBox.Show("Group created successfully!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Can't create group", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                db.closeConnection();
                MessageBox.Show("Error while create group: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            RefreshAllGroupComboboxes();
            ClearAllTextboxes();
        }

        private void buttonGroupEdit_Click(object sender, EventArgs e)
        {
            if (comboBoxGroupEdit.SelectedItem == null || string.IsNullOrWhiteSpace(textBoxNewName.Text))
            {
                MessageBox.Show("Please choose a group and input new name.");
                return;
            }

            string newName = textBoxNewName.Text.Trim();
            int groupId = Convert.ToInt32(comboBoxGroupEdit.SelectedValue); // ID nhóm

            MY_DB db = new MY_DB();
            string query = "UPDATE mygroups SET name = @name WHERE id = @id";

            SqlCommand cmd = new SqlCommand(query, db.getConnection);
            cmd.Parameters.AddWithValue("@name", newName);
            cmd.Parameters.AddWithValue("@id", groupId);

            try
            {
                db.openConnection();
                if (cmd.ExecuteNonQuery() > 0)
                    MessageBox.Show("Group name changed successfully");
                else
                    MessageBox.Show("Group name not available");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }

            RefreshAllGroupComboboxes();
            ClearAllTextboxes();
        }

        private void buttonGroupRemove_Click(object sender, EventArgs e)
        {
            if (comboBoxGroupRemove.SelectedItem == null)
            {
                MessageBox.Show("Please choose a group");
                return;
            }

            int groupId = Convert.ToInt32(comboBoxGroupRemove.SelectedValue);

            MY_DB db = new MY_DB();
            string query = "DELETE FROM mygroups WHERE id = @id";

            SqlCommand cmd = new SqlCommand(query, db.getConnection);
            cmd.Parameters.AddWithValue("@id", groupId);

            try
            {
                db.openConnection();
                if (cmd.ExecuteNonQuery() > 0)
                    MessageBox.Show("Group deleted successfully");
                else
                    MessageBox.Show("Group not available");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }

            RefreshAllGroupComboboxes();
            ClearAllTextboxes();
        }
    }
}
