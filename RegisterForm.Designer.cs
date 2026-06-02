namespace QLSV
{
    partial class RegisterForm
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBoxEmail = new TextBox();
            textBoxCode = new TextBox();
            textBoxUsername = new TextBox();
            textBoxPassword = new TextBox();
            textBoxRepassword = new TextBox();
            buttonSendCode = new Button();
            buttonCancel = new Button();
            buttonConfirm = new Button();
            timerSendCode = new System.Windows.Forms.Timer(components);
            labelNotice = new Label();
            radioButtonHR = new RadioButton();
            radioButtonStudent = new RadioButton();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(93, 12);
            label1.Name = "label1";
            label1.Size = new Size(312, 46);
            label1.TabIndex = 0;
            label1.Text = "CREATE ACCOUNT";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 97);
            label2.Name = "label2";
            label2.Size = new Size(46, 20);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 172);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 2;
            label3.Text = "Code";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(33, 260);
            label4.Name = "label4";
            label4.Size = new Size(75, 20);
            label4.TabIndex = 3;
            label4.Text = "Username";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(33, 345);
            label5.Name = "label5";
            label5.Size = new Size(70, 20);
            label5.TabIndex = 4;
            label5.Text = "Password";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(33, 432);
            label6.Name = "label6";
            label6.Size = new Size(95, 20);
            label6.TabIndex = 5;
            label6.Text = "Re-password";
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(93, 93);
            textBoxEmail.Margin = new Padding(3, 4, 3, 4);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(284, 27);
            textBoxEmail.TabIndex = 6;
            // 
            // textBoxCode
            // 
            textBoxCode.Location = new Point(93, 168);
            textBoxCode.Margin = new Padding(3, 4, 3, 4);
            textBoxCode.Name = "textBoxCode";
            textBoxCode.Size = new Size(284, 27);
            textBoxCode.TabIndex = 7;
            // 
            // textBoxUsername
            // 
            textBoxUsername.Location = new Point(147, 256);
            textBoxUsername.Margin = new Padding(3, 4, 3, 4);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(329, 27);
            textBoxUsername.TabIndex = 8;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(147, 341);
            textBoxPassword.Margin = new Padding(3, 4, 3, 4);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(329, 27);
            textBoxPassword.TabIndex = 9;
            // 
            // textBoxRepassword
            // 
            textBoxRepassword.Location = new Point(147, 428);
            textBoxRepassword.Margin = new Padding(3, 4, 3, 4);
            textBoxRepassword.Name = "textBoxRepassword";
            textBoxRepassword.Size = new Size(329, 27);
            textBoxRepassword.TabIndex = 10;
            // 
            // buttonSendCode
            // 
            buttonSendCode.BackColor = Color.SandyBrown;
            buttonSendCode.Location = new Point(391, 87);
            buttonSendCode.Margin = new Padding(3, 4, 3, 4);
            buttonSendCode.Name = "buttonSendCode";
            buttonSendCode.Size = new Size(106, 41);
            buttonSendCode.TabIndex = 11;
            buttonSendCode.Text = "Send Code";
            buttonSendCode.UseVisualStyleBackColor = false;
            buttonSendCode.Click += buttonSendCode_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = Color.IndianRed;
            buttonCancel.Location = new Point(113, 542);
            buttonCancel.Margin = new Padding(3, 4, 3, 4);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(107, 59);
            buttonCancel.TabIndex = 12;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonConfirm
            // 
            buttonConfirm.BackColor = Color.LightGreen;
            buttonConfirm.Location = new Point(294, 542);
            buttonConfirm.Margin = new Padding(3, 4, 3, 4);
            buttonConfirm.Name = "buttonConfirm";
            buttonConfirm.Size = new Size(107, 59);
            buttonConfirm.TabIndex = 13;
            buttonConfirm.Text = "Confirm";
            buttonConfirm.UseVisualStyleBackColor = false;
            buttonConfirm.Click += buttonConfirm_Click;
            // 
            // labelNotice
            // 
            labelNotice.AutoSize = true;
            labelNotice.ForeColor = SystemColors.ControlText;
            labelNotice.Location = new Point(391, 179);
            labelNotice.Name = "labelNotice";
            labelNotice.RightToLeft = RightToLeft.No;
            labelNotice.Size = new Size(0, 20);
            labelNotice.TabIndex = 14;
            // 
            // radioButtonHR
            // 
            radioButtonHR.AutoSize = true;
            radioButtonHR.ForeColor = SystemColors.ActiveCaptionText;
            radioButtonHR.Location = new Point(294, 489);
            radioButtonHR.Name = "radioButtonHR";
            radioButtonHR.Size = new Size(142, 24);
            radioButtonHR.TabIndex = 16;
            radioButtonHR.TabStop = true;
            radioButtonHR.Text = "Human Resource";
            radioButtonHR.UseVisualStyleBackColor = true;
            // 
            // radioButtonStudent
            // 
            radioButtonStudent.AutoSize = true;
            radioButtonStudent.ForeColor = SystemColors.ActiveCaptionText;
            radioButtonStudent.Location = new Point(113, 489);
            radioButtonStudent.Name = "radioButtonStudent";
            radioButtonStudent.Size = new Size(81, 24);
            radioButtonStudent.TabIndex = 15;
            radioButtonStudent.TabStop = true;
            radioButtonStudent.Text = "Student";
            radioButtonStudent.UseVisualStyleBackColor = true;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(511, 631);
            Controls.Add(radioButtonHR);
            Controls.Add(radioButtonStudent);
            Controls.Add(labelNotice);
            Controls.Add(buttonConfirm);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSendCode);
            Controls.Add(textBoxRepassword);
            Controls.Add(textBoxPassword);
            Controls.Add(textBoxUsername);
            Controls.Add(textBoxCode);
            Controls.Add(textBoxEmail);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "RegisterForm";
            Text = "RegisterForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.TextBox textBoxCode;
        private System.Windows.Forms.TextBox textBoxUsername;
        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.TextBox textBoxRepassword;
        private System.Windows.Forms.Button buttonSendCode;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonConfirm;
        private System.Windows.Forms.Timer timerSendCode;
        private System.Windows.Forms.Label labelNotice;
        private RadioButton radioButtonHR;
        private RadioButton radioButtonStudent;
    }
}