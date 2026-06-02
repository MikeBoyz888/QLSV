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
    public partial class AddScore : Form
    {
        public AddScore()
        {
            InitializeComponent();
        }

        COURSE course = new COURSE();
        SCORE score = new SCORE();
        STUDENT student = new STUDENT(); // Class-level student object

        private void AddScoreForm_Load(object sender, EventArgs e)
        {
            comboBoxCourse.DataSource = course.getAllCourses();
            comboBoxCourse.DisplayMember = "label";
            comboBoxCourse.ValueMember = "id";

            STUDENT student = new STUDENT();
            SqlCommand command = new SqlCommand("SELECT id, fname, lname FROM student");
            dataGridViewStudent.DataSource = student.getStudents(command);
        }

        private void dataGridViewStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBoxStudentID.Text = dataGridViewStudent.Rows[e.RowIndex].Cells["id"].Value.ToString();
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int studentId = Convert.ToInt32(textBoxStudentID.Text);
                int courseId = Convert.ToInt32(comboBoxCourse.SelectedValue);
                float studentScore = (float)numericUpDownScore.Value;
                string description = textBoxDescription.Text;

                // 1. Check if student ID exists
                if (!student.checkID(studentId))
                {
                    MessageBox.Show("Mã sinh viên không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. Check if score already exists
                if (score.studentScoreExists(studentId, courseId))
                {
                    MessageBox.Show("Sinh viên này đã có điểm môn học này rồi!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 3. Insert score if no errors
                if (score.insertScore(studentId, courseId, studentScore, description))
                {
                    MessageBox.Show("Thêm điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Lỗi khi thêm điểm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}