//ClassSubjects.cs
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
    public partial class ClassSubjects : Form
    {
        public ClassSubjects()
        {
            InitializeComponent();
        }
        private void RefreshGrid()
        {
            dgclasscourses.AutoGenerateColumns = true;
            dgclasscourses.DataSource = DBConnection.GetClassSubjects();

        }
        private void ClassSubjects_Load(object sender, EventArgs e)
        {
            int w = Screen.PrimaryScreen.Bounds.Width;
            int h = Screen.PrimaryScreen.Bounds.Height;

            this.Location = new Point(0, 0);

            this.Size = new Size(w, h);
            RefreshGrid();
            LoadClasses();
            LoadAllCourses();
            ClearAll();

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

            cmbClasses.DataSource = dt;
            cmbClasses.DisplayMember = "ClassName";
            cmbClasses.ValueMember = "ClassID";
        }
        public void ClearAll()
        {
            cmbClasses.SelectedIndex = -1;
            cmballcourses.SelectedIndex = -1;
            cmbCurrentcourses.SelectedIndex = -1;
            cmbClasses.Focus();
        }

        private void dgclasscourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbClasses_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }


        private void cmbCurrentcourses_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmballcourses_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAddcourse_Click(object sender, EventArgs e)
        {
            if (cmbClasses.SelectedValue == null || cmballcourses.SelectedValue == null)
            {
                MessageBox.Show("Please select class and course.");
                return;
            }

            ClassSub classSub = new ClassSub
            {
                ClassID = Convert.ToInt32(cmbClasses.SelectedValue),
                SubjectID = Convert.ToInt32(cmballcourses.SelectedValue)
            };

            if (ClassSubjectsDAL.AddClassSubject(classSub))
            {
                //MessageBox.Show("Course added to class successfully.");

                
                LoadCurrentCourses(classSub.ClassID);
                ClearAll();
                RefreshGrid();

            }
            else
            {
                MessageBox.Show("Failed to add course to class.");
            }
        }


        private void btnremovecourse_Click(object sender, EventArgs e)
        {
            if (cmbClasses.SelectedValue == null || cmbCurrentcourses.SelectedValue == null)
            {
                MessageBox.Show("Please select class and course.");
                return;
            }

            ClassSub classSub = new ClassSub
            {
                ClassID = Convert.ToInt32(cmbClasses.SelectedValue),
                ClassSubjectID = Convert.ToInt32(cmbCurrentcourses.SelectedValue)
            };

            if (ClassSubjectsDAL.DeleteClassSubject(classSub))
            {
               // MessageBox.Show("Course Deleted successfully.");

                
                LoadCurrentCourses(classSub.ClassID);
                ClearAll();
                RefreshGrid();

            }
            else
            {
                MessageBox.Show("Failed to Delete course.");
            }

        }

        private void cmbCurrentcourses_SelectionChangeCommitted(object sender, EventArgs e)
        {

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

            cmbCurrentcourses.DataSource = dt;
            cmbCurrentcourses.DisplayMember = "SubjectName";
            cmbCurrentcourses.ValueMember = "ClassSubjectID";
        }

        private void cmbClasses_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int classId = Convert.ToInt32(cmbClasses.SelectedValue);
            LoadCurrentCourses(classId);
            cmbCurrentcourses.SelectedIndex = -1;
        }
    }
}
