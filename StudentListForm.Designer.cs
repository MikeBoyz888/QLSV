namespace QLSV
{
    partial class StudentListForm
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
            RefreshButton = new Button();
            dataGridViewStudent = new DataGridView();
            buttonSaveText = new Button();
            buttonImportStudent = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudent).BeginInit();
            SuspendLayout();
            // 
            // RefreshButton
            // 
            RefreshButton.BackColor = SystemColors.ActiveCaption;
            RefreshButton.ForeColor = SystemColors.ActiveCaptionText;
            RefreshButton.Location = new Point(678, 523);
            RefreshButton.Margin = new Padding(3, 4, 3, 4);
            RefreshButton.Name = "RefreshButton";
            RefreshButton.Size = new Size(162, 61);
            RefreshButton.TabIndex = 1;
            RefreshButton.Text = "Refresh";
            RefreshButton.UseVisualStyleBackColor = false;
            RefreshButton.Click += RefreshButton_Click;
            // 
            // dataGridViewStudent
            // 
            dataGridViewStudent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStudent.Location = new Point(14, 16);
            dataGridViewStudent.Margin = new Padding(3, 4, 3, 4);
            dataGridViewStudent.Name = "dataGridViewStudent";
            dataGridViewStudent.RowHeadersWidth = 51;
            dataGridViewStudent.Size = new Size(1046, 488);
            dataGridViewStudent.TabIndex = 2;
            dataGridViewStudent.CellDoubleClick += StudentDataGrid_CellDoubleClick;
            // 
            // buttonSaveText
            // 
            buttonSaveText.BackColor = Color.MediumSpringGreen;
            buttonSaveText.Location = new Point(453, 523);
            buttonSaveText.Name = "buttonSaveText";
            buttonSaveText.Size = new Size(152, 61);
            buttonSaveText.TabIndex = 3;
            buttonSaveText.Text = "Save To Text";
            buttonSaveText.UseVisualStyleBackColor = false;
            buttonSaveText.Click += buttonSaveText_Click;
            // 
            // buttonImportStudent
            // 
            buttonImportStudent.BackColor = Color.Pink;
            buttonImportStudent.Location = new Point(226, 523);
            buttonImportStudent.Margin = new Padding(3, 4, 3, 4);
            buttonImportStudent.Name = "buttonImportStudent";
            buttonImportStudent.Size = new Size(162, 61);
            buttonImportStudent.TabIndex = 4;
            buttonImportStudent.Text = "Import Student List";
            buttonImportStudent.UseVisualStyleBackColor = false;
            buttonImportStudent.Click += buttonImportStudent_Click;
            // 
            // StudentListForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1073, 600);
            Controls.Add(buttonImportStudent);
            Controls.Add(buttonSaveText);
            Controls.Add(dataGridViewStudent);
            Controls.Add(RefreshButton);
            Margin = new Padding(3, 4, 3, 4);
            Name = "StudentListForm";
            Text = "StudentListForm";
            Load += studentListForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudent).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Button RefreshButton;
        private System.Windows.Forms.DataGridView dataGridViewStudent;
        private System.Windows.Forms.Button buttonSaveText;
        private System.Windows.Forms.Button buttonImportStudent;
    }
}