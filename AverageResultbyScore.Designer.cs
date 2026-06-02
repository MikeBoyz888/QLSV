namespace QLSV
{
    partial class AverageResultbyScore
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
            comboBoxSearchType = new ComboBox();
            textBoxFname = new TextBox();
            label2 = new Label();
            label1 = new Label();
            textBoxStudentID = new TextBox();
            label3 = new Label();
            textBoxLname = new TextBox();
            label4 = new Label();
            buttonSearch = new Button();
            dataGridViewResult = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).BeginInit();
            SuspendLayout();
            // 
            // comboBoxSearchType
            // 
            comboBoxSearchType.FormattingEnabled = true;
            comboBoxSearchType.Items.AddRange(new object[] { "ID", "Name" });
            comboBoxSearchType.Location = new Point(200, 202);
            comboBoxSearchType.Name = "comboBoxSearchType";
            comboBoxSearchType.Size = new Size(234, 23);
            comboBoxSearchType.TabIndex = 25;
            // 
            // textBoxFname
            // 
            textBoxFname.Location = new Point(200, 82);
            textBoxFname.Name = "textBoxFname";
            textBoxFname.Size = new Size(154, 23);
            textBoxFname.TabIndex = 24;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 86);
            label2.Name = "label2";
            label2.Size = new Size(96, 19);
            label2.TabIndex = 23;
            label2.Text = "First Name:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 206);
            label1.Name = "label1";
            label1.Size = new Size(157, 19);
            label1.TabIndex = 22;
            label1.Text = "Search by ID, Name";
            // 
            // textBoxStudentID
            // 
            textBoxStudentID.Location = new Point(200, 28);
            textBoxStudentID.Name = "textBoxStudentID";
            textBoxStudentID.Size = new Size(154, 23);
            textBoxStudentID.TabIndex = 27;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(21, 32);
            label3.Name = "label3";
            label3.Size = new Size(93, 19);
            label3.TabIndex = 26;
            label3.Text = "Student ID:";
            // 
            // textBoxLname
            // 
            textBoxLname.Location = new Point(200, 141);
            textBoxLname.Name = "textBoxLname";
            textBoxLname.Size = new Size(154, 23);
            textBoxLname.TabIndex = 29;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 145);
            label4.Name = "label4";
            label4.Size = new Size(95, 19);
            label4.TabIndex = 28;
            label4.Text = "Last Name:";
            // 
            // buttonSearch
            // 
            buttonSearch.BackColor = Color.MediumTurquoise;
            buttonSearch.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSearch.Location = new Point(200, 263);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(105, 46);
            buttonSearch.TabIndex = 30;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = false;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // dataGridViewResult
            // 
            dataGridViewResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult.Location = new Point(447, 12);
            dataGridViewResult.Name = "dataGridViewResult";
            dataGridViewResult.Size = new Size(381, 426);
            dataGridViewResult.TabIndex = 31;
            // 
            // AverageResultbyScore
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(840, 450);
            Controls.Add(dataGridViewResult);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxLname);
            Controls.Add(label4);
            Controls.Add(textBoxStudentID);
            Controls.Add(label3);
            Controls.Add(comboBoxSearchType);
            Controls.Add(textBoxFname);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AverageResultbyScore";
            Text = "AverageResultbyScore";
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxSearchType;
        private TextBox textBoxFname;
        private Label label2;
        private Label label1;
        private TextBox textBoxStudentID;
        private Label label3;
        private TextBox textBoxLname;
        private Label label4;
        private Button buttonSearch;
        private DataGridView dataGridViewResult;
    }
}