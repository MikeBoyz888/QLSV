namespace QLSV
{
    partial class ManageCourse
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
            numericUpDownPeriod = new NumericUpDown();
            buttonRemove = new Button();
            buttonEdit = new Button();
            textBoxDescription = new TextBox();
            textBoxLabel = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            listBoxCourse = new ListBox();
            buttonAdd = new Button();
            buttonFirst = new Button();
            buttonNext = new Button();
            buttonPrevious = new Button();
            buttonLast = new Button();
            labelTotalCourses = new Label();
            textBoxCourseID = new TextBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPeriod).BeginInit();
            SuspendLayout();
            // 
            // numericUpDownPeriod
            // 
            numericUpDownPeriod.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numericUpDownPeriod.Location = new Point(142, 104);
            numericUpDownPeriod.Name = "numericUpDownPeriod";
            numericUpDownPeriod.Size = new Size(120, 27);
            numericUpDownPeriod.TabIndex = 30;
            // 
            // buttonRemove
            // 
            buttonRemove.BackColor = Color.LightCoral;
            buttonRemove.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRemove.Location = new Point(304, 380);
            buttonRemove.Name = "buttonRemove";
            buttonRemove.Size = new Size(105, 46);
            buttonRemove.TabIndex = 29;
            buttonRemove.Text = "Remove";
            buttonRemove.UseVisualStyleBackColor = false;
            buttonRemove.Click += buttonRemove_Click;
            // 
            // buttonEdit
            // 
            buttonEdit.BackColor = Color.MediumTurquoise;
            buttonEdit.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEdit.Location = new Point(173, 380);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(105, 46);
            buttonEdit.TabIndex = 28;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = false;
            buttonEdit.Click += buttonEdit_Click;
            // 
            // textBoxDescription
            // 
            textBoxDescription.Location = new Point(142, 151);
            textBoxDescription.Multiline = true;
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(257, 133);
            textBoxDescription.TabIndex = 27;
            // 
            // textBoxLabel
            // 
            textBoxLabel.Location = new Point(142, 61);
            textBoxLabel.Name = "textBoxLabel";
            textBoxLabel.Size = new Size(257, 23);
            textBoxLabel.TabIndex = 26;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(25, 155);
            label4.Name = "label4";
            label4.Size = new Size(101, 19);
            label4.TabIndex = 25;
            label4.Text = "Description:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(25, 108);
            label3.Name = "label3";
            label3.Size = new Size(63, 19);
            label3.TabIndex = 24;
            label3.Text = "Period:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(25, 65);
            label2.Name = "label2";
            label2.Size = new Size(54, 19);
            label2.TabIndex = 23;
            label2.Text = "Label:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 25);
            label1.Name = "label1";
            label1.Size = new Size(89, 19);
            label1.TabIndex = 22;
            label1.Text = "Course ID:";
            // 
            // listBoxCourse
            // 
            listBoxCourse.FormattingEnabled = true;
            listBoxCourse.Location = new Point(442, 21);
            listBoxCourse.Name = "listBoxCourse";
            listBoxCourse.Size = new Size(323, 319);
            listBoxCourse.TabIndex = 32;
            listBoxCourse.SelectedIndexChanged += listBoxCourse_SelectedIndexChanged;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = Color.SandyBrown;
            buttonAdd.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAdd.Location = new Point(38, 380);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(105, 46);
            buttonAdd.TabIndex = 33;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonFirst
            // 
            buttonFirst.BackColor = Color.DodgerBlue;
            buttonFirst.Font = new Font("Helvetica Neue", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonFirst.Location = new Point(57, 303);
            buttonFirst.Name = "buttonFirst";
            buttonFirst.Size = new Size(87, 37);
            buttonFirst.TabIndex = 37;
            buttonFirst.Text = "First";
            buttonFirst.UseVisualStyleBackColor = false;
            buttonFirst.Click += buttonFirst_Click;
            // 
            // buttonNext
            // 
            buttonNext.BackColor = Color.DodgerBlue;
            buttonNext.Font = new Font("Helvetica Neue", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonNext.Location = new Point(150, 303);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(87, 37);
            buttonNext.TabIndex = 38;
            buttonNext.Text = "Next";
            buttonNext.UseVisualStyleBackColor = false;
            buttonNext.Click += buttonNext_Click;
            // 
            // buttonPrevious
            // 
            buttonPrevious.BackColor = Color.DodgerBlue;
            buttonPrevious.Font = new Font("Helvetica Neue", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonPrevious.Location = new Point(243, 303);
            buttonPrevious.Name = "buttonPrevious";
            buttonPrevious.Size = new Size(87, 37);
            buttonPrevious.TabIndex = 39;
            buttonPrevious.Text = "Previous";
            buttonPrevious.UseVisualStyleBackColor = false;
            buttonPrevious.Click += buttonPrevious_Click;
            // 
            // buttonLast
            // 
            buttonLast.BackColor = Color.DodgerBlue;
            buttonLast.Font = new Font("Helvetica Neue", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLast.Location = new Point(336, 303);
            buttonLast.Name = "buttonLast";
            buttonLast.Size = new Size(87, 37);
            buttonLast.TabIndex = 40;
            buttonLast.Text = "Last";
            buttonLast.UseVisualStyleBackColor = false;
            buttonLast.Click += buttonLast_Click;
            // 
            // labelTotalCourses
            // 
            labelTotalCourses.BackColor = Color.Teal;
            labelTotalCourses.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalCourses.ForeColor = SystemColors.ButtonHighlight;
            labelTotalCourses.Location = new Point(442, 343);
            labelTotalCourses.Name = "labelTotalCourses";
            labelTotalCourses.Size = new Size(323, 40);
            labelTotalCourses.TabIndex = 41;
            labelTotalCourses.Text = "Total Courses:";
            labelTotalCourses.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBoxCourseID
            // 
            textBoxCourseID.Location = new Point(142, 21);
            textBoxCourseID.Name = "textBoxCourseID";
            textBoxCourseID.Size = new Size(257, 23);
            textBoxCourseID.TabIndex = 42;
            // 
            // ManageCourse
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBoxCourseID);
            Controls.Add(labelTotalCourses);
            Controls.Add(buttonLast);
            Controls.Add(buttonPrevious);
            Controls.Add(buttonNext);
            Controls.Add(buttonFirst);
            Controls.Add(buttonAdd);
            Controls.Add(listBoxCourse);
            Controls.Add(numericUpDownPeriod);
            Controls.Add(buttonRemove);
            Controls.Add(buttonEdit);
            Controls.Add(textBoxDescription);
            Controls.Add(textBoxLabel);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ManageCourse";
            Text = "ManageCourse";
            Load += ManageCourseForm_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownPeriod).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private NumericUpDown numericUpDownPeriod;
        private Button buttonRemove;
        private Button buttonEdit;
        private TextBox textBoxDescription;
        private TextBox textBoxLabel;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private ListBox listBoxCourse;
        private Button buttonAdd;
        private Button buttonFirst;
        private Button buttonNext;
        private Button buttonPrevious;
        private Button buttonLast;
        private Label labelTotalCourses;
        private TextBox textBoxCourseID;
    }
}