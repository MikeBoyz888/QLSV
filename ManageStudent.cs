using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QLSV
{
    public partial class ManageStudent : Form
    {
        public ManageStudent()
        {
            InitializeComponent();
            LoadStudentList();

        }
        STUDENT student = new STUDENT();

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            STUDENT student = new STUDENT();
            int id = Convert.ToInt32(textBoxID.Text);
            string fname = textBoxFName.Text;
            string lname = textBoxLName.Text;
            DateTime bdate = dateTimePicker1.Value;
            string phone = textBoxPhone.Text;
            string addr = textBoxAddress.Text;
            string gender = "Male";

            if (radioButtonFemale.Checked)
            {
                gender = "Female";
            }

            MemoryStream pic = new MemoryStream();
            int born_year = dateTimePicker1.Value.Year;
            int this_year = DateTime.Now.Year;

            if ((this_year - born_year) < 10 || ((this_year - born_year) > 100))
            {
                MessageBox.Show("The Student Age Must Be Between 10 and 100 year", "Invalid Birth Date", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (verif())
            {
                pictureBoxStudentImage.Image.Save(pic, pictureBoxStudentImage.Image.RawFormat);

                if (student.insertStudent(id, fname, lname, bdate, gender, phone, addr, pic))
                {
                    MessageBox.Show("New Student Added", "Add Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error", "Add Student", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Empty Fields", "Add Student", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        bool verif()
        {
            if ((textBoxFName.Text.Trim() == "")
                || (textBoxLName.Text.Trim() == "")
                || (textBoxAddress.Text.Trim() == "")
                || (textBoxPhone.Text.Trim() == "")
                || (pictureBoxStudentImage.Image == null))
            {
                return false;
            }
            else
            {
                return true;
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
            string gender = radioButtonFemale.Checked ? "Female" : "Male";
            string phone = textBoxPhone.Text.Trim();
            string address = textBoxAddress.Text.Trim();

            // Kiểm tra ảnh
            byte[] pic = null;
            if (pictureBoxStudentImage.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    pictureBoxStudentImage.Image.Save(ms, pictureBoxStudentImage.Image.RawFormat);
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

        private void buttonRemove_Click(object sender, EventArgs e)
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
                radioButtonMale.Checked = false;
                radioButtonFemale.Checked = false;
                pictureBoxStudentImage.Image = null;
            }
            else
            {
                MessageBox.Show("Error while delete!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            dataGridViewStudent.DataSource = null;
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string searchQuery = textBoxSearch.Text;
            LoadStudentList(searchQuery);
        }
        private void LoadStudentList(string searchQuery = "")
        {
            SqlCommand command;
            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                command = new SqlCommand("SELECT * FROM student");
            }
            else
            {
                string query = "SELECT * FROM student WHERE " +
                               "REPLACE(CONCAT(fname, ' ', lname, ' ', address), ' ', '') LIKE @search";
                command = new SqlCommand(query);
                command.Parameters.AddWithValue("@search", "%" + searchQuery.Replace(" ", "") + "%");
            }
            dataGridViewStudent.RowTemplate.Height = 80;
            dataGridViewStudent.DataSource = student.getStudents(command);
            dataGridViewStudent.ReadOnly = true;

            DataGridViewImageColumn picCol = (DataGridViewImageColumn)dataGridViewStudent.Columns["picture"];
            picCol.ImageLayout = DataGridViewImageCellLayout.Stretch;

            dataGridViewStudent.AllowUserToAddRows = false;
            dataGridViewStudent.Columns["id"].HeaderText = "Mã SV";
            dataGridViewStudent.Columns["fname"].HeaderText = "Họ";
            dataGridViewStudent.Columns["lname"].HeaderText = "Tên";
            dataGridViewStudent.Columns["bdate"].HeaderText = "Ngày Sinh";
            dataGridViewStudent.Columns["gender"].HeaderText = "Giới Tính";
            dataGridViewStudent.Columns["phone"].HeaderText = "Số Điện Thoại";
            dataGridViewStudent.Columns["address"].HeaderText = "Địa Chỉ";
            dataGridViewStudent.Columns["picture"].HeaderText = "Hình Ảnh";

            dataGridViewStudent.DefaultCellStyle.ForeColor = Color.Black;

            labelTotalStudent.Text = "Total Students: " + dataGridViewStudent.Rows.Count;
        }

        private void buttonUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog opf = new OpenFileDialog();
            opf.Filter = "Select Image(*.jpg;*.png;*.gif)|*.jpg;*.png;*.gif";
            if (opf.ShowDialog() == DialogResult.OK)
            {
                pictureBoxStudentImage.Image = Image.FromFile(opf.FileName);
            }
        }

        private void buttonDownload_Click(object sender, EventArgs e)
        {
            SaveFileDialog svf = new SaveFileDialog();
            svf.FileName = "student_" + textBoxID.Text;

            // Kiểm tra nếu PictureBox không có ảnh
            if (pictureBoxStudentImage.Image == null)
            {
                MessageBox.Show("No Image In The PictureBox");
            }
            else
            {
                // Hiển thị hộp thoại lưu file
                if (svf.ShowDialog() == DialogResult.OK)
                {
                    // Lưu ảnh với định dạng JPEG
                    pictureBoxStudentImage.Image.Save(svf.FileName + ".jpeg", System.Drawing.Imaging.ImageFormat.Jpeg);
                }
            }
        }

        private void dataGridViewStudent_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Application.OpenForms["ManageStudent"] is ManageStudent manageStudent)
            {
                manageStudent.BringToFront(); // kiểm tra nếu form đã mở, đưa form lên trước nếu đã mở
            }
            else
            {
                manageStudent = new ManageStudent();
            }
            manageStudent.textBoxID.Text = dataGridViewStudent.CurrentRow.Cells[0].Value.ToString();
            manageStudent.textBoxFName.Text = dataGridViewStudent.CurrentRow.Cells[1].Value.ToString();
            manageStudent.textBoxLName.Text = dataGridViewStudent.CurrentRow.Cells[2].Value.ToString();
            manageStudent.dateTimePicker1.Value = (DateTime)dataGridViewStudent.CurrentRow.Cells[3].Value;

            if ((dataGridViewStudent.CurrentRow.Cells[4].Value.ToString().Trim() == "Female"))
            {
                manageStudent.radioButtonFemale.Checked = true;
            }
            else
            {
                manageStudent.radioButtonMale.Checked = true;
            }
            manageStudent.textBoxPhone.Text = dataGridViewStudent.CurrentRow.Cells[5].Value.ToString();
            manageStudent.textBoxAddress.Text = dataGridViewStudent.CurrentRow.Cells[6].Value.ToString();

            byte[] pic;
            pic = (byte[])dataGridViewStudent.CurrentRow.Cells[8].Value;
            MemoryStream picture = new MemoryStream(pic);
            manageStudent.pictureBoxStudentImage.Image = Image.FromStream(picture);
        }
    }
}
