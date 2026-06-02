namespace QLSV
{
    partial class EditInfo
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
            textBoxPassword = new TextBox();
            textBoxUsername = new TextBox();
            label2 = new Label();
            label1 = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(103, 71);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(197, 23);
            textBoxPassword.TabIndex = 53;
            // 
            // textBoxUsername
            // 
            textBoxUsername.Location = new Point(103, 23);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(197, 23);
            textBoxUsername.TabIndex = 52;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 74);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 51;
            label2.Text = "Password:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 26);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 50;
            label1.Text = "Username:";
            // 
            // buttonSave
            // 
            buttonSave.BackColor = Color.SteelBlue;
            buttonSave.ForeColor = SystemColors.ControlLightLight;
            buttonSave.Location = new Point(15, 113);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(111, 43);
            buttonSave.TabIndex = 60;
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = false;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = Color.OrangeRed;
            buttonCancel.ForeColor = SystemColors.ControlLightLight;
            buttonCancel.Location = new Point(186, 113);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(114, 43);
            buttonCancel.TabIndex = 59;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // EditInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(312, 171);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            Controls.Add(textBoxPassword);
            Controls.Add(textBoxUsername);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "EditInfo";
            Text = "EditInfo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxPassword;
        private TextBox textBoxUsername;
        private Label label2;
        private Label label1;
        private Button buttonSave;
        private Button buttonCancel;
    }
}