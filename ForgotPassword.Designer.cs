namespace QLSV
{
    partial class ForgotPassword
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
            buttonSendCode = new System.Windows.Forms.Button();
            textBoxCode = new System.Windows.Forms.TextBox();
            textBoxEmail = new System.Windows.Forms.TextBox();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            buttonVerifyCode = new System.Windows.Forms.Button();
            buttonBack = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // buttonSendCode
            // 
            buttonSendCode.BackColor = System.Drawing.Color.DeepSkyBlue;
            buttonSendCode.Location = new System.Drawing.Point(326, 83);
            buttonSendCode.Name = "buttonSendCode";
            buttonSendCode.Size = new System.Drawing.Size(93, 31);
            buttonSendCode.TabIndex = 17;
            buttonSendCode.Text = "Send Code";
            buttonSendCode.UseVisualStyleBackColor = false;
            buttonSendCode.Click += buttonSendCode_Click;
            // 
            // textBoxCode
            // 
            textBoxCode.Location = new System.Drawing.Point(65, 144);
            textBoxCode.Name = "textBoxCode";
            textBoxCode.Size = new System.Drawing.Size(249, 23);
            textBoxCode.TabIndex = 16;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new System.Drawing.Point(65, 88);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new System.Drawing.Size(249, 23);
            textBoxEmail.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(13, 147);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(35, 15);
            label3.TabIndex = 14;
            label3.Text = "Code";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(13, 91);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(36, 15);
            label2.TabIndex = 13;
            label2.Text = "Email";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label1.Location = new System.Drawing.Point(65, 27);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(291, 37);
            label1.TabIndex = 12;
            label1.Text = "FORGOT PASSWORD?";
            // 
            // buttonVerifyCode
            // 
            buttonVerifyCode.BackColor = System.Drawing.Color.YellowGreen;
            buttonVerifyCode.Location = new System.Drawing.Point(237, 184);
            buttonVerifyCode.Name = "buttonVerifyCode";
            buttonVerifyCode.Size = new System.Drawing.Size(119, 38);
            buttonVerifyCode.TabIndex = 18;
            buttonVerifyCode.Text = "Verify Code";
            buttonVerifyCode.UseVisualStyleBackColor = false;
            buttonVerifyCode.Click += buttonVerifyCode_Click;
            // 
            // buttonBack
            // 
            buttonBack.BackColor = System.Drawing.Color.Salmon;
            buttonBack.Location = new System.Drawing.Point(86, 184);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new System.Drawing.Size(117, 38);
            buttonBack.TabIndex = 19;
            buttonBack.Text = "Back";
            buttonBack.UseVisualStyleBackColor = false;
            buttonBack.Click += buttonBack_Click;
            // 
            // ForgotPassword
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.SandyBrown;
            ClientSize = new System.Drawing.Size(441, 234);
            Controls.Add(buttonBack);
            Controls.Add(buttonVerifyCode);
            Controls.Add(buttonSendCode);
            Controls.Add(textBoxCode);
            Controls.Add(textBoxEmail);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ForgotPassword";
            Text = "ForgotPassword";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button buttonSendCode;
        private System.Windows.Forms.TextBox textBoxCode;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonVerifyCode;
        private System.Windows.Forms.Button buttonBack;
    }
}