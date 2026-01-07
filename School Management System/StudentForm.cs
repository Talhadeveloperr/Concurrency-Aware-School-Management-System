//StudentForm.cs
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
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
        }
        private void RefreshGrid()
        {
            dgStudentform.AutoGenerateColumns = false;
            dgStudentform.DataSource = DBConnection.GetStudents();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            int w = Screen.PrimaryScreen.Bounds.Width;
            int h = Screen.PrimaryScreen.Bounds.Height;

            this.Location = new Point(0, 0);

            this.Size = new Size(w, h);
            LoadClasses();
            RefreshGrid();
            cmbClass.SelectedIndex = -1;
        }

        private void dgStudentform_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtrollno.Text))
            {
                MessageBox.Show("Please enter Roll No to update.");
                return;
            }

            Student s = new Student();
            s.RollNo = txtrollno.Text.Trim();

            
            s.Name = txtname.Text.Trim();
            // Phone
            if (!string.IsNullOrWhiteSpace(txtPhoneno.Text))
            {
                string phonePattern = @"^03[0-9]{2}-[0-9]{7}$";
                if (!Regex.IsMatch(txtPhoneno.Text.Trim(), phonePattern))
                {
                    MessageBox.Show("Invalid Phone Number. Format must be 03XX-XXXXXXX.");
                    return;
                }
                s.Phone = txtPhoneno.Text.Trim();
            }

            // Gender
            if (cmbGender.SelectedIndex != -1)
            {
                s.Gender = cmbGender.Text;
            }

            // Class
            if (cmbClass.SelectedIndex != -1)
            {
                s.ClassID = Convert.ToInt32(cmbClass.SelectedValue);
            }

            // Address
            if (!string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                s.H_Address = txtAddress.Text.Trim();
            }

            if (StudentDAL.UpdateStudent(s))
            {
                //MessageBox.Show("Student updated successfully.");
                RefreshGrid();
                clearFields();
                txtrollno.Focus();
            }
            else
            {
                RefreshGrid();
                MessageBox.Show("Error updating student.");
            }
        }


        private void txtrollno_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhoneno_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbClass_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbGender_SelectedIndexChanged(object sender, EventArgs e)
        {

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

            cmbClass.DataSource = dt;
            cmbClass.DisplayMember = "ClassName";
            cmbClass.ValueMember = "ClassID";
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbClass.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a class.");
                return;
            }
            if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a gender .");
            }
            if (string.IsNullOrWhiteSpace(txtrollno.Text) || string.IsNullOrWhiteSpace(txtname.Text) ||
                string.IsNullOrWhiteSpace(txtPhoneno.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            string namePattern = @"^[A-Z][a-zA-Z]*$";
            


            string phonePattern = @"^03[0-9]{2}-[0-9]{7}$";
            if (!Regex.IsMatch(txtPhoneno.Text.Trim(), phonePattern))
            {
                MessageBox.Show("Invalid Phone Number. Format must be 03XX-XXXXXXX.");

                return;
            }
            Student s = new Student();
            s.RollNo = txtrollno.Text;
            s.Name = txtname.Text;
            s.ClassID = Convert.ToInt32(cmbClass.SelectedValue);
            s.Gender = cmbGender.Text;
            s.Phone = txtPhoneno.Text;
            s.H_Address = txtAddress.Text;


            if (StudentDAL.InsertStudent(s))
            {
                //MessageBox.Show("Student Added Successfully");
                RefreshGrid();
                clearFields();
                txtrollno.Focus();
            }
            else
            {
                RefreshGrid();
                MessageBox.Show("Error adding student.");
            }


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtrollno.Text))
            {
                MessageBox.Show("Please enter the Roll No of the student to delete.");
                return;
            }
            Student s = new Student();
            s.RollNo = txtrollno.Text.ToString();

            if (StudentDAL.DeleteStudent(s.RollNo))
            {
                //MessageBox.Show("Student Deleted Successfully");
                RefreshGrid();
                clearFields();
                txtrollno.Focus();
            }
            else
            {
                RefreshGrid();
                MessageBox.Show("Error Deleting Student");
            }
        }
        public void clearFields()
        {
            txtrollno.Text = "";
            txtname.Text = "";
            cmbClass.SelectedIndex = -1;
            cmbGender.SelectedIndex = -1;
            txtPhoneno.Text = "";
            txtAddress.Text = "";
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            RefreshGrid();
            clearFields();
            txtrollno.Focus();
        }

        private void cmbClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbClass.SelectedValue == null)
                return;

            int classId = Convert.ToInt32(cmbClass.SelectedValue);
            string prefix = GetRollPrefix(classId);
            string nextRollNo;

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"
            SELECT MAX(RollNo)
            FROM Students
            WHERE ClassID = @ClassID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ClassID", classId);

                object result = cmd.ExecuteScalar();

                if (result == DBNull.Value || result == null)
                {
                   
                    nextRollNo = prefix + "01";
                }
                else
                {
                    string lastRollNo = result.ToString();   

                    
                    string numericPart = lastRollNo.Substring(prefix.Length);

                    int number = int.Parse(numericPart);
                    number++;

                    
                    nextRollNo = prefix + number.ToString("D4");
                }
            }

            txtrollno.Text = nextRollNo;
        }

        private string GetRollPrefix(int classId)
        {
            
           // string yearSuffix = DateTime.Now.Year.ToString().Substring(2);

            string classPrefix;

            switch (classId)
            {
                case 1: classPrefix = "A"; break;
                case 2: classPrefix = "T"; break;
                case 3: classPrefix = "Th"; break;
                case 5: classPrefix = "F"; break;
                case 6: classPrefix = "Si"; break;
                case 7: classPrefix = "S"; break;
                case 8: classPrefix = "E"; break;
                case 9: classPrefix = "N"; break;
                case 10: classPrefix = "D"; break;
                default: classPrefix = "Z"; break;
            }


            //return classPrefix + yearSuffix;
            return classPrefix;
        }


    }
}
