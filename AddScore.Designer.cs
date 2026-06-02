namespace QLSV
{
    partial class AddScore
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
            comboBoxCourse = new ComboBox();
            numericUpDownScore = new NumericUpDown();
            buttonCancel = new Button();
            buttonAdd = new Button();
            textBoxDescription = new TextBox();
            textBoxStudentID = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dataGridViewStudent = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numericUpDownScore).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudent).BeginInit();
            SuspendLayout();
            // 
            // comboBoxCourse
            // 
            comboBoxCourse.FormattingEnabled = true;
            comboBoxCourse.Location = new Point(136, 12);
            comboBoxCourse.Name = "comboBoxCourse";
            comboBoxCourse.Size = new Size(257, 23);
            comboBoxCourse.TabIndex = 31;
            // 
            // numericUpDownScore
            // 
            numericUpDownScore.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numericUpDownScore.Location = new Point(136, 135);
            numericUpDownScore.Name = "numericUpDownScore";
            numericUpDownScore.Size = new Size(120, 27);
            numericUpDownScore.TabIndex = 30;
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = Color.LightCoral;
            buttonCancel.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancel.Location = new Point(413, 354);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(105, 46);
            buttonCancel.TabIndex = 29;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = Color.LightGreen;
            buttonAdd.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAdd.Location = new Point(136, 354);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(105, 46);
            buttonAdd.TabIndex = 28;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // textBoxDescription
            // 
            textBoxDescription.Location = new Point(136, 201);
            textBoxDescription.Multiline = true;
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(257, 133);
            textBoxDescription.TabIndex = 27;
            // 
            // textBoxStudentID
            // 
            textBoxStudentID.Location = new Point(136, 72);
            textBoxStudentID.Name = "textBoxStudentID";
            textBoxStudentID.Size = new Size(257, 23);
            textBoxStudentID.TabIndex = 26;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(19, 205);
            label4.Name = "label4";
            label4.Size = new Size(101, 19);
            label4.TabIndex = 25;
            label4.Text = "Description:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(19, 139);
            label3.Name = "label3";
            label3.Size = new Size(57, 19);
            label3.TabIndex = 24;
            label3.Text = "Score:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(19, 76);
            label2.Name = "label2";
            label2.Size = new Size(93, 19);
            label2.TabIndex = 23;
            label2.Text = "Student ID:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(19, 16);
            label1.Name = "label1";
            label1.Size = new Size(68, 19);
            label1.TabIndex = 22;
            label1.Text = "Course:";
            // 
            // dataGridViewStudent
            // 
            dataGridViewStudent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStudent.Location = new Point(413, 16);
            dataGridViewStudent.Name = "dataGridViewStudent";
            dataGridViewStudent.Size = new Size(301, 318);
            dataGridViewStudent.TabIndex = 32;
            dataGridViewStudent.CellClick += dataGridViewStudent_CellClick;
            dataGridViewStudent.CellContentClick += dataGridViewStudent_CellClick;
            // 
            // AddScore
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(735, 417);
            Controls.Add(dataGridViewStudent);
            Controls.Add(comboBoxCourse);
            Controls.Add(numericUpDownScore);
            Controls.Add(buttonCancel);
            Controls.Add(buttonAdd);
            Controls.Add(textBoxDescription);
            Controls.Add(textBoxStudentID);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddScore";
            Text = "AddScore";
            Load += AddScoreForm_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownScore).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxCourse;
        private NumericUpDown numericUpDownScore;
        private Button buttonCancel;
        private Button buttonAdd;
        private TextBox textBoxDescription;
        private TextBox textBoxStudentID;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dataGridViewStudent;
    }
}