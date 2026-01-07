//AttendanceForm.cs
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace School_Management_System
{
    public partial class AttendanceForm : Form
    {
        public AttendanceForm()
        {
            InitializeComponent();
        }
        private void RefreshGrid()
        {
            dgattendance.AutoGenerateColumns = true;
            dgattendance.DataSource = DBConnection.AddAttendance();
            LoadClasses();
        }
        public void ClearFields()
        {
            cmbclass.SelectedIndex = -1;
            dtpattendance.Value = DateTime.Now;
            cmbselectstudent.SelectedIndex = -1;
            chkpresent.Checked = false;
            chkabsent.Checked = false;
        }
        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            int w = Screen.PrimaryScreen.Bounds.Width;
            int h = Screen.PrimaryScreen.Bounds.Height;

            this.Location = new Point(0, 0);

            this.Size = new Size(w, h);
            RefreshGrid();
            cmbclass.SelectedIndex = -1;
        }
        private void LoadClasses()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = "SELECT ClassID, ClassName FROM Classes";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }

            cmbclass.DataSource = dt;
            cmbclass.DisplayMember = "ClassName";
            cmbclass.ValueMember = "ClassID";
        }
        private void dgattendance_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbclass_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtpattendance_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnLoadStudents_Click(object sender, EventArgs e)
        {
            if (cmbclass.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a class.");
                return;
            }

            int classId = Convert.ToInt32(cmbclass.SelectedValue);
            DateTime attDate = dtpattendance.Value.Date;

            DataTable dt = AttendanceDAL.LoadStudents(classId, attDate);

            if (dt.Rows.Count > 0)
            {
                dgattendance.DataSource = dt;
                cmbselectstudent.DataSource = dt;
                cmbselectstudent.DisplayMember = "Name";
                cmbselectstudent.ValueMember = "RollNo";
            }
            else
            {
                MessageBox.Show("No students found for this class.");
            }
        }


        private void cmbselectstudent_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void chkpresent_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkpresent.Checked) return;

            chkabsent.Checked = false;  

            MarkAttendance("Present");
        }


        private void chkabsent_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkabsent.Checked) return;

            chkpresent.Checked = false; 

            MarkAttendance("Absent");
        }
        private void MarkAttendance(string status)
        {
            if (cmbclass.SelectedValue == null || cmbselectstudent.SelectedValue == null)
            {
                MessageBox.Show("Please select class and student.");
                return;
            }

            int classId = Convert.ToInt32(cmbclass.SelectedValue);
            DateTime attDate = dtpattendance.Value.Date;
            string rollNo = cmbselectstudent.SelectedValue.ToString();

            AttendanceDAL.MarkAttendance(classId, rollNo, attDate, status);

            dgattendance.DataSource = AttendanceDAL.LoadStudents(classId, attDate);
        }


        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
            cmbclass.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbclass.SelectedValue == null || cmbselectstudent.SelectedValue == null)
            {
                MessageBox.Show("Please select class and student.");
                return;
            }
            int classId = Convert.ToInt32(cmbclass.SelectedValue);
            DateTime attDate = dtpattendance.Value.Date;

            if (AttendanceDAL.SaveAttendance(dgattendance, classId, attDate))
            {
                //MessageBox.Show("Attendance saved successfully.");
                RefreshGrid();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Error saving attendance.");
            }
        }

        private void btnloadattendanceperstudent_Click(object sender, EventArgs e)
        {
            if (cmbclass.SelectedValue == null || cmbselectstudent.SelectedValue == null)
            {
                MessageBox.Show("Please select class and student.");
                return;
            }

            int classId = Convert.ToInt32(cmbclass.SelectedValue);
            string rollNo = cmbselectstudent.SelectedValue.ToString();

            int month = dtpattendance.Value.Month;
            int year = dtpattendance.Value.Year;

            DataTable dt = AttendanceDAL.LoadAttendancePerStudent(classId, rollNo, month, year);

            if (dt.Rows.Count > 0)
            {
                dgattendance.DataSource = dt;
                //MessageBox.Show("Attendance loaded successfully.");
            }
            else
            {
                MessageBox.Show("No attendance found for this month.");
                dgattendance.DataSource = null;
            }
        }

    }
}
