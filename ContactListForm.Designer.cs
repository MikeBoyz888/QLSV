namespace QLSV
{
    partial class ContactListForm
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
            listBoxGroups = new ListBox();
            dataGridViewContacts = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewContacts).BeginInit();
            SuspendLayout();
            // 
            // listBoxGroups
            // 
            listBoxGroups.FormattingEnabled = true;
            listBoxGroups.Location = new Point(12, 12);
            listBoxGroups.Name = "listBoxGroups";
            listBoxGroups.Size = new Size(180, 424);
            listBoxGroups.TabIndex = 0;
            listBoxGroups.SelectedIndexChanged += listBoxGroups_SelectedIndexChanged;
            // 
            // dataGridViewContacts
            // 
            dataGridViewContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewContacts.Location = new Point(198, 12);
            dataGridViewContacts.Name = "dataGridViewContacts";
            dataGridViewContacts.Size = new Size(511, 426);
            dataGridViewContacts.TabIndex = 1;
            // 
            // ContactListForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(721, 450);
            Controls.Add(dataGridViewContacts);
            Controls.Add(listBoxGroups);
            Name = "ContactListForm";
            Text = "ContactListForm";
            Load += ContactListForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewContacts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBoxGroups;
        private DataGridView dataGridViewContacts;
    }
}