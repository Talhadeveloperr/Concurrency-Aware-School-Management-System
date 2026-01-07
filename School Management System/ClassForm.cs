//ClassForm.cs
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
    public partial class ClassForm : Form
    {
        public ClassForm()
        {
            InitializeComponent();
        }
        private void RefreshGrid()
        {
            dgclasses.AutoGenerateColumns = true;
            dgclasses.DataSource = DBConnection.GetClasses();
        }

        private void ClassForm_Load(object sender, EventArgs e)
        {
            int w = Screen.PrimaryScreen.Bounds.Width;
            int h = Screen.PrimaryScreen.Bounds.Height;

            this.Location = new Point(0, 0);

            this.Size = new Size(w, h);
            RefreshGrid();
        }

        private void dgclasses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbClasses_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtfee_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cmbClasses.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a class.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtfee.Text))
            {
                MessageBox.Show("Please enter a valid fee amount.");
                return;
            }
            ClassInfo classInfo = new ClassInfo();
            classInfo.ClassName=cmbClasses.Text;
            classInfo.Amount= string.IsNullOrEmpty(txtfee.Text) ? 0 : Convert.ToDecimal(txtfee.Text);
            if (ClassDAL.UpdateFee(classInfo.ClassName,classInfo.Amount))
            {
                //MessageBox.Show("Fee Updated Successfully!");
                RefreshGrid();
                ClearFields();
            }

        }
        public void ClearFields()
        {
            cmbClasses.SelectedIndex = -1;
            txtfee.Text = "";
        }
        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
