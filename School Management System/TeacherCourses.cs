//TeacherCourses.cs
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Text.RegularExpressions;

namespace School_Management_System
{
    public partial class TeacherCourses : Form
    {
        public TeacherCourses()
        {
            InitializeComponent();
        }
        public void RefreshGrid()
        {
            dgTeacherCourses.AutoGenerateColumns = true;
            dgTeacherCourses.DataSource = DBConnection.GetTeacherCourses();
        }

        private void TeacherCourses_Load(object sender, EventArgs e)
        {
            int w = Screen.PrimaryScreen.Bounds.Width;
            int h = Screen.PrimaryScreen.Bounds.Height;

            this.Location = new Point(0, 0);

            this.Size = new Size(w, h);
            RefreshGrid();
            LoadTeachers();
            LoadAllCourses();
            LoadClasses();
            ClearAll();
            cmbTeachers.Focus();
        }
        public void LoadAllCourses()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = "SELECT SubjectID, SubjectName FROM Subjects ORDER BY SubjectName";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }

            cmballcourses.DataSource = dt;
            cmballcourses.DisplayMember = "SubjectName";
            cmballcourses.ValueMember = "SubjectID";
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
        private void LoadTeachers()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = "SELECT TeacherID, TeacherName FROM Teachers";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            cmbTeachers.DataSource = dt;
            cmbTeachers.DisplayMember = "TeacherName";
            cmbTeachers.ValueMember = "TeacherID";
        }
        private void LoadCurrentCourses(int teacherId, int classId)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"
SELECT 
    ts.TeacherSubjectID,
    s.SubjectName
FROM TeacherSubjects ts
INNER JOIN Subjects s ON ts.SubjectID = s.SubjectID
INNER JOIN ClassSubjects cs ON cs.SubjectID = ts.SubjectID AND cs.ClassID = ts.ClassID
WHERE ts.TeacherID = @TeacherID
  AND ts.ClassID = @ClassID
ORDER BY s.SubjectName";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@TeacherID", teacherId);
                    cmd.Parameters.AddWithValue("@ClassID", classId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            cmbcurrentcourses.DataSource = dt;
            cmbcurrentcourses.DisplayMember = "SubjectName";
            cmbcurrentcourses.ValueMember = "TeacherSubjectID";
        }

        private void LoadCurrentClassCourses(int classId)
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

            cmballcourses.DataSource = dt;
            cmballcourses.DisplayMember = "SubjectName";
            cmballcourses.ValueMember = "ClassSubjectID";
        }
        private void LoadCurrentClasses(int teacherId)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"
            SELECT DISTINCT 
                c.ClassID,
                c.ClassName
            FROM TeacherSubjects ts
            INNER JOIN Classes c ON ts.ClassID = c.ClassID
            WHERE ts.TeacherID = @TeacherID
            ORDER BY c.ClassName";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TeacherID", teacherId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            cmbcurrentclasses.DataSource = dt;
            cmbcurrentclasses.DisplayMember = "ClassName";
            cmbcurrentclasses.ValueMember = "ClassID";
        }

        public void ClearAll()
        {
            cmbTeachers.SelectedIndex = -1;
            cmbcurrentclasses.SelectedIndex = -1;
            cmbcurrentcourses.SelectedIndex = -1;
            cmballclasses.SelectedIndex = -1;
            cmballcourses.SelectedIndex = -1;
            cmbTeachers.Focus();
        }
        private void Class_Click(object sender, EventArgs e)
        {

        }

        private void cmbTeachers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbcurrentclasses_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbcurrentcourses_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmballclasses_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmballcourses_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (cmbTeachers.SelectedValue == null ||
                cmballclasses.SelectedValue == null ||
                cmballcourses.SelectedValue == null)
            {
                MessageBox.Show("Please select teacher, class, and course.");
                return;
            }

            int classId = Convert.ToInt32(cmballclasses.SelectedValue);
            int classSubjectId = Convert.ToInt32(cmballcourses.SelectedValue);

            // Get the SubjectID from ClassSubjects table
            int subjectId;
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string getSubQuery = "SELECT SubjectID FROM ClassSubjects WHERE ClassSubjectID = @ClassSubjectID AND ClassID = @ClassID";
                using (SqlCommand cmd = new SqlCommand(getSubQuery, con))
                {
                    cmd.Parameters.AddWithValue("@ClassSubjectID", classSubjectId);
                    cmd.Parameters.AddWithValue("@ClassID", classId);
                    object result = cmd.ExecuteScalar();
                    if (result == null)
                    {
                        MessageBox.Show("Selected course does not belong to the selected class.");
                        return;
                    }
                    subjectId = Convert.ToInt32(result);
                }
            }

            TeacherCourse tc = new TeacherCourse
            {
                TeacherID = Convert.ToInt32(cmbTeachers.SelectedValue),
                ClassID = classId,
                SubjectID = subjectId
            };

            if (TeacherCoursesDAL.AddCourse(tc))
            {
               // MessageBox.Show("Course assigned to teacher successfully.");

                LoadCurrentCourses(tc.TeacherID, tc.ClassID);   
                RefreshGrid();
                ClearAll();
            }
            else
            {
                MessageBox.Show("Failed to assign course.");
            }
        }


        private void btnremove_Click(object sender, EventArgs e)
        {
            if (cmbcurrentcourses.SelectedValue == null)
            {
                MessageBox.Show("Please select a course to remove.");
                return;
            }

            int teacherSubjectId = Convert.ToInt32(cmbcurrentcourses.SelectedValue);

            if (TeacherCoursesDAL.DeleteCourse(teacherSubjectId))
            {
                //MessageBox.Show("Course removed successfully.");

                int teacherId = Convert.ToInt32(cmbTeachers.SelectedValue);
                int classId = Convert.ToInt32(cmbcurrentclasses.SelectedValue);

                LoadCurrentCourses(teacherId, classId); 
                RefreshGrid();
                ClearAll();
            }
            else
            {
                MessageBox.Show("Failed to remove course.");
            }
        }


        private void cmbTeachers_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbTeachers.SelectedValue == null) return;

            int teacherId = Convert.ToInt32(cmbTeachers.SelectedValue);
            LoadCurrentClasses(teacherId);
            cmbcurrentclasses.SelectedIndex = -1;


        }


        private void cmbcurrentclasses_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbTeachers.SelectedValue == null || cmbcurrentclasses.SelectedValue == null)
                return;

            int teacherId = Convert.ToInt32(cmbTeachers.SelectedValue);
            int classId = Convert.ToInt32(cmbcurrentclasses.SelectedValue);

            LoadCurrentCourses(teacherId, classId);
            cmbcurrentcourses.SelectedIndex = -1;

        }

        private void cmballclasses_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmballclasses.SelectedValue != null)
            {
                int classId = Convert.ToInt32(cmballclasses.SelectedValue);
                LoadCurrentClassCourses(classId);
                cmballcourses.SelectedIndex = -1;
            }
        }
    }
}
