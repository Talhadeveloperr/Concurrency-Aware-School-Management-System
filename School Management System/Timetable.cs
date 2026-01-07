using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
namespace School_Management_System
{
    public partial class Timetable : Form
    {
        public Timetable()
        {
            InitializeComponent();
        }
        private void RefreshGrid()
        {
            dgAttendance.AutoGenerateColumns = true;
            dgAttendance.DataSource = DBConnection.GetTimetable();
        }
        public void CLearFields()
        {
            cmballclasses.SelectedIndex = -1;
            cmblectureslots.SelectedIndex = -1;
            cmbcurrentcourses.SelectedIndex = -1;
            cmballdays.SelectedIndex = -1;
        }  
        private void Timetable_Load(object sender, EventArgs e)
        {
            int w = Screen.PrimaryScreen.Bounds.Width;
            int h = Screen.PrimaryScreen.Bounds.Height;

            this.Location = new Point(0, 0);

            this.Size = new Size(w, h);
            RefreshGrid();
            LoadClasses();
            LoadLectureSlots();
            CLearFields();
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

            cmballclasses.DataSource = dt;
            cmballclasses.DisplayMember = "ClassName";
            cmballclasses.ValueMember = "ClassID";
        }
        private void LoadCurrentCourses(int classId)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"
        SELECT 
            cs.ClassSubjectID,
            s.SubjectName
        FROM ClassSubjects cs
        INNER JOIN Subjects s ON cs.SubjectID = s.SubjectID
        WHERE cs.ClassID = @ClassID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ClassID", classId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            cmbcurrentcourses.DataSource = dt;
            cmbcurrentcourses.DisplayMember = "SubjectName";
            cmbcurrentcourses.ValueMember = "ClassSubjectID";
        }
        public void LoadLectureSlots()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = "SELECT SlotID, LectureNo FROM LectureSlots";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            cmblectureslots.DataSource = dt;
            cmblectureslots.DisplayMember = "LectureNo";
            cmblectureslots.ValueMember = "SlotID";
        }

        private void dgAttendance_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmballclasses_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmblectureslots_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbcurrentcourses_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmballdays_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btncurrentclassattendance_Click(object sender, EventArgs e)
        {
            if (cmballclasses.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a class.");
                return;
            }

            int classId = Convert.ToInt32(cmballclasses.SelectedValue);

            DataTable timetable = TimetableDAL.GetTimetableByClass(classId);

            if (timetable.Rows.Count > 0)
            {
                dgAttendance.AutoGenerateColumns = true;
                dgAttendance.DataSource = timetable;
            }
            else
            {
                MessageBox.Show("No timetable found for selected class.");
                dgAttendance.DataSource = null;
            }

            CLearFields();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmballclasses.SelectedIndex == -1 ||
                cmbcurrentcourses.SelectedIndex == -1 ||
                cmballdays.SelectedIndex == -1 ||
                cmblectureslots.SelectedIndex == -1)
            {
                MessageBox.Show("Please select all fields.");
                return;
            }

            int classId = Convert.ToInt32(cmballclasses.SelectedValue);
            int classSubjectId = Convert.ToInt32(cmbcurrentcourses.SelectedValue);

            // Convert ClassSubjectID to actual SubjectID
            int subjectId = TimetableDAL.GetSubjectIDFromClassSubject(classSubjectId, classId);
            if (subjectId == 0)
            {
                MessageBox.Show("No subject found for the selected class.");
                return;
            }

            Timetableclass entry = new Timetableclass
            {
                ClassID = classId,
                SubjectID = subjectId,
                SlotID = Convert.ToInt32(cmblectureslots.SelectedValue),
                Day_Name = cmballdays.SelectedItem.ToString()
            };

            if (TimetableDAL.UpdateTimetable(entry))
            {
                //MessageBox.Show("Timetable updated successfully.");
                RefreshGrid();
                CLearFields();
            }
            else
            {
                MessageBox.Show("Teacher clash or no teacher assigned for this subject.");
            }
        }



        private void cmballclasses_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmballclasses.SelectedValue != null)
            {
                int classId = Convert.ToInt32(cmballclasses.SelectedValue);
                LoadCurrentCourses(classId);
                cmbcurrentcourses.SelectedIndex = -1;
            }
        }

        private void lblteachernameofcourse_Click(object sender, EventArgs e)
        {
            

        }

        private void cmbcurrentcourses_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmballclasses.SelectedIndex == -1 || cmbcurrentcourses.SelectedIndex == -1)
            {
                lblteachernameofcourse.Text = "No teacher assigned";
                lblteachernameofcourse.ForeColor = Color.Red;
                return;
            }

            int classId = Convert.ToInt32(cmballclasses.SelectedValue);

            // Get SubjectID from ClassSubjects table
            int classSubjectId = Convert.ToInt32(cmbcurrentcourses.SelectedValue);
            int subjectId = TimetableDAL.GetSubjectIDFromClassSubject(classSubjectId, classId);

            if (subjectId == 0)
            {
                lblteachernameofcourse.Text = "No teacher assigned";
                lblteachernameofcourse.ForeColor = Color.Red;
                return;
            }

            string teacherName = TimetableDAL.GetTeacherNameByClassAndSubject(classId, subjectId);

            if (string.IsNullOrEmpty(teacherName))
            {
                lblteachernameofcourse.Text = "No teacher assigned";
                lblteachernameofcourse.ForeColor = Color.Red;
            }
            else
            {
                lblteachernameofcourse.Text = teacherName;
                lblteachernameofcourse.ForeColor = Color.Black;
            }
        }


    }
}
