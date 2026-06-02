namespace QLSV
{
    partial class ChangePassword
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
            buttonConfirm = new System.Windows.Forms.Button();
            buttonCancel = new System.Windows.Forms.Button();
            textBoxRepassword = new System.Windows.Forms.TextBox();
            textBoxPassword = new System.Windows.Forms.TextBox();
            label6 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // buttonConfirm
            // 
            buttonConfirm.BackColor = System.Drawing.Color.LightGreen;
            buttonConfirm.Location = new System.Drawing.Point(272, 225);
            buttonConfirm.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            buttonConfirm.Name = "buttonConfirm";
            buttonConfirm.Size = new System.Drawing.Size(107, 59);
            buttonConfirm.TabIndex = 19;
            buttonConfirm.Text = "Confirm";
            buttonConfirm.UseVisualStyleBackColor = false;
            buttonConfirm.Click += buttonConfirm_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = System.Drawing.Color.IndianRed;
            buttonCancel.Location = new System.Drawing.Point(91, 225);
            buttonCancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new System.Drawing.Size(107, 59);
            buttonCancel.TabIndex = 18;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // textBoxRepassword
            // 
            textBoxRepassword.Location = new System.Drawing.Point(126, 132);
            textBoxRepassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            textBoxRepassword.Name = "textBoxRepassword";
            textBoxRepassword.Size = new System.Drawing.Size(329, 27);
            textBoxRepassword.TabIndex = 17;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new System.Drawing.Point(126, 45);
            textBoxPassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new System.Drawing.Size(329, 27);
            textBoxPassword.TabIndex = 16;
            textBoxPassword.TextChanged += textBoxPassword_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(11, 136);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(95, 20);
            label6.TabIndex = 15;
            label6.Text = "Re-password";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(11, 49);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(104, 20);
            label5.TabIndex = 14;
            label5.Text = "New Password";
            // 
            // ChangePassword
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.SkyBlue;
            ClientSize = new System.Drawing.Size(466, 328);
            Controls.Add(buttonConfirm);
            Controls.Add(buttonCancel);
            Controls.Add(textBoxRepassword);
            Controls.Add(textBoxPassword);
            Controls.Add(label6);
            Controls.Add(label5);
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "ChangePassword";
            Text = "ChangePassword";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button buttonConfirm;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.TextBox textBoxRepassword;
        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
    }
}