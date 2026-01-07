// MainForm.cs
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_Management_System
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            int w = Screen.PrimaryScreen.Bounds.Width;
            int h = Screen.PrimaryScreen.Bounds.Height;

            this.Location = new Point(0, 0);

            this.Size = new Size(w, h);
        }

        private void studentToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageStudentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StudentForm obj = new StudentForm();
            obj.Show();
        }

        private void teacherToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageTeachersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TeacherForm obj = new TeacherForm();
            obj.Show();
        }

        private void manageClassesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClassForm obj = new ClassForm();
            obj.Show();
        }

        private void markAttendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AttendanceForm obj = new AttendanceForm();
            obj.Show();
        }

        private void manageFeesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FeeForm obj = new FeeForm();
            obj.Show();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void manageSubjectsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClassSubjects classSubjects = new ClassSubjects();
            classSubjects.Show();
        }

        private void manageSubjectsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            TeacherCourses teacherCourses = new TeacherCourses();
            teacherCourses.Show();
        }

        private void manageTimetableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Timetable timetable = new Timetable();
            timetable.Show();
        }

        private void manageStudentsResultsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StudentResults studentResults = new StudentResults();
            studentResults.Show();
        }
    }
}
