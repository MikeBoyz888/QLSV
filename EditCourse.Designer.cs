namespace QLSV
{
    partial class EditCourse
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
            buttonCancel = new Button();
            buttonEdit = new Button();
            textBoxDescription = new TextBox();
            textBoxLabel = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            numericUpDownPeriod = new NumericUpDown();
            comboBoxCourseID = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPeriod).BeginInit();
            SuspendLayout();
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = Color.LightCoral;
            buttonCancel.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancel.Location = new Point(276, 369);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(105, 46);
            buttonCancel.TabIndex = 19;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonEdit
            // 
            buttonEdit.BackColor = Color.MediumTurquoise;
            buttonEdit.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEdit.Location = new Point(103, 369);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(105, 46);
            buttonEdit.TabIndex = 18;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = false;
            buttonEdit.Click += buttonEdit_Click;
            // 
            // textBoxDescription
            // 
            textBoxDescription.Location = new Point(162, 216);
            textBoxDescription.Multiline = true;
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(257, 133);
            textBoxDescription.TabIndex = 17;
            // 
            // textBoxLabel
            // 
            textBoxLabel.Location = new Point(162, 87);
            textBoxLabel.Name = "textBoxLabel";
            textBoxLabel.Size = new Size(257, 23);
            textBoxLabel.TabIndex = 15;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(45, 220);
            label4.Name = "label4";
            label4.Size = new Size(101, 19);
            label4.TabIndex = 13;
            label4.Text = "Description:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(45, 154);
            label3.Name = "label3";
            label3.Size = new Size(63, 19);
            label3.TabIndex = 12;
            label3.Text = "Period:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(45, 91);
            label2.Name = "label2";
            label2.Size = new Size(54, 19);
            label2.TabIndex = 11;
            label2.Text = "Label:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(45, 31);
            label1.Name = "label1";
            label1.Size = new Size(89, 19);
            label1.TabIndex = 10;
            label1.Text = "Course ID:";
            // 
            // numericUpDownPeriod
            // 
            numericUpDownPeriod.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numericUpDownPeriod.Location = new Point(162, 150);
            numericUpDownPeriod.Name = "numericUpDownPeriod";
            numericUpDownPeriod.Size = new Size(120, 27);
            numericUpDownPeriod.TabIndex = 20;
            // 
            // comboBoxCourseID
            // 
            comboBoxCourseID.FormattingEnabled = true;
            comboBoxCourseID.Location = new Point(162, 27);
            comboBoxCourseID.Name = "comboBoxCourseID";
            comboBoxCourseID.Size = new Size(257, 23);
            comboBoxCourseID.TabIndex = 21;
            comboBoxCourseID.SelectedIndexChanged += comboBoxCourseID_SelectedIndexChanged;
            // 
            // EditCourse
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 426);
            Controls.Add(comboBoxCourseID);
            Controls.Add(numericUpDownPeriod);
            Controls.Add(buttonCancel);
            Controls.Add(buttonEdit);
            Controls.Add(textBoxDescription);
            Controls.Add(textBoxLabel);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "EditCourse";
            Text = "EditCourse";
            Load += EditCourse_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownPeriod).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCancel;
        private Button buttonEdit;
        private TextBox textBoxDescription;
        private TextBox textBoxLabel;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private NumericUpDown numericUpDownPeriod;
        private ComboBox comboBoxCourseID;
    }
}