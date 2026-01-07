//FeeForm.cs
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
    public partial class FeeForm : Form
    {
        public FeeForm()
        {
            InitializeComponent();
        }
        private void RefreshGrid()
        {
            dgFeeform.AutoGenerateColumns = true;
            dgFeeform.DataSource = DBConnection.GetFeeRecord();
        }
        private void FeeForm_Load(object sender, EventArgs e)
        {
            int w = Screen.PrimaryScreen.Bounds.Width;
            int h = Screen.PrimaryScreen.Bounds.Height;

            this.Location = new Point(0, 0);

            this.Size = new Size(w, h);
            RefreshGrid();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtRollno_TextChanged(object sender, EventArgs e)
        {
            if (txtRollno.Text.Length < 3) return;

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"
            SELECT c.ClassName, c.Amount
            FROM Students s
            INNER JOIN Classes c ON s.ClassID = c.ClassID
            WHERE s.RollNo = @RollNo";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@RollNo", txtRollno.Text.Trim());

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lblfeeinput.Text = dr["Amount"].ToString();
                }
                dr.Close();
            }
        }


        private void lblfeeinput_Click(object sender, EventArgs e)
        {

        }

        private void txtMisc_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtfine_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtdiscount_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public void ClearFields()
        {
            txtRollno.Clear();
            txtMisc.Clear();
            txtfine.Clear();
            txtdiscount.Clear();
            cmbMonth.SelectedIndex = -1;
            txtRollno.Focus();
        }
        private void btnPay_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRollno.Text))
            {
                MessageBox.Show("Enter Roll Number");
                return;
            }

            if (cmbMonth.SelectedIndex == -1)
            {
                MessageBox.Show("Select Month");
                return;
            }

            Fee fee = new Fee();
            fee.RollNo = txtRollno.Text.Trim();
            fee.Month_deposit = cmbMonth.Text;

            fee.Misc = string.IsNullOrEmpty(txtMisc.Text) ? 0 : Convert.ToDecimal(txtMisc.Text);
            fee.Fine = string.IsNullOrEmpty(txtfine.Text) ? 0 : Convert.ToDecimal(txtfine.Text);
            fee.Discount = string.IsNullOrEmpty(txtdiscount.Text) ? 0 : Convert.ToDecimal(txtdiscount.Text);

            if (FeeDAL.PayFee(fee))
            {
                //MessageBox.Show("Fee Paid Successfully");
                RefreshGrid();
                ClearFields();
                lblfeeinput.Text = "";
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
