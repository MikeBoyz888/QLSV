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
    public partial class ManageScore : Form
    {
        public ManageScore()
        {
            InitializeComponent();
        }
        COURSE course = new COURSE();

        private void ManageScore_Load(object sender, EventArgs e)
        {
            // Tạo đối tượng lớp SCORE

            // Lấy danh sách tất cả các khóa học từ cơ sở dữ liệu
            DataTable dtCourses = course.getAllCourses();

            // Điền dữ liệu vào ComboBox môn học
            comboBoxCourse.DataSource = dtCourses;
            comboBoxCourse.DisplayMember = "label";  // Hiển thị tên môn học
            comboBoxCourse.ValueMember = "id";  // Giá trị môn học (ID)
            comboBoxCourse.SelectedIndex = -1;  // Đặt ComboBox không chọn mặc định
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            int studentId = int.Parse(textBoxStudentID.Text); // Lấy ID sinh viên từ TextBox
            int courseId = int.Parse(comboBoxCourse.SelectedValue.ToString()); // Lấy ID khóa học từ ComboBox
            float score = float.Parse(textBoxScore.Text); // Lấy điểm từ TextBox
            string description = textBoxDescription.Text; // Lấy mô tả từ TextBox

            SCORE scoreObj = new SCORE();
            bool result = scoreObj.insertScore(studentId, courseId, score, description);

            if (result)
            {
                MessageBox.Show("Score added successfully!");
                buttonShowScore_Click(sender, e); // Cập nhật lại bảng điểm
            }
            else
            {
                MessageBox.Show("Failed to add score.");
            }
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            int studentId = int.Parse(textBoxStudentID.Text);
            int courseId = int.Parse(comboBoxCourse.SelectedValue.ToString());

            SCORE scoreObj = new SCORE();
            bool result = scoreObj.deleteScore(studentId, courseId);

            if (result)
            {
                MessageBox.Show("Score removed successfully!");
                buttonShowStudent_Click(sender, e); // Cập nhật lại bảng điểm
            }
            else
            {
                MessageBox.Show("Failed to remove score.");
            }
        }

        private void buttonAverage_Click(object sender, EventArgs e)
        {
            AverageScorebyCourse averageScore = new AverageScorebyCourse();
            averageScore.Show(this);
        }

        private void buttonShowStudent_Click(object sender, EventArgs e)
        {
            // Create an instance of the Student class
            STUDENT studentObj = new STUDENT();

            // Create the SqlCommand object with the query to fetch all students
            SqlCommand command = new SqlCommand("SELECT * FROM student");

            // Pass the SqlCommand object to getStudents()
            DataTable dtStudents = studentObj.getStudents(command);

            // Bind the result to the DataGridView
            dataGridViewStudentScore.DataSource = dtStudents;
        }

        private void buttonShowScore_Click(object sender, EventArgs e)
        {
            // Create an instance of the SCORE class
            SCORE scoreObj = new SCORE();

            // Call getScores() without any arguments
            DataTable dtScores = scoreObj.getScores();  // This method now doesn't take any parameters

            // Bind the result to the DataGridView
            dataGridViewStudentScore.DataSource = dtScores;
        }
        private void dataGridViewStudentScore_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu có dòng được chọn
            if (e.RowIndex >= 0)
            {
                // Lấy Student ID từ DataGridView (Giả sử cột chứa ID là "id")
                int studentId = int.Parse(dataGridViewStudentScore.Rows[e.RowIndex].Cells[0].Value.ToString()); // 0 là chỉ số của cột "Student ID"

                // Gán Student ID vào TextBox
                textBoxStudentID.Text = studentId.ToString();
            }
        }
    }
}
