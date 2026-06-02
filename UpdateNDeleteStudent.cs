using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QLSV
{
    public partial class UpdateNDeleteStudent : Form
    {
        public UpdateNDeleteStudent()
        {
            InitializeComponent();
            if (comboBoxSearchType.Items.Count > 0)
            {
                comboBoxSearchType.SelectedIndex = 0;
            }
        }

        private void buttonFind_Click(object sender, EventArgs e)
        {
            // Lấy kiểu tìm kiếm
            string searchType = comboBoxSearchType.SelectedItem.ToString();
            string query = "";
            SqlCommand command = new SqlCommand();

            if (searchType == "ID")
            {
                if (!int.TryParse(textBoxID.Text, out int id))
                {
                    MessageBox.Show("ID phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                query = "SELECT student_id, fname, lname, bdate, gender, phone, address, picture FROM student WHERE id = @value";
                command.Parameters.Add("@value", SqlDbType.Int).Value = id;
            }
            else if (searchType == "Phone")
            {
                query = "SELECT student_id, fname, lname, bdate, gender, phone, address, picture FROM student WHERE phone = @value";
                command.Parameters.Add("@value", SqlDbType.VarChar).Value = textBoxPhone.Text.Trim();
            }
            else if (searchType == "Name")
            {
                query = "SELECT student_id, fname, lname, bdate, gender, phone, address, picture " +
                        "FROM student WHERE CONCAT(fname, ' ', lname) LIKE @value";
                command.Parameters.Add("@value", SqlDbType.VarChar).Value = "%" + textBoxFName.Text.Trim() + " " + textBoxLName.Text.Trim() + "%";
            }

            command.CommandText = query;
            DataTable table = new STUDENT().getStudents(command);

            if (table.Rows.Count > 0)
            {
                textBoxFName.Text = table.Rows[0]["fname"].ToString();
                textBoxLName.Text = table.Rows[0]["lname"].ToString();
                dateTimePicker1.Value = (DateTime)table.Rows[0]["bdate"];
                if (table.Rows[0]["gender"].ToString().Trim() == "Female")
                {
                    checkBoxFemale.Checked = true;
                }
                else
                {
                    checkBoxMale.Checked = true;
                }
                textBoxPhone.Text = table.Rows[0]["phone"].ToString();
                textBoxAddress.Text = table.Rows[0]["address"].ToString();

                byte[] pic = (byte[])table.Rows[0]["picture"];
                MemoryStream picture = new MemoryStream(pic);
                pictureBoxStudentImg.Image = Image.FromStream(picture);
            }

            else
            {
                MessageBox.Show("No student found", "Find Student", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void buttonUploadImg_Click(object sender, EventArgs e)
        {
            OpenFileDialog opf = new OpenFileDialog();
            opf.Filter = "Select Image(*.jpg;*.png;*.gif)|*.jpg;*.png;*.gif";
            if ((opf.ShowDialog() == DialogResult.OK))
            {
                pictureBoxStudentImg.Image = Image.FromFile(opf.FileName);
            }
        }
        private void textBoxID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(textBoxID.Text, out id))
            {
                MessageBox.Show("ID not valid", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string fname = textBoxFName.Text.Trim();
            string lname = textBoxLName.Text.Trim();
            DateTime bdate = dateTimePicker1.Value;
            string gender = checkBoxFemale.Checked ? "Female" : "Male";
            string phone = textBoxPhone.Text.Trim();
            string address = textBoxAddress.Text.Trim();

            // Kiểm tra ảnh
            byte[] pic = null;
            if (pictureBoxStudentImg.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    pictureBoxStudentImg.Image.Save(ms, pictureBoxStudentImg.Image.RawFormat);
                    pic = ms.ToArray();
                }
            }

            // Gọi phương thức cập nhật từ lớp STUDENT
            STUDENT student = new STUDENT();
            bool isUpdated = student.updateStudent(id, fname, lname, bdate, gender, phone, address, pic);

            if (isUpdated)
            {
                MessageBox.Show("Update successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Update Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(textBoxID.Text, out id))
            {
                MessageBox.Show("ID not valid", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Hiển thị hộp thoại xác nhận trước khi xóa
            DialogResult confirm = MessageBox.Show("Do you confirm to DELETE this student?", "Confirmination", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            // Kiểm tra sinh viên có tồn tại không
            STUDENT student = new STUDENT();
            if (!student.exists(id))
            {
                MessageBox.Show("Student not exist!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu tồn tại, tiến hành xóa
            bool isDeleted = student.deleteStudent(id);
            if (isDeleted)
            {
                MessageBox.Show("Delete Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Xóa dữ liệu trên form
                textBoxID.Clear();
                textBoxFName.Clear();
                textBoxLName.Clear();
                textBoxPhone.Clear();
                textBoxAddress.Clear();
                checkBoxMale.Checked = false;
                checkBoxFemale.Checked = false;
                pictureBoxStudentImg.Image = null;
            }
            else
            {
                MessageBox.Show("Error while delete!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
