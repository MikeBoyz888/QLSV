namespace QLSV
{
    partial class AverageScorebyCourse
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
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudentScore).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewStudentScore
            // 
            dataGridViewStudentScore.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStudentScore.Location = new Point(12, 12);
            dataGridViewStudentScore.Name = "dataGridViewStudentScore";
            dataGridViewStudentScore.Size = new Size(527, 551);
            dataGridViewStudentScore.TabIndex = 0;
            // 
            // AverageScorebyCourse
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonShadow;
            ClientSize = new Size(551, 575);
            Controls.Add(dataGridViewStudentScore);
            Name = "AverageScorebyCourse";
            Text = "AverageScorebyCourse";
            Load += AverageScorebyCourse_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudentScore).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewStudentScore;
    }
}