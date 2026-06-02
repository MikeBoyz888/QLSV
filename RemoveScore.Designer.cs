namespace QLSV
{
    partial class RemoveScore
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
            label2 = new Label();
            label1 = new Label();
            comboBoxStudent = new ComboBox();
            buttonRemove = new Button();
            SuspendLayout();
            // 
            // comboBoxCourse
            // 
            comboBoxCourse.FormattingEnabled = true;
            comboBoxCourse.Location = new Point(148, 31);
            comboBoxCourse.Name = "comboBoxCourse";
            comboBoxCourse.Size = new Size(257, 23);
            comboBoxCourse.TabIndex = 34;
            comboBoxCourse.SelectedIndexChanged += comboBoxCourse_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(31, 95);
            label2.Name = "label2";
            label2.Size = new Size(72, 19);
            label2.TabIndex = 33;
            label2.Text = "Student:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 35);
            label1.Name = "label1";
            label1.Size = new Size(68, 19);
            label1.TabIndex = 32;
            label1.Text = "Course:";
            // 
            // comboBoxStudent
            // 
            comboBoxStudent.FormattingEnabled = true;
            comboBoxStudent.Location = new Point(148, 91);
            comboBoxStudent.Name = "comboBoxStudent";
            comboBoxStudent.Size = new Size(257, 23);
            comboBoxStudent.TabIndex = 35;
            // 
            // buttonRemove
            // 
            buttonRemove.BackColor = Color.Red;
            buttonRemove.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRemove.ForeColor = SystemColors.ButtonHighlight;
            buttonRemove.Location = new Point(148, 138);
            buttonRemove.Name = "buttonRemove";
            buttonRemove.Size = new Size(105, 46);
            buttonRemove.TabIndex = 36;
            buttonRemove.Text = "Remove";
            buttonRemove.UseVisualStyleBackColor = false;
            buttonRemove.Click += buttonRemove_Click;
            // 
            // RemoveScore
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(429, 207);
            Controls.Add(buttonRemove);
            Controls.Add(comboBoxStudent);
            Controls.Add(comboBoxCourse);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "RemoveScore";
            Text = "RemoveScore";
            Load += RemoveScore_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxCourse;
        private Label label2;
        private Label label1;
        private ComboBox comboBoxStudent;
        private Button buttonRemove;
    }
}