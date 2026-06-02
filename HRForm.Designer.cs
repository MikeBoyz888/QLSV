namespace QLSV
{
    partial class HRForm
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
            panel1 = new Panel();
            buttonLabelEdit = new Button();
            labelWelcome = new Label();
            label2 = new Label();
            buttonContactAdd = new Button();
            buttonContactEdit = new Button();
            label3 = new Label();
            textBoxID = new TextBox();
            buttonSelect = new Button();
            buttonContactRemove = new Button();
            buttonShowList = new Button();
            label4 = new Label();
            label5 = new Label();
            textBoxGroupName = new TextBox();
            buttonGroupAdd = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            comboBoxGroupEdit = new ComboBox();
            textBoxNewName = new TextBox();
            label8 = new Label();
            buttonGroupEdit = new Button();
            label6 = new Label();
            groupBox3 = new GroupBox();
            label9 = new Label();
            comboBoxGroupRemove = new ComboBox();
            buttonGroupRemove = new Button();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.SkyBlue;
            panel1.Controls.Add(buttonLabelEdit);
            panel1.Controls.Add(labelWelcome);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(754, 84);
            panel1.TabIndex = 0;
            // 
            // buttonLabelEdit
            // 
            buttonLabelEdit.BackColor = Color.SkyBlue;
            buttonLabelEdit.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLabelEdit.Location = new Point(7, 46);
            buttonLabelEdit.Name = "buttonLabelEdit";
            buttonLabelEdit.Size = new Size(103, 31);
            buttonLabelEdit.TabIndex = 7;
            buttonLabelEdit.Text = "Edit";
            buttonLabelEdit.UseVisualStyleBackColor = false;
            buttonLabelEdit.Click += buttonLabelEdit_Click;
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.Font = new Font("Helvetica Neue", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelWelcome.Location = new Point(3, 6);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(137, 32);
            labelWelcome.TabIndex = 0;
            labelWelcome.Text = "Welcome ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 118);
            label2.Name = "label2";
            label2.Size = new Size(83, 23);
            label2.TabIndex = 1;
            label2.Text = "Contact";
            // 
            // buttonContactAdd
            // 
            buttonContactAdd.BackColor = Color.MediumSpringGreen;
            buttonContactAdd.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonContactAdd.Location = new Point(12, 160);
            buttonContactAdd.Name = "buttonContactAdd";
            buttonContactAdd.Size = new Size(103, 39);
            buttonContactAdd.TabIndex = 2;
            buttonContactAdd.Text = "Add";
            buttonContactAdd.UseVisualStyleBackColor = false;
            buttonContactAdd.Click += buttonContactAdd_Click;
            // 
            // buttonContactEdit
            // 
            buttonContactEdit.BackColor = Color.MediumSpringGreen;
            buttonContactEdit.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonContactEdit.Location = new Point(12, 205);
            buttonContactEdit.Name = "buttonContactEdit";
            buttonContactEdit.Size = new Size(103, 39);
            buttonContactEdit.TabIndex = 3;
            buttonContactEdit.Text = "Edit";
            buttonContactEdit.UseVisualStyleBackColor = false;
            buttonContactEdit.Click += buttonContactEdit_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 274);
            label3.Name = "label3";
            label3.Size = new Size(163, 23);
            label3.TabIndex = 4;
            label3.Text = "Enter contact ID:";
            // 
            // textBoxID
            // 
            textBoxID.Location = new Point(181, 274);
            textBoxID.Name = "textBoxID";
            textBoxID.Size = new Size(119, 23);
            textBoxID.TabIndex = 5;
            // 
            // buttonSelect
            // 
            buttonSelect.BackColor = Color.Salmon;
            buttonSelect.Font = new Font("Helvetica Neue", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSelect.Location = new Point(305, 274);
            buttonSelect.Name = "buttonSelect";
            buttonSelect.Size = new Size(119, 24);
            buttonSelect.TabIndex = 6;
            buttonSelect.Text = "Select Contact";
            buttonSelect.UseVisualStyleBackColor = false;
            buttonSelect.Click += buttonSelect_Click;
            // 
            // buttonContactRemove
            // 
            buttonContactRemove.BackColor = Color.MediumSpringGreen;
            buttonContactRemove.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonContactRemove.Location = new Point(12, 304);
            buttonContactRemove.Name = "buttonContactRemove";
            buttonContactRemove.Size = new Size(412, 39);
            buttonContactRemove.TabIndex = 7;
            buttonContactRemove.Text = "Remove";
            buttonContactRemove.UseVisualStyleBackColor = false;
            buttonContactRemove.Click += buttonContactRemove_Click;
            // 
            // buttonShowList
            // 
            buttonShowList.BackColor = Color.DarkSeaGreen;
            buttonShowList.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonShowList.Location = new Point(12, 372);
            buttonShowList.Name = "buttonShowList";
            buttonShowList.Size = new Size(412, 39);
            buttonShowList.TabIndex = 8;
            buttonShowList.Text = "Show Full List";
            buttonShowList.UseVisualStyleBackColor = false;
            buttonShowList.Click += buttonShowList_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label4.Location = new Point(443, 118);
            label4.Name = "label4";
            label4.Size = new Size(66, 23);
            label4.TabIndex = 9;
            label4.Text = "Group";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(5, 21);
            label5.Name = "label5";
            label5.Size = new Size(182, 23);
            label5.TabIndex = 10;
            label5.Text = "Enter Group Name:";
            // 
            // textBoxGroupName
            // 
            textBoxGroupName.Location = new Point(193, 21);
            textBoxGroupName.Name = "textBoxGroupName";
            textBoxGroupName.Size = new Size(164, 23);
            textBoxGroupName.TabIndex = 11;
            // 
            // buttonGroupAdd
            // 
            buttonGroupAdd.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGroupAdd.Location = new Point(133, 50);
            buttonGroupAdd.Name = "buttonGroupAdd";
            buttonGroupAdd.Size = new Size(103, 39);
            buttonGroupAdd.TabIndex = 12;
            buttonGroupAdd.Text = "Add";
            buttonGroupAdd.UseVisualStyleBackColor = true;
            buttonGroupAdd.Click += buttonGroupAdd_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Orange;
            groupBox1.Controls.Add(buttonGroupAdd);
            groupBox1.Controls.Add(textBoxGroupName);
            groupBox1.Controls.Add(label5);
            groupBox1.Location = new Point(445, 144);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(363, 100);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Orange;
            groupBox2.Controls.Add(comboBoxGroupEdit);
            groupBox2.Controls.Add(textBoxNewName);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(buttonGroupEdit);
            groupBox2.Controls.Add(label6);
            groupBox2.Location = new Point(445, 250);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(363, 130);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            // 
            // comboBoxGroupEdit
            // 
            comboBoxGroupEdit.FormattingEnabled = true;
            comboBoxGroupEdit.Location = new Point(193, 21);
            comboBoxGroupEdit.Name = "comboBoxGroupEdit";
            comboBoxGroupEdit.Size = new Size(164, 23);
            comboBoxGroupEdit.TabIndex = 15;
            // 
            // textBoxNewName
            // 
            textBoxNewName.Location = new Point(193, 50);
            textBoxNewName.Name = "textBoxNewName";
            textBoxNewName.Size = new Size(164, 23);
            textBoxNewName.TabIndex = 14;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(5, 54);
            label8.Name = "label8";
            label8.Size = new Size(166, 23);
            label8.TabIndex = 13;
            label8.Text = "Enter New Name:";
            // 
            // buttonGroupEdit
            // 
            buttonGroupEdit.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGroupEdit.Location = new Point(133, 79);
            buttonGroupEdit.Name = "buttonGroupEdit";
            buttonGroupEdit.Size = new Size(103, 39);
            buttonGroupEdit.TabIndex = 12;
            buttonGroupEdit.Text = "Edit";
            buttonGroupEdit.UseVisualStyleBackColor = true;
            buttonGroupEdit.Click += buttonGroupEdit_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(5, 21);
            label6.Name = "label6";
            label6.Size = new Size(133, 23);
            label6.TabIndex = 10;
            label6.Text = "Select Group:";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Orange;
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(comboBoxGroupRemove);
            groupBox3.Controls.Add(buttonGroupRemove);
            groupBox3.Location = new Point(445, 386);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(363, 100);
            groupBox3.TabIndex = 15;
            groupBox3.TabStop = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(6, 21);
            label9.Name = "label9";
            label9.Size = new Size(133, 23);
            label9.TabIndex = 16;
            label9.Text = "Select Group:";
            // 
            // comboBoxGroupRemove
            // 
            comboBoxGroupRemove.FormattingEnabled = true;
            comboBoxGroupRemove.Location = new Point(193, 21);
            comboBoxGroupRemove.Name = "comboBoxGroupRemove";
            comboBoxGroupRemove.Size = new Size(164, 23);
            comboBoxGroupRemove.TabIndex = 16;
            // 
            // buttonGroupRemove
            // 
            buttonGroupRemove.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGroupRemove.Location = new Point(133, 50);
            buttonGroupRemove.Name = "buttonGroupRemove";
            buttonGroupRemove.Size = new Size(103, 39);
            buttonGroupRemove.TabIndex = 12;
            buttonGroupRemove.Text = "Remove";
            buttonGroupRemove.UseVisualStyleBackColor = true;
            buttonGroupRemove.Click += buttonGroupRemove_Click;
            // 
            // HRForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.NavajoWhite;
            ClientSize = new Size(820, 513);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label4);
            Controls.Add(buttonShowList);
            Controls.Add(buttonContactRemove);
            Controls.Add(buttonSelect);
            Controls.Add(textBoxID);
            Controls.Add(label3);
            Controls.Add(buttonContactEdit);
            Controls.Add(buttonContactAdd);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "HRForm";
            Text = "HRForm";
            Load += HRForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label labelWelcome;
        private Label label2;
        private Button buttonContactAdd;
        private Button buttonContactEdit;
        private Label label3;
        private Button buttonLabelEdit;
        private TextBox textBoxID;
        private Button buttonSelect;
        private Button buttonContactRemove;
        private Button buttonShowList;
        private Label label4;
        private Label label5;
        private TextBox textBoxGroupName;
        private Button buttonGroupAdd;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private ComboBox comboBoxGroupEdit;
        private TextBox textBoxNewName;
        private Label label8;
        private Button buttonGroupEdit;
        private Label label6;
        private GroupBox groupBox3;
        private Button buttonGroupRemove;
        private Label label9;
        private ComboBox comboBoxGroupRemove;
    }
}