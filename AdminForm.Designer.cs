namespace QLSV
{
    partial class AdminForm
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
            dataGridViewAccount = new DataGridView();
            buttonDelete = new Button();
            buttonAccept = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAccount).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewAccount
            // 
            dataGridViewAccount.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAccount.Location = new Point(12, 12);
            dataGridViewAccount.Name = "dataGridViewAccount";
            dataGridViewAccount.Size = new Size(531, 273);
            dataGridViewAccount.TabIndex = 0;
            // 
            // buttonDelete
            // 
            buttonDelete.BackColor = Color.LightCoral;
            buttonDelete.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDelete.Location = new Point(308, 294);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(105, 46);
            buttonDelete.TabIndex = 31;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonAccept
            // 
            buttonAccept.BackColor = Color.LightGreen;
            buttonAccept.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAccept.Location = new Point(162, 294);
            buttonAccept.Name = "buttonAccept";
            buttonAccept.Size = new Size(105, 46);
            buttonAccept.TabIndex = 30;
            buttonAccept.Text = "Accept";
            buttonAccept.UseVisualStyleBackColor = false;
            buttonAccept.Click += buttonAccept_Click;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(555, 352);
            Controls.Add(buttonDelete);
            Controls.Add(buttonAccept);
            Controls.Add(dataGridViewAccount);
            Name = "AdminForm";
            Text = "AdminForm";
            Load += AdminForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewAccount).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewAccount;
        private Button buttonDelete;
        private Button buttonAccept;
    }
}