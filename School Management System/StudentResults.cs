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
    public partial class StudentResults : Form
    {
        public StudentResults()
        {
            InitializeComponent();
        }
        public void RefreshGrid()
        {
            dgstudentresult.AutoGenerateColumns = true;
            dgstudentresult.DataSource = DBConnection.GetStudentResults();
        }
        public void CLearFields()
        {
            cmballclasses.SelectedIndex = -1;
            cmballstudents.SelectedIndex = -1;
            cmballterms.SelectedIndex = -1;
            cmbgrading.SelectedIndex = -1;
            cmballsubjects.SelectedIndex = -1;
            txttotalmarks.Clear();
            txtobtainedmarks.Clear();
            cmbcurrentmonths.SelectedIndex=-1;
        }   
        private void StudentResults_Load(object sender, EventArgs e)
        {
            int w = Screen.PrimaryScreen.Bounds.Width;
            int h = Screen.PrimaryScreen.Bounds.Height;

            this.Location = new Point(0, 0);

            this.Size = new Size(w, h);
            RefreshGrid();
            LoadClasses();
            LoadTerms();
            LoadGrading();
            LoadMonths();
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
        public void LoadTerms()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"
            SELECT TermID, TermName
            FROM Terms
            ORDER BY TermID";

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    da.Fill(dt);
                }
            }

            cmballterms.DataSource = dt;
            cmballterms.DisplayMember = "TermName";
            cmballterms.ValueMember = "TermID";
            cmballterms.SelectedIndex = -1;
        }

        public void LoadGrading()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"
            SELECT GradingTypeID, GradingTypeName
            FROM GradingTypes
            ORDER BY GradingTypeID";

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    da.Fill(dt);
                }
            }

            cmbgrading.DataSource = dt;
            cmbgrading.DisplayMember = "GradingTypeName";
            cmbgrading.ValueMember = "GradingTypeID";
            cmbgrading.SelectedIndex = -1;
        }

        public void LoadMonths()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"
            SELECT MonthID, Month_Name
            FROM Months
            ORDER BY MonthID";

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    da.Fill(dt);
                }
            }

            cmbcurrentmonths.DataSource = dt;
            cmbcurrentmonths.DisplayMember = "Month_Name";
            cmbcurrentmonths.ValueMember = "MonthID";
            cmbcurrentmonths.SelectedIndex = -1;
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

            cmballsubjects.DataSource = dt;
            cmballsubjects.DisplayMember = "SubjectName";
            cmballsubjects.ValueMember = "ClassSubjectID";
        }
        private void dgstudentresult_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmballclasses_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmballstudents_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmballterms_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbgrading_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmballsubjects_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txttotalmarks_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtobtainedmarks_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnloadresult_Click(object sender, EventArgs e)
        {
            if (cmballclasses.SelectedIndex == -1 ||
                cmballstudents.SelectedIndex == -1 ||
                cmballterms.SelectedIndex == -1 ||
                cmballsubjects.SelectedIndex == -1 ||
                cmbgrading.SelectedIndex == -1)
            {
                MessageBox.Show("Please select all required fields.");
                return;
            }

            int gradingTypeID = Convert.ToInt32(cmbgrading.SelectedValue);

            // CASE 1: Monthly grading 
            if (gradingTypeID == 1)
            {
                if (cmbcurrentmonths.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a month for monthly grading.");
                    return;
                }

                StudentResultclass student = new StudentResultclass
                {
                    RollNo = cmballstudents.SelectedValue.ToString(),
                    ClassID = Convert.ToInt32(cmballclasses.SelectedValue),
                    SubjectID = Convert.ToInt32(cmballsubjects.SelectedValue),
                    TermID = Convert.ToInt32(cmballterms.SelectedValue),
                    GradingTypeID = gradingTypeID,
                    MonthID = Convert.ToInt32(cmbcurrentmonths.SelectedValue)
                };

                dgstudentresult.AutoGenerateColumns = true;
                dgstudentresult.DataSource = DBConnection.LoadStudentResultsWithMonth(student);
                dgstudentresult.ClearSelection();
            }
            // CASE 2: Other grading 
            else
            {
                cmbcurrentmonths.SelectedIndex = -1;
                StudentResultclass student = new StudentResultclass
                {
                    RollNo = cmballstudents.SelectedValue.ToString(),
                    ClassID = Convert.ToInt32(cmballclasses.SelectedValue),
                    SubjectID = Convert.ToInt32(cmballsubjects.SelectedValue),
                    TermID = Convert.ToInt32(cmballterms.SelectedValue),
                    GradingTypeID = gradingTypeID
                };

                dgstudentresult.AutoGenerateColumns = true;
                dgstudentresult.DataSource = DBConnection.LoadStudentResultsWithoutMonth(student);
                dgstudentresult.ClearSelection();
            }
        }




        private void btndelete_Click(object sender, EventArgs e)
        {
            if (cmballclasses.SelectedIndex == -1 ||
                cmballstudents.SelectedIndex == -1 ||
                cmballterms.SelectedIndex == -1 ||
                cmbgrading.SelectedIndex == -1 ||
                cmballsubjects.SelectedIndex == -1 )
            {
                MessageBox.Show("Please select all required fields.");
                return;
            }

            

            

            StudentResultclass student = new StudentResultclass
            {
                RollNo = cmballstudents.SelectedValue.ToString(),
                ClassID = Convert.ToInt32(cmballclasses.SelectedValue),
                SubjectID = Convert.ToInt32(cmballsubjects.SelectedValue),
                TermID = Convert.ToInt32(cmballterms.SelectedValue),
                GradingTypeID = Convert.ToInt32(cmbgrading.SelectedValue),
                MonthID = Convert.ToInt32(cmbcurrentmonths.SelectedValue)
                
            };

            if (StudentResultDAL.DeleteResult(student))
            {
                //MessageBox.Show("Result deleted successfully.");
                RefreshGrid();
                CLearFields();
            }
            else
            {
                MessageBox.Show("Error Deleting Result");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmballclasses.SelectedIndex == -1 ||
                cmballstudents.SelectedIndex == -1 ||
                cmballterms.SelectedIndex == -1 ||
                cmbgrading.SelectedIndex == -1 ||
                cmballsubjects.SelectedIndex == -1 ||
                txttotalmarks.Text.Trim() == "" ||
                txtobtainedmarks.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            decimal totalMarks = Convert.ToDecimal(txttotalmarks.Text);
            decimal obtainedMarks = Convert.ToDecimal(txtobtainedmarks.Text);

            if (obtainedMarks > totalMarks)
            {
                MessageBox.Show("Obtained marks cannot be greater than total marks.");
                return;
            }

            StudentResultclass student = new StudentResultclass
            {
                RollNo = cmballstudents.SelectedValue.ToString(),
                ClassID = Convert.ToInt32(cmballclasses.SelectedValue),
                SubjectID = Convert.ToInt32(cmballsubjects.SelectedValue),
                TermID = Convert.ToInt32(cmballterms.SelectedValue),
                GradingTypeID = Convert.ToInt32(cmbgrading.SelectedValue),
                MonthID = Convert.ToInt32(cmbcurrentmonths.SelectedValue),
                TotalMarks = totalMarks,
                ObtainedMarks = obtainedMarks
            };

            if (StudentResultDAL.AddResult(student))
            {
                //MessageBox.Show("Result saved successfully.");
                RefreshGrid();
                CLearFields();
            }
            else
            {
                MessageBox.Show("Result already exists or error occurred.");
            }
        }

        private void cmbcurrentmonths_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmballclasses_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmballclasses.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a class.");
                return;
            }

            int classId = Convert.ToInt32(cmballclasses.SelectedValue);

            DataTable students = StudentResultDAL.LoadStudents(classId);
            LoadCurrentCourses(classId);
            cmballstudents.DataSource = students;
            cmballstudents.DisplayMember = "Name";    
            cmballstudents.ValueMember = "RollNo";    
            cmballstudents.SelectedIndex = -1;
            cmballsubjects.SelectedIndex = -1;
        }


        private void cmballstudents_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }
    }
}
