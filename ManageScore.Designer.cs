namespace QLSV
{
    partial class ManageScore
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewStudentScore = new DataGridView();
            comboBoxCourse = new ComboBox();
            buttonRemove = new Button();
            buttonAdd = new Button();
            textBoxDescription = new TextBox();
            textBoxStudentID = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            buttonAverage = new Button();
            buttonShowStudent = new Button();
            buttonShowScore = new Button();
            textBoxScore = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudentScore).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewStudentScore
            // 
            dataGridViewStudentScore.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStudentScore.Location = new Point(417, 82);
            dataGridViewStudentScore.Name = "dataGridViewStudentScore";
            dataGridViewStudentScore.Size = new Size(371, 400);
            dataGridViewStudentScore.TabIndex = 43;
            dataGridViewStudentScore.CellClick += dataGridViewStudentScore_CellClick;
            // 
            // comboBoxCourse
            // 
            comboBoxCourse.FormattingEnabled = true;
            comboBoxCourse.Location = new Point(140, 82);
            comboBoxCourse.Name = "comboBoxCourse";
            comboBoxCourse.Size = new Size(257, 23);
            comboBoxCourse.TabIndex = 42;
            // 
            // buttonRemove
            // 
            buttonRemove.BackColor = Color.LightCoral;
            buttonRemove.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRemove.Location = new Point(292, 363);
            buttonRemove.Name = "buttonRemove";
            buttonRemove.Size = new Size(105, 46);
            buttonRemove.TabIndex = 40;
            buttonRemove.Text = "Remove";
            buttonRemove.UseVisualStyleBackColor = false;
            buttonRemove.Click += buttonRemove_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = Color.LightGreen;
            buttonAdd.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAdd.Location = new Point(140, 363);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(105, 46);
            buttonAdd.TabIndex = 39;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // textBoxDescription
            // 
            textBoxDescription.Location = new Point(140, 210);
            textBoxDescription.Multiline = true;
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(257, 133);
            textBoxDescription.TabIndex = 38;
            // 
            // textBoxStudentID
            // 
            textBoxStudentID.Location = new Point(140, 21);
            textBoxStudentID.Name = "textBoxStudentID";
            textBoxStudentID.Size = new Size(257, 23);
            textBoxStudentID.TabIndex = 37;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(23, 214);
            label4.Name = "label4";
            label4.Size = new Size(101, 19);
            label4.TabIndex = 36;
            label4.Text = "Description:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(23, 148);
            label3.Name = "label3";
            label3.Size = new Size(57, 19);
            label3.TabIndex = 35;
            label3.Text = "Score:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(23, 25);
            label2.Name = "label2";
            label2.Size = new Size(93, 19);
            label2.TabIndex = 34;
            label2.Text = "Student ID:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(23, 86);
            label1.Name = "label1";
            label1.Size = new Size(68, 19);
            label1.TabIndex = 33;
            label1.Text = "Course:";
            // 
            // buttonAverage
            // 
            buttonAverage.BackColor = Color.SlateBlue;
            buttonAverage.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAverage.Location = new Point(140, 428);
            buttonAverage.Name = "buttonAverage";
            buttonAverage.Size = new Size(257, 54);
            buttonAverage.TabIndex = 44;
            buttonAverage.Text = "Average Score by Course";
            buttonAverage.UseVisualStyleBackColor = false;
            buttonAverage.Click += buttonAverage_Click;
            // 
            // buttonShowStudent
            // 
            buttonShowStudent.BackColor = Color.SkyBlue;
            buttonShowStudent.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonShowStudent.Location = new Point(417, 21);
            buttonShowStudent.Name = "buttonShowStudent";
            buttonShowStudent.Size = new Size(173, 46);
            buttonShowStudent.TabIndex = 45;
            buttonShowStudent.Text = "Show Student";
            buttonShowStudent.UseVisualStyleBackColor = false;
            buttonShowStudent.Click += buttonShowStudent_Click;
            // 
            // buttonShowScore
            // 
            buttonShowScore.BackColor = Color.SkyBlue;
            buttonShowScore.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonShowScore.Location = new Point(615, 21);
            buttonShowScore.Name = "buttonShowScore";
            buttonShowScore.Size = new Size(173, 46);
            buttonShowScore.TabIndex = 46;
            buttonShowScore.Text = "Show Score";
            buttonShowScore.UseVisualStyleBackColor = false;
            buttonShowScore.Click += buttonShowScore_Click;
            // 
            // textBoxScore
            // 
            textBoxScore.Location = new Point(140, 144);
            textBoxScore.Name = "textBoxScore";
            textBoxScore.Size = new Size(137, 23);
            textBoxScore.TabIndex = 47;
            // 
            // ManageScore
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 503);
            Controls.Add(textBoxScore);
            Controls.Add(buttonShowScore);
            Controls.Add(buttonShowStudent);
            Controls.Add(buttonAverage);
            Controls.Add(dataGridViewStudentScore);
            Controls.Add(comboBoxCourse);
            Controls.Add(buttonRemove);
            Controls.Add(buttonAdd);
            Controls.Add(textBoxDescription);
            Controls.Add(textBoxStudentID);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ManageScore";
            Text = "ManageScore";
            Load += ManageScore_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudentScore).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewStudentScore;
        private ComboBox comboBoxCourse;
        private Button buttonRemove;
        private Button buttonAdd;
        private TextBox textBoxDescription;
        private TextBox textBoxStudentID;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button buttonAverage;
        private Button buttonShowStudent;
        private Button buttonShowScore;
        private TextBox textBoxScore;
    }
}