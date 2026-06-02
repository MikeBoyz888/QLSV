namespace QLSV
{
    partial class PrintCourseForm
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
            dataGridViewCourse = new DataGridView();
            buttonSaveFile = new Button();
            buttonToPrinter = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCourse).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewCourse
            // 
            dataGridViewCourse.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCourse.Location = new Point(12, 12);
            dataGridViewCourse.Name = "dataGridViewCourse";
            dataGridViewCourse.Size = new Size(532, 204);
            dataGridViewCourse.TabIndex = 0;
            // 
            // buttonSaveFile
            // 
            buttonSaveFile.BackColor = Color.SandyBrown;
            buttonSaveFile.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSaveFile.Location = new Point(104, 222);
            buttonSaveFile.Name = "buttonSaveFile";
            buttonSaveFile.Size = new Size(162, 46);
            buttonSaveFile.TabIndex = 35;
            buttonSaveFile.Text = "Save to File";
            buttonSaveFile.UseVisualStyleBackColor = false;
            buttonSaveFile.Click += buttonSaveFile_Click;
            // 
            // buttonToPrinter
            // 
            buttonToPrinter.BackColor = Color.MediumTurquoise;
            buttonToPrinter.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonToPrinter.Location = new Point(318, 222);
            buttonToPrinter.Name = "buttonToPrinter";
            buttonToPrinter.Size = new Size(150, 46);
            buttonToPrinter.TabIndex = 34;
            buttonToPrinter.Text = "To Printer";
            buttonToPrinter.UseVisualStyleBackColor = false;
            buttonToPrinter.Click += buttonToPrinter_Click;
            // 
            // PrintCourseForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(556, 279);
            Controls.Add(buttonSaveFile);
            Controls.Add(buttonToPrinter);
            Controls.Add(dataGridViewCourse);
            Name = "PrintCourseForm";
            Text = "PrintCourseForm";
            Load += PrintCourseForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewCourse).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewCourse;
        private Button buttonSaveFile;
        private Button buttonToPrinter;
    }
}