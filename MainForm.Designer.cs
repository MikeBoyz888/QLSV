
namespace QLSV
{
    partial class MainForm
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
            menuStrip1 = new MenuStrip();
            sTUDENTToolStripMenuItem = new ToolStripMenuItem();
            addNewStudentToolStripMenuItem = new ToolStripMenuItem();
            studentsListToolStripMenuItem = new ToolStripMenuItem();
            staticsToolStripMenuItem = new ToolStripMenuItem();
            editRemoveToolStripMenuItem = new ToolStripMenuItem();
            manageStudentFormToolStripMenuItem = new ToolStripMenuItem();
            printToolStripMenuItem = new ToolStripMenuItem();
            cOURSEToolStripMenuItem = new ToolStripMenuItem();
            addCourseToolStripMenuItem = new ToolStripMenuItem();
            removeCourseToolStripMenuItem = new ToolStripMenuItem();
            editCourseToolStripMenuItem = new ToolStripMenuItem();
            manageCourseToolStripMenuItem = new ToolStripMenuItem();
            printToolStripMenuItem1 = new ToolStripMenuItem();
            sCOREToolStripMenuItem = new ToolStripMenuItem();
            addScoreToolStripMenuItem = new ToolStripMenuItem();
            removeScoreToolStripMenuItem = new ToolStripMenuItem();
            manageScoreToolStripMenuItem = new ToolStripMenuItem();
            averageScoreByCourseToolStripMenuItem = new ToolStripMenuItem();
            rESULTToolStripMenuItem = new ToolStripMenuItem();
            averageResultByScoreToolStripMenuItem = new ToolStripMenuItem();
            staticToolStripMenuItem = new ToolStripMenuItem();
            aDMINToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { sTUDENTToolStripMenuItem, cOURSEToolStripMenuItem, sCOREToolStripMenuItem, rESULTToolStripMenuItem, aDMINToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(458, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // sTUDENTToolStripMenuItem
            // 
            sTUDENTToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addNewStudentToolStripMenuItem, studentsListToolStripMenuItem, staticsToolStripMenuItem, editRemoveToolStripMenuItem, manageStudentFormToolStripMenuItem, printToolStripMenuItem });
            sTUDENTToolStripMenuItem.Name = "sTUDENTToolStripMenuItem";
            sTUDENTToolStripMenuItem.Size = new Size(68, 20);
            sTUDENTToolStripMenuItem.Text = "STUDENT";
            // 
            // addNewStudentToolStripMenuItem
            // 
            addNewStudentToolStripMenuItem.Name = "addNewStudentToolStripMenuItem";
            addNewStudentToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.A;
            addNewStudentToolStripMenuItem.Size = new Size(209, 22);
            addNewStudentToolStripMenuItem.Text = "Add New Student";
            addNewStudentToolStripMenuItem.Click += addNewStudentToolStripMenuItem_Click;
            // 
            // studentsListToolStripMenuItem
            // 
            studentsListToolStripMenuItem.Name = "studentsListToolStripMenuItem";
            studentsListToolStripMenuItem.Size = new Size(209, 22);
            studentsListToolStripMenuItem.Text = "Students List";
            studentsListToolStripMenuItem.Click += studentsListToolStripMenuItem_Click;
            // 
            // staticsToolStripMenuItem
            // 
            staticsToolStripMenuItem.Name = "staticsToolStripMenuItem";
            staticsToolStripMenuItem.Size = new Size(209, 22);
            staticsToolStripMenuItem.Text = "Statics";
            staticsToolStripMenuItem.Click += staticsToolStripMenuItem_Click;
            // 
            // editRemoveToolStripMenuItem
            // 
            editRemoveToolStripMenuItem.Name = "editRemoveToolStripMenuItem";
            editRemoveToolStripMenuItem.Size = new Size(209, 22);
            editRemoveToolStripMenuItem.Text = "Edit / Remove";
            editRemoveToolStripMenuItem.Click += editRemoveToolStripMenuItem_Click;
            // 
            // manageStudentFormToolStripMenuItem
            // 
            manageStudentFormToolStripMenuItem.Name = "manageStudentFormToolStripMenuItem";
            manageStudentFormToolStripMenuItem.Size = new Size(209, 22);
            manageStudentFormToolStripMenuItem.Text = "Manage Student Form";
            manageStudentFormToolStripMenuItem.Click += manageStudentFormToolStripMenuItem_Click;
            // 
            // printToolStripMenuItem
            // 
            printToolStripMenuItem.Name = "printToolStripMenuItem";
            printToolStripMenuItem.Size = new Size(209, 22);
            printToolStripMenuItem.Text = "Print";
            printToolStripMenuItem.Click += printToolStripMenuItem_Click;
            // 
            // cOURSEToolStripMenuItem
            // 
            cOURSEToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addCourseToolStripMenuItem, removeCourseToolStripMenuItem, editCourseToolStripMenuItem, manageCourseToolStripMenuItem, printToolStripMenuItem1 });
            cOURSEToolStripMenuItem.Name = "cOURSEToolStripMenuItem";
            cOURSEToolStripMenuItem.Size = new Size(63, 20);
            cOURSEToolStripMenuItem.Text = "COURSE";
            // 
            // addCourseToolStripMenuItem
            // 
            addCourseToolStripMenuItem.Name = "addCourseToolStripMenuItem";
            addCourseToolStripMenuItem.Size = new Size(157, 22);
            addCourseToolStripMenuItem.Text = "Add Course";
            addCourseToolStripMenuItem.Click += addCourseToolStripMenuItem_Click;
            // 
            // removeCourseToolStripMenuItem
            // 
            removeCourseToolStripMenuItem.Name = "removeCourseToolStripMenuItem";
            removeCourseToolStripMenuItem.Size = new Size(157, 22);
            removeCourseToolStripMenuItem.Text = "Remove Course";
            removeCourseToolStripMenuItem.Click += removeCourseToolStripMenuItem_Click;
            // 
            // editCourseToolStripMenuItem
            // 
            editCourseToolStripMenuItem.Name = "editCourseToolStripMenuItem";
            editCourseToolStripMenuItem.Size = new Size(157, 22);
            editCourseToolStripMenuItem.Text = "Edit Course";
            editCourseToolStripMenuItem.Click += editCourseToolStripMenuItem_Click;
            // 
            // manageCourseToolStripMenuItem
            // 
            manageCourseToolStripMenuItem.Name = "manageCourseToolStripMenuItem";
            manageCourseToolStripMenuItem.Size = new Size(157, 22);
            manageCourseToolStripMenuItem.Text = "Manage Course";
            manageCourseToolStripMenuItem.Click += manageCourseToolStripMenuItem_Click;
            // 
            // printToolStripMenuItem1
            // 
            printToolStripMenuItem1.Name = "printToolStripMenuItem1";
            printToolStripMenuItem1.Size = new Size(157, 22);
            printToolStripMenuItem1.Text = "Print";
            printToolStripMenuItem1.Click += printToolStripMenuItem1_Click;
            // 
            // sCOREToolStripMenuItem
            // 
            sCOREToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addScoreToolStripMenuItem, removeScoreToolStripMenuItem, manageScoreToolStripMenuItem, averageScoreByCourseToolStripMenuItem });
            sCOREToolStripMenuItem.Name = "sCOREToolStripMenuItem";
            sCOREToolStripMenuItem.Size = new Size(55, 20);
            sCOREToolStripMenuItem.Text = "SCORE";
            // 
            // addScoreToolStripMenuItem
            // 
            addScoreToolStripMenuItem.Name = "addScoreToolStripMenuItem";
            addScoreToolStripMenuItem.Size = new Size(205, 22);
            addScoreToolStripMenuItem.Text = "Add Score";
            addScoreToolStripMenuItem.Click += addScoreToolStripMenuItem_Click;
            // 
            // removeScoreToolStripMenuItem
            // 
            removeScoreToolStripMenuItem.Name = "removeScoreToolStripMenuItem";
            removeScoreToolStripMenuItem.Size = new Size(205, 22);
            removeScoreToolStripMenuItem.Text = "Remove Score";
            removeScoreToolStripMenuItem.Click += removeScoreToolStripMenuItem_Click;
            // 
            // manageScoreToolStripMenuItem
            // 
            manageScoreToolStripMenuItem.Name = "manageScoreToolStripMenuItem";
            manageScoreToolStripMenuItem.Size = new Size(205, 22);
            manageScoreToolStripMenuItem.Text = "Manage Score";
            manageScoreToolStripMenuItem.Click += manageScoreToolStripMenuItem_Click;
            // 
            // averageScoreByCourseToolStripMenuItem
            // 
            averageScoreByCourseToolStripMenuItem.Name = "averageScoreByCourseToolStripMenuItem";
            averageScoreByCourseToolStripMenuItem.Size = new Size(205, 22);
            averageScoreByCourseToolStripMenuItem.Text = "Average Score by Course";
            averageScoreByCourseToolStripMenuItem.Click += averageScoreByCourseToolStripMenuItem_Click;
            // 
            // rESULTToolStripMenuItem
            // 
            rESULTToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { averageResultByScoreToolStripMenuItem, staticToolStripMenuItem });
            rESULTToolStripMenuItem.Name = "rESULTToolStripMenuItem";
            rESULTToolStripMenuItem.Size = new Size(57, 20);
            rESULTToolStripMenuItem.Text = "RESULT";
            // 
            // averageResultByScoreToolStripMenuItem
            // 
            averageResultByScoreToolStripMenuItem.Name = "averageResultByScoreToolStripMenuItem";
            averageResultByScoreToolStripMenuItem.Size = new Size(200, 22);
            averageResultByScoreToolStripMenuItem.Text = "Average Result by Score";
            averageResultByScoreToolStripMenuItem.Click += averageResultByScoreToolStripMenuItem_Click;
            // 
            // staticToolStripMenuItem
            // 
            staticToolStripMenuItem.Name = "staticToolStripMenuItem";
            staticToolStripMenuItem.Size = new Size(200, 22);
            staticToolStripMenuItem.Text = "Statics";
            staticToolStripMenuItem.Click += staticToolStripMenuItem_Click;
            // 
            // aDMINToolStripMenuItem
            // 
            aDMINToolStripMenuItem.Name = "aDMINToolStripMenuItem";
            aDMINToolStripMenuItem.Size = new Size(58, 20);
            aDMINToolStripMenuItem.Text = "ADMIN";
            aDMINToolStripMenuItem.Click += aDMINToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(458, 450);
            Controls.Add(menuStrip1);
            Name = "MainForm";
            Text = "MainForm";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem sTUDENTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewStudentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem studentsListToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem staticsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editRemoveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageStudentFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem printToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOURSEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sCOREToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rESULTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aDMINToolStripMenuItem;
        private ToolStripMenuItem addCourseToolStripMenuItem;
        private ToolStripMenuItem removeCourseToolStripMenuItem;
        private ToolStripMenuItem editCourseToolStripMenuItem;
        private ToolStripMenuItem manageCourseToolStripMenuItem;
        private ToolStripMenuItem printToolStripMenuItem1;
        private ToolStripMenuItem addScoreToolStripMenuItem;
        private ToolStripMenuItem removeScoreToolStripMenuItem;
        private ToolStripMenuItem manageScoreToolStripMenuItem;
        private ToolStripMenuItem averageScoreByCourseToolStripMenuItem;
        private ToolStripMenuItem averageResultByScoreToolStripMenuItem;
        private ToolStripMenuItem staticToolStripMenuItem;
    }
}