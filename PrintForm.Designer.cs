namespace QLSV
{
    partial class PrintForm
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
            dataGridViewStudent = new DataGridView();
            groupBox1 = new GroupBox();
            buttonCheck = new Button();
            groupBox2 = new GroupBox();
            dateTimePickerAnd = new DateTimePicker();
            label3 = new Label();
            dateTimePickerBetween = new DateTimePicker();
            label2 = new Label();
            radioButtonNo = new RadioButton();
            radioButtonYes = new RadioButton();
            label1 = new Label();
            radioButtonFemale = new RadioButton();
            radioButtonMale = new RadioButton();
            radioButtonAll = new RadioButton();
            buttonSaveTextFile = new Button();
            buttonToPrinter = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudent).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewStudent
            // 
            dataGridViewStudent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStudent.Location = new Point(10, 106);
            dataGridViewStudent.Margin = new Padding(3, 2, 3, 2);
            dataGridViewStudent.Name = "dataGridViewStudent";
            dataGridViewStudent.RowHeadersWidth = 51;
            dataGridViewStudent.Size = new Size(996, 333);
            dataGridViewStudent.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonCheck);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(radioButtonFemale);
            groupBox1.Controls.Add(radioButtonMale);
            groupBox1.Controls.Add(radioButtonAll);
            groupBox1.Location = new Point(10, 1);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(996, 94);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // buttonCheck
            // 
            buttonCheck.BackColor = Color.IndianRed;
            buttonCheck.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCheck.ForeColor = SystemColors.ButtonHighlight;
            buttonCheck.Location = new Point(753, 27);
            buttonCheck.Margin = new Padding(3, 2, 3, 2);
            buttonCheck.Name = "buttonCheck";
            buttonCheck.Size = new Size(116, 43);
            buttonCheck.TabIndex = 4;
            buttonCheck.Text = "Check";
            buttonCheck.UseVisualStyleBackColor = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dateTimePickerAnd);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(dateTimePickerBetween);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(radioButtonNo);
            groupBox2.Controls.Add(radioButtonYes);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(309, 8);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(399, 81);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            // 
            // dateTimePickerAnd
            // 
            dateTimePickerAnd.Location = new Point(291, 42);
            dateTimePickerAnd.Margin = new Padding(3, 2, 3, 2);
            dateTimePickerAnd.Name = "dateTimePickerAnd";
            dateTimePickerAnd.Size = new Size(94, 23);
            dateTimePickerAnd.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(248, 44);
            label3.Name = "label3";
            label3.Size = new Size(36, 19);
            label3.TabIndex = 5;
            label3.Text = "And";
            // 
            // dateTimePickerBetween
            // 
            dateTimePickerBetween.Location = new Point(150, 42);
            dateTimePickerBetween.Margin = new Padding(3, 2, 3, 2);
            dateTimePickerBetween.Name = "dateTimePickerBetween";
            dateTimePickerBetween.Size = new Size(94, 23);
            dateTimePickerBetween.TabIndex = 4;
            dateTimePickerBetween.Value = new DateTime(2025, 3, 25, 0, 0, 0, 0);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(5, 46);
            label2.Name = "label2";
            label2.Size = new Size(136, 19);
            label2.TabIndex = 3;
            label2.Text = "Birthdate Between:";
            // 
            // radioButtonNo
            // 
            radioButtonNo.AutoSize = true;
            radioButtonNo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            radioButtonNo.ForeColor = SystemColors.ButtonHighlight;
            radioButtonNo.Location = new Point(219, 17);
            radioButtonNo.Margin = new Padding(3, 2, 3, 2);
            radioButtonNo.Name = "radioButtonNo";
            radioButtonNo.Size = new Size(49, 23);
            radioButtonNo.TabIndex = 2;
            radioButtonNo.TabStop = true;
            radioButtonNo.Text = "NO";
            radioButtonNo.UseVisualStyleBackColor = true;
            // 
            // radioButtonYes
            // 
            radioButtonYes.AutoSize = true;
            radioButtonYes.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            radioButtonYes.ForeColor = SystemColors.ButtonHighlight;
            radioButtonYes.Location = new Point(150, 17);
            radioButtonYes.Margin = new Padding(3, 2, 3, 2);
            radioButtonYes.Name = "radioButtonYes";
            radioButtonYes.Size = new Size(51, 23);
            radioButtonYes.TabIndex = 1;
            radioButtonYes.TabStop = true;
            radioButtonYes.Text = "YES";
            radioButtonYes.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(5, 19);
            label1.Name = "label1";
            label1.Size = new Size(120, 19);
            label1.TabIndex = 0;
            label1.Text = "Use Date Range?";
            // 
            // radioButtonFemale
            // 
            radioButtonFemale.AutoSize = true;
            radioButtonFemale.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            radioButtonFemale.ForeColor = SystemColors.ButtonHighlight;
            radioButtonFemale.Location = new Point(200, 40);
            radioButtonFemale.Margin = new Padding(3, 2, 3, 2);
            radioButtonFemale.Name = "radioButtonFemale";
            radioButtonFemale.Size = new Size(75, 23);
            radioButtonFemale.TabIndex = 2;
            radioButtonFemale.TabStop = true;
            radioButtonFemale.Text = "Female";
            radioButtonFemale.UseVisualStyleBackColor = true;
            // 
            // radioButtonMale
            // 
            radioButtonMale.AutoSize = true;
            radioButtonMale.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            radioButtonMale.ForeColor = SystemColors.ButtonHighlight;
            radioButtonMale.Location = new Point(109, 40);
            radioButtonMale.Margin = new Padding(3, 2, 3, 2);
            radioButtonMale.Name = "radioButtonMale";
            radioButtonMale.Size = new Size(60, 23);
            radioButtonMale.TabIndex = 1;
            radioButtonMale.TabStop = true;
            radioButtonMale.Text = "Male";
            radioButtonMale.UseVisualStyleBackColor = true;
            // 
            // radioButtonAll
            // 
            radioButtonAll.AutoSize = true;
            radioButtonAll.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            radioButtonAll.ForeColor = SystemColors.ButtonHighlight;
            radioButtonAll.Location = new Point(39, 40);
            radioButtonAll.Margin = new Padding(3, 2, 3, 2);
            radioButtonAll.Name = "radioButtonAll";
            radioButtonAll.Size = new Size(45, 23);
            radioButtonAll.TabIndex = 0;
            radioButtonAll.TabStop = true;
            radioButtonAll.Text = "All";
            radioButtonAll.UseVisualStyleBackColor = true;
            // 
            // buttonSaveTextFile
            // 
            buttonSaveTextFile.BackColor = SystemColors.Highlight;
            buttonSaveTextFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonSaveTextFile.ForeColor = SystemColors.ButtonHighlight;
            buttonSaveTextFile.Location = new Point(286, 454);
            buttonSaveTextFile.Margin = new Padding(3, 2, 3, 2);
            buttonSaveTextFile.Name = "buttonSaveTextFile";
            buttonSaveTextFile.Size = new Size(183, 44);
            buttonSaveTextFile.TabIndex = 2;
            buttonSaveTextFile.Text = "Save to Text File";
            buttonSaveTextFile.UseVisualStyleBackColor = false;
            buttonSaveTextFile.Click += buttonSaveTextFile_Click;
            // 
            // buttonToPrinter
            // 
            buttonToPrinter.BackColor = SystemColors.ActiveCaption;
            buttonToPrinter.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonToPrinter.ForeColor = SystemColors.ButtonHighlight;
            buttonToPrinter.Location = new Point(568, 454);
            buttonToPrinter.Margin = new Padding(3, 2, 3, 2);
            buttonToPrinter.Name = "buttonToPrinter";
            buttonToPrinter.Size = new Size(183, 44);
            buttonToPrinter.TabIndex = 3;
            buttonToPrinter.Text = "To Printer";
            buttonToPrinter.UseVisualStyleBackColor = false;
            // 
            // PrintForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(1017, 506);
            Controls.Add(buttonToPrinter);
            Controls.Add(buttonSaveTextFile);
            Controls.Add(groupBox1);
            Controls.Add(dataGridViewStudent);
            Margin = new Padding(3, 2, 3, 2);
            Name = "PrintForm";
            Text = "PrintForm";
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudent).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewStudent;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radioButtonFemale;
        private System.Windows.Forms.RadioButton radioButtonMale;
        private System.Windows.Forms.RadioButton radioButtonAll;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimePickerBetween;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton radioButtonNo;
        private System.Windows.Forms.RadioButton radioButtonYes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonCheck;
        private System.Windows.Forms.DateTimePicker dateTimePickerAnd;
        private System.Windows.Forms.Button buttonSaveTextFile;
        private System.Windows.Forms.Button buttonToPrinter;
    }
}