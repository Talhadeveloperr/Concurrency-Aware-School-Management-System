namespace School_Management_System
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
            studentToolStripMenuItem = new ToolStripMenuItem();
            manageStudentsToolStripMenuItem = new ToolStripMenuItem();
            teacherToolStripMenuItem = new ToolStripMenuItem();
            manageTeachersToolStripMenuItem = new ToolStripMenuItem();
            manageSubjectsToolStripMenuItem1 = new ToolStripMenuItem();
            classesToolStripMenuItem = new ToolStripMenuItem();
            manageClassesToolStripMenuItem = new ToolStripMenuItem();
            manageSubjectsToolStripMenuItem = new ToolStripMenuItem();
            manageTimetableToolStripMenuItem = new ToolStripMenuItem();
            attendanceToolStripMenuItem = new ToolStripMenuItem();
            markAttendanceToolStripMenuItem = new ToolStripMenuItem();
            feesToolStripMenuItem = new ToolStripMenuItem();
            manageFeesToolStripMenuItem = new ToolStripMenuItem();
            examinationToolStripMenuItem = new ToolStripMenuItem();
            manageStudentsResultsToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Coral;
            menuStrip1.Font = new Font("Segoe UI", 12F);
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { studentToolStripMenuItem, teacherToolStripMenuItem, classesToolStripMenuItem, attendanceToolStripMenuItem, feesToolStripMenuItem, examinationToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 38);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "Student";
            // 
            // studentToolStripMenuItem
            // 
            studentToolStripMenuItem.BackColor = Color.Coral;
            studentToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { manageStudentsToolStripMenuItem });
            studentToolStripMenuItem.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            studentToolStripMenuItem.Name = "studentToolStripMenuItem";
            studentToolStripMenuItem.Size = new Size(110, 34);
            studentToolStripMenuItem.Text = "Student";
            studentToolStripMenuItem.Click += studentToolStripMenuItem_Click;
            // 
            // manageStudentsToolStripMenuItem
            // 
            manageStudentsToolStripMenuItem.BackColor = Color.Coral;
            manageStudentsToolStripMenuItem.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            manageStudentsToolStripMenuItem.Name = "manageStudentsToolStripMenuItem";
            manageStudentsToolStripMenuItem.Size = new Size(297, 38);
            manageStudentsToolStripMenuItem.Text = "Manage Students";
            manageStudentsToolStripMenuItem.Click += manageStudentsToolStripMenuItem_Click;
            // 
            // teacherToolStripMenuItem
            // 
            teacherToolStripMenuItem.BackColor = Color.Coral;
            teacherToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { manageTeachersToolStripMenuItem, manageSubjectsToolStripMenuItem1 });
            teacherToolStripMenuItem.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            teacherToolStripMenuItem.Name = "teacherToolStripMenuItem";
            teacherToolStripMenuItem.Size = new Size(109, 34);
            teacherToolStripMenuItem.Text = "Teacher";
            teacherToolStripMenuItem.Click += teacherToolStripMenuItem_Click;
            // 
            // manageTeachersToolStripMenuItem
            // 
            manageTeachersToolStripMenuItem.BackColor = Color.Coral;
            manageTeachersToolStripMenuItem.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            manageTeachersToolStripMenuItem.Name = "manageTeachersToolStripMenuItem";
            manageTeachersToolStripMenuItem.Size = new Size(296, 38);
            manageTeachersToolStripMenuItem.Text = "Manage Teachers";
            manageTeachersToolStripMenuItem.Click += manageTeachersToolStripMenuItem_Click;
            // 
            // manageSubjectsToolStripMenuItem1
            // 
            manageSubjectsToolStripMenuItem1.BackColor = Color.Coral;
            manageSubjectsToolStripMenuItem1.Name = "manageSubjectsToolStripMenuItem1";
            manageSubjectsToolStripMenuItem1.Size = new Size(296, 38);
            manageSubjectsToolStripMenuItem1.Text = "Manage Subjects";
            manageSubjectsToolStripMenuItem1.Click += manageSubjectsToolStripMenuItem1_Click;
            // 
            // classesToolStripMenuItem
            // 
            classesToolStripMenuItem.BackColor = Color.Coral;
            classesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { manageClassesToolStripMenuItem, manageSubjectsToolStripMenuItem, manageTimetableToolStripMenuItem });
            classesToolStripMenuItem.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            classesToolStripMenuItem.Name = "classesToolStripMenuItem";
            classesToolStripMenuItem.Size = new Size(103, 34);
            classesToolStripMenuItem.Text = "Classes";
            // 
            // manageClassesToolStripMenuItem
            // 
            manageClassesToolStripMenuItem.BackColor = Color.Coral;
            manageClassesToolStripMenuItem.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            manageClassesToolStripMenuItem.Name = "manageClassesToolStripMenuItem";
            manageClassesToolStripMenuItem.Size = new Size(310, 38);
            manageClassesToolStripMenuItem.Text = "Manage Classes";
            manageClassesToolStripMenuItem.Click += manageClassesToolStripMenuItem_Click;
            // 
            // manageSubjectsToolStripMenuItem
            // 
            manageSubjectsToolStripMenuItem.BackColor = Color.Coral;
            manageSubjectsToolStripMenuItem.Name = "manageSubjectsToolStripMenuItem";
            manageSubjectsToolStripMenuItem.Size = new Size(310, 38);
            manageSubjectsToolStripMenuItem.Text = "Manage Subjects";
            manageSubjectsToolStripMenuItem.Click += manageSubjectsToolStripMenuItem_Click;
            // 
            // manageTimetableToolStripMenuItem
            // 
            manageTimetableToolStripMenuItem.BackColor = Color.Coral;
            manageTimetableToolStripMenuItem.Name = "manageTimetableToolStripMenuItem";
            manageTimetableToolStripMenuItem.Size = new Size(310, 38);
            manageTimetableToolStripMenuItem.Text = "Manage Timetable";
            manageTimetableToolStripMenuItem.Click += manageTimetableToolStripMenuItem_Click;
            // 
            // attendanceToolStripMenuItem
            // 
            attendanceToolStripMenuItem.BackColor = Color.Coral;
            attendanceToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { markAttendanceToolStripMenuItem });
            attendanceToolStripMenuItem.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            attendanceToolStripMenuItem.Name = "attendanceToolStripMenuItem";
            attendanceToolStripMenuItem.Size = new Size(149, 34);
            attendanceToolStripMenuItem.Text = "Attendance";
            // 
            // markAttendanceToolStripMenuItem
            // 
            markAttendanceToolStripMenuItem.BackColor = Color.Coral;
            markAttendanceToolStripMenuItem.Name = "markAttendanceToolStripMenuItem";
            markAttendanceToolStripMenuItem.Size = new Size(296, 38);
            markAttendanceToolStripMenuItem.Text = "Mark Attendance";
            markAttendanceToolStripMenuItem.Click += markAttendanceToolStripMenuItem_Click;
            // 
            // feesToolStripMenuItem
            // 
            feesToolStripMenuItem.BackColor = Color.Coral;
            feesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { manageFeesToolStripMenuItem });
            feesToolStripMenuItem.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            feesToolStripMenuItem.Name = "feesToolStripMenuItem";
            feesToolStripMenuItem.Size = new Size(74, 34);
            feesToolStripMenuItem.Text = "Fees";
            // 
            // manageFeesToolStripMenuItem
            // 
            manageFeesToolStripMenuItem.BackColor = Color.Coral;
            manageFeesToolStripMenuItem.Name = "manageFeesToolStripMenuItem";
            manageFeesToolStripMenuItem.Size = new Size(251, 38);
            manageFeesToolStripMenuItem.Text = "Manage Fees";
            manageFeesToolStripMenuItem.Click += manageFeesToolStripMenuItem_Click;
            // 
            // examinationToolStripMenuItem
            // 
            examinationToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { manageStudentsResultsToolStripMenuItem });
            examinationToolStripMenuItem.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            examinationToolStripMenuItem.Name = "examinationToolStripMenuItem";
            examinationToolStripMenuItem.Size = new Size(157, 34);
            examinationToolStripMenuItem.Text = "Examination";
            // 
            // manageStudentsResultsToolStripMenuItem
            // 
            manageStudentsResultsToolStripMenuItem.BackColor = Color.Coral;
            manageStudentsResultsToolStripMenuItem.Name = "manageStudentsResultsToolStripMenuItem";
            manageStudentsResultsToolStripMenuItem.Size = new Size(376, 38);
            manageStudentsResultsToolStripMenuItem.Text = "Manage Students Results";
            manageStudentsResultsToolStripMenuItem.Click += manageStudentsResultsToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "MainForm";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem studentToolStripMenuItem;
        private ToolStripMenuItem manageStudentsToolStripMenuItem;
        private ToolStripMenuItem teacherToolStripMenuItem;
        private ToolStripMenuItem manageTeachersToolStripMenuItem;
        private ToolStripMenuItem classesToolStripMenuItem;
        private ToolStripMenuItem manageClassesToolStripMenuItem;
        private ToolStripMenuItem attendanceToolStripMenuItem;
        private ToolStripMenuItem markAttendanceToolStripMenuItem;
        private ToolStripMenuItem feesToolStripMenuItem;
        private ToolStripMenuItem manageFeesToolStripMenuItem;
        private ToolStripMenuItem manageSubjectsToolStripMenuItem;
        private ToolStripMenuItem manageSubjectsToolStripMenuItem1;
        private ToolStripMenuItem manageTimetableToolStripMenuItem;
        private ToolStripMenuItem examinationToolStripMenuItem;
        private ToolStripMenuItem manageStudentsResultsToolStripMenuItem;
    }
}