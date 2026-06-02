namespace QLSV
{
    partial class SelectContact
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
            buttonSelect = new Button();
            dataGridViewContacts = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewContacts).BeginInit();
            SuspendLayout();
            // 
            // buttonSelect
            // 
            buttonSelect.BackColor = Color.SteelBlue;
            buttonSelect.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSelect.ForeColor = SystemColors.ControlLightLight;
            buttonSelect.Location = new Point(342, 526);
            buttonSelect.Name = "buttonSelect";
            buttonSelect.Size = new Size(111, 43);
            buttonSelect.TabIndex = 59;
            buttonSelect.Text = "Select";
            buttonSelect.UseVisualStyleBackColor = false;
            buttonSelect.Click += buttonSelect_Click;
            // 
            // dataGridViewContacts
            // 
            dataGridViewContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewContacts.Location = new Point(12, 12);
            dataGridViewContacts.Name = "dataGridViewContacts";
            dataGridViewContacts.Size = new Size(776, 508);
            dataGridViewContacts.TabIndex = 60;
            // 
            // SelectContact
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 581);
            Controls.Add(dataGridViewContacts);
            Controls.Add(buttonSelect);
            Name = "SelectContact";
            Text = "SelectContact";
            Load += SelectContact_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewContacts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonSelect;
        private DataGridView dataGridViewContacts;
    }
}