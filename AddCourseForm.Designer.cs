namespace QLSV
{
    partial class AddCourseForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBoxCourseID = new TextBox();
            textBoxLabel = new TextBox();
            textBoxPeriod = new TextBox();
            textBoxDescription = new TextBox();
            buttonAdd = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 38);
            label1.Name = "label1";
            label1.Size = new Size(89, 19);
            label1.TabIndex = 0;
            label1.Text = "Course ID:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 98);
            label2.Name = "label2";
            label2.Size = new Size(54, 19);
            label2.TabIndex = 1;
            label2.Text = "Label:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 161);
            label3.Name = "label3";
            label3.Size = new Size(63, 19);
            label3.TabIndex = 2;
            label3.Text = "Period:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Helvetica Neue", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 227);
            label4.Name = "label4";
            label4.Size = new Size(101, 19);
            label4.TabIndex = 3;
            label4.Text = "Description:";
            // 
            // textBoxCourseID
            // 
            textBoxCourseID.Location = new Point(129, 34);
            textBoxCourseID.Name = "textBoxCourseID";
            textBoxCourseID.Size = new Size(257, 23);
            textBoxCourseID.TabIndex = 4;
            // 
            // textBoxLabel
            // 
            textBoxLabel.Location = new Point(129, 94);
            textBoxLabel.Name = "textBoxLabel";
            textBoxLabel.Size = new Size(257, 23);
            textBoxLabel.TabIndex = 5;
            // 
            // textBoxPeriod
            // 
            textBoxPeriod.Location = new Point(129, 157);
            textBoxPeriod.Name = "textBoxPeriod";
            textBoxPeriod.Size = new Size(257, 23);
            textBoxPeriod.TabIndex = 6;
            // 
            // textBoxDescription
            // 
            textBoxDescription.Location = new Point(129, 223);
            textBoxDescription.Multiline = true;
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(257, 133);
            textBoxDescription.TabIndex = 7;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = Color.LightGreen;
            buttonAdd.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAdd.Location = new Point(70, 376);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(105, 46);
            buttonAdd.TabIndex = 8;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = Color.LightCoral;
            buttonCancel.Font = new Font("Helvetica Neue", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancel.Location = new Point(243, 376);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(105, 46);
            buttonCancel.TabIndex = 9;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // AddCourseForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(424, 450);
            Controls.Add(buttonCancel);
            Controls.Add(buttonAdd);
            Controls.Add(textBoxDescription);
            Controls.Add(textBoxPeriod);
            Controls.Add(textBoxLabel);
            Controls.Add(textBoxCourseID);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddCourseForm";
            Text = "AddCourseForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBoxCourseID;
        private TextBox textBoxLabel;
        private TextBox textBoxPeriod;
        private TextBox textBoxDescription;
        private Button buttonAdd;
        private Button buttonCancel;
    }
}