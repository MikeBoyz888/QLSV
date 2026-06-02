namespace QLSV
{
    partial class EditContact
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
            textBoxPhone = new TextBox();
            label5 = new Label();
            comboBoxGroup = new ComboBox();
            buttonUploadImage = new Button();
            buttonEdit = new Button();
            buttonCancel = new Button();
            pictureBoxImage = new PictureBox();
            textBoxAddress = new TextBox();
            textBoxEmail = new TextBox();
            textBoxLname = new TextBox();
            textBoxFname = new TextBox();
            textBoxID = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            buttonSelect = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxImage).BeginInit();
            SuspendLayout();
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(105, 215);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(298, 23);
            textBoxPhone.TabIndex = 81;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 218);
            label5.Name = "label5";
            label5.Size = new Size(41, 15);
            label5.TabIndex = 80;
            label5.Text = "Phone";
            // 
            // comboBoxGroup
            // 
            comboBoxGroup.FormattingEnabled = true;
            comboBoxGroup.Location = new Point(105, 163);
            comboBoxGroup.Name = "comboBoxGroup";
            comboBoxGroup.Size = new Size(298, 23);
            comboBoxGroup.TabIndex = 79;
            // 
            // buttonUploadImage
            // 
            buttonUploadImage.Location = new Point(106, 579);
            buttonUploadImage.Name = "buttonUploadImage";
            buttonUploadImage.Size = new Size(297, 27);
            buttonUploadImage.TabIndex = 78;
            buttonUploadImage.Text = "Upload Image";
            buttonUploadImage.UseVisualStyleBackColor = true;
            buttonUploadImage.Click += buttonUploadImage_Click;
            // 
            // buttonEdit
            // 
            buttonEdit.BackColor = Color.SteelBlue;
            buttonEdit.ForeColor = SystemColors.ControlLightLight;
            buttonEdit.Location = new Point(60, 630);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(111, 43);
            buttonEdit.TabIndex = 77;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = false;
            buttonEdit.Click += buttonEdit_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = Color.OrangeRed;
            buttonCancel.ForeColor = SystemColors.ControlLightLight;
            buttonCancel.Location = new Point(231, 630);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(114, 43);
            buttonCancel.TabIndex = 76;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // pictureBoxImage
            // 
            pictureBoxImage.BackColor = SystemColors.ActiveCaption;
            pictureBoxImage.Location = new Point(106, 445);
            pictureBoxImage.Name = "pictureBoxImage";
            pictureBoxImage.Size = new Size(297, 127);
            pictureBoxImage.TabIndex = 75;
            pictureBoxImage.TabStop = false;
            // 
            // textBoxAddress
            // 
            textBoxAddress.Location = new Point(105, 311);
            textBoxAddress.Multiline = true;
            textBoxAddress.Name = "textBoxAddress";
            textBoxAddress.Size = new Size(298, 106);
            textBoxAddress.TabIndex = 74;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(105, 268);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(298, 23);
            textBoxEmail.TabIndex = 73;
            // 
            // textBoxLname
            // 
            textBoxLname.Location = new Point(105, 112);
            textBoxLname.Name = "textBoxLname";
            textBoxLname.Size = new Size(298, 23);
            textBoxLname.TabIndex = 72;
            // 
            // textBoxFname
            // 
            textBoxFname.Location = new Point(105, 60);
            textBoxFname.Name = "textBoxFname";
            textBoxFname.Size = new Size(298, 23);
            textBoxFname.TabIndex = 71;
            // 
            // textBoxID
            // 
            textBoxID.Location = new Point(105, 12);
            textBoxID.Name = "textBoxID";
            textBoxID.Size = new Size(145, 23);
            textBoxID.TabIndex = 70;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 445);
            label8.Name = "label8";
            label8.Size = new Size(44, 15);
            label8.TabIndex = 69;
            label8.Text = "Picture";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(17, 314);
            label7.Name = "label7";
            label7.Size = new Size(49, 15);
            label7.TabIndex = 68;
            label7.Text = "Address";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(17, 271);
            label6.Name = "label6";
            label6.Size = new Size(36, 15);
            label6.TabIndex = 67;
            label6.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 166);
            label4.Name = "label4";
            label4.Size = new Size(40, 15);
            label4.TabIndex = 66;
            label4.Text = "Group";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 115);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 65;
            label3.Text = "Last Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 63);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 64;
            label2.Text = "First Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 15);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 63;
            label1.Text = "ID";
            // 
            // buttonSelect
            // 
            buttonSelect.BackColor = Color.DarkOrchid;
            buttonSelect.ForeColor = SystemColors.ControlLightLight;
            buttonSelect.Location = new Point(256, 11);
            buttonSelect.Name = "buttonSelect";
            buttonSelect.Size = new Size(147, 35);
            buttonSelect.TabIndex = 82;
            buttonSelect.Text = "Select Contact";
            buttonSelect.UseVisualStyleBackColor = false;
            buttonSelect.Click += buttonSelect_Click;
            // 
            // EditContact
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrange;
            ClientSize = new Size(423, 688);
            Controls.Add(buttonSelect);
            Controls.Add(textBoxPhone);
            Controls.Add(label5);
            Controls.Add(comboBoxGroup);
            Controls.Add(buttonUploadImage);
            Controls.Add(buttonEdit);
            Controls.Add(buttonCancel);
            Controls.Add(pictureBoxImage);
            Controls.Add(textBoxAddress);
            Controls.Add(textBoxEmail);
            Controls.Add(textBoxLname);
            Controls.Add(textBoxFname);
            Controls.Add(textBoxID);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "EditContact";
            Text = "EditContact";
            Load += EditContact_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxPhone;
        private Label label5;
        private ComboBox comboBoxGroup;
        private Button buttonUploadImage;
        private Button buttonEdit;
        private Button buttonCancel;
        private PictureBox pictureBoxImage;
        private TextBox textBoxAddress;
        private TextBox textBoxEmail;
        private TextBox textBoxLname;
        private TextBox textBoxFname;
        private TextBox textBoxID;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button buttonSelect;
    }
}