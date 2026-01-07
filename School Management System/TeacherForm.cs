//TeacherForm.cs
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace School_Management_System
{
    public partial class TeacherForm : Form
    {
        public TeacherForm()
        {
            InitializeComponent();
        }
        private void RefreshGrid()
        {
            dgTeacher.AutoGenerateColumns = true;
            dgTeacher.DataSource = DBConnection.GetTeachers();
        }
        private void TeacherForm_Load(object sender, EventArgs e)
        { 
            int w = Screen.PrimaryScreen.Bounds.Width;
            int h = Screen.PrimaryScreen.Bounds.Height;

            this.Location = new Point(0, 0);

            this.Size = new Size(w, h);
            RefreshGrid();
            txtTeachername.Focus();
        }
        public void ClearFields()
        {
            txtTeachername.Clear();
            cmbGender.SelectedIndex = -1;
            txtphone.Clear();
            txtemail.Clear();
            txtaddress.Clear();
        }

        private void dgTeacher_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtTeachername_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbGender_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtphone_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtemail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtaddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a gender ");
            }
            if (string.IsNullOrWhiteSpace(txtTeachername.Text) || (string.IsNullOrWhiteSpace(txtphone.Text) ||
                string.IsNullOrWhiteSpace(txtemail.Text) || string.IsNullOrWhiteSpace(txtaddress.Text)))
            {
                MessageBox.Show("Please enter all fields ");
                
                
                return;
            }

            string namePattern = @"^[A-Z][a-zA-Z]*$";
            
            string phonePattern = @"^03[0-9]{2}-[0-9]{7}$";
            if (!Regex.IsMatch(txtphone.Text.Trim(), phonePattern))
            {
                MessageBox.Show("Invalid Phone Number. Format must be 03XX-XXXXXXX.");

                return;
            }
            string emailPattern = @"^[\w\.-]+@[\w}+.[a-z]{2,}$";
            if (!Regex.IsMatch(txtemail.Text.Trim(), emailPattern))
            {
                MessageBox.Show("Invalid Email Address.");
                txtemail.Focus();
                return;
            }
            Teacher t = new Teacher
            {
                TeacherName = txtTeachername.Text.Trim(),
                Gender = cmbGender.Text,
                Phone = txtphone.Text.Trim(),
                Email = txtemail.Text.Trim(),
                H_Address = txtaddress.Text.Trim(),
                StatusNow = "Active"
            };
            if (TeacherDAL.AddTeacher(t))
            {
                //MessageBox.Show("Teacher added successfully.");
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Error adding teacher.");
            }


            ClearFields();
            txtTeachername.Focus();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTeachername.Text))
            {
                MessageBox.Show("Please enter Teacher Name to update.");
                return;
            }

            Teacher t = new Teacher();
            t.TeacherName = txtTeachername.Text.Trim();

            // Phone
            if (!string.IsNullOrWhiteSpace(txtphone.Text))
            {
                string phonePattern = @"^03[0-9]{2}-[0-9]{7}$";
                if (!Regex.IsMatch(txtphone.Text.Trim(), phonePattern))
                {
                    MessageBox.Show("Invalid Phone Number. Format must be 03XX-XXXXXXX.");
                    return;
                }
                t.Phone = txtphone.Text.Trim();
            }

            // Gender
            if (cmbGender.SelectedIndex != -1)
            {
                t.Gender = cmbGender.Text;
            }

            // Email
            if (!string.IsNullOrWhiteSpace(txtemail.Text))
            {
                string emailPattern = @"^[\w\.-]+@[\w\.-]+\.[a-zA-Z]{2,}$";
                if (!Regex.IsMatch(txtemail.Text.Trim(), emailPattern))
                {
                    MessageBox.Show("Invalid Email Address.");
                    return;
                }
                t.Email = txtemail.Text.Trim();
            }

            // Address
            if (!string.IsNullOrWhiteSpace(txtaddress.Text))
            {
                t.H_Address = txtaddress.Text.Trim();
            }

            if (TeacherDAL.UpdateTeacher(t))
            {
                //MessageBox.Show("Teacher updated successfully.");
                RefreshGrid();
                ClearFields();
                txtTeachername.Focus();
            }
            else
            {
                MessageBox.Show("Error updating teacher.");
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTeachername.Text) || (string.IsNullOrWhiteSpace(txtphone.Text) ))
            {
                MessageBox.Show("Please enter Taecher name and Phone No to delete  ");


                return;
            }
            string phonePattern = @"^03[0-9]{2}-[0-9]{7}$";
            if (!Regex.IsMatch(txtphone.Text.Trim(), phonePattern))
            {
                MessageBox.Show("Invalid Phone Number. Format must be 03XX-XXXXXXX.");

                return;
            }
            Teacher t = new Teacher
            {
                TeacherName = txtTeachername.Text.Trim(),
                Phone = txtphone.Text.Trim()
            };
            if (TeacherDAL.DeleteTeacher(t))
            {
                //MessageBox.Show("Teacher deleted successfully.");
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Error deleting teacher.");
            }
            ClearFields();
            txtTeachername.Focus();

        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
            txtTeachername.Focus();
        }
    }
}
