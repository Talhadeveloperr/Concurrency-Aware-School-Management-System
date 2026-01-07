namespace School_Management_System
{
    partial class FeeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgFeeform = new DataGridView();
            lblRollno = new Label();
            txtRollno = new TextBox();
            lblfee = new Label();
            lblfeeinput = new Label();
            lblmisc = new Label();
            txtMisc = new TextBox();
            lblfine = new Label();
            txtfine = new TextBox();
            lblDiscount = new Label();
            txtdiscount = new TextBox();
            lblmonth = new Label();
            cmbMonth = new ComboBox();
            btnPay = new Button();
            btnclear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgFeeform).BeginInit();
            SuspendLayout();
            // 
            // dgFeeform
            // 
            dgFeeform.BackgroundColor = Color.LightCoral;
            dgFeeform.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgFeeform.Location = new Point(899, 235);
            dgFeeform.Name = "dgFeeform";
            dgFeeform.RowHeadersWidth = 62;
            dgFeeform.Size = new Size(905, 573);
            dgFeeform.TabIndex = 0;
            // 
            // lblRollno
            // 
            lblRollno.BackColor = Color.Coral;
            lblRollno.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRollno.Location = new Point(65, 170);
            lblRollno.Name = "lblRollno";
            lblRollno.Size = new Size(107, 47);
            lblRollno.TabIndex = 1;
            lblRollno.Text = "Roll No";
            lblRollno.TextAlign = ContentAlignment.MiddleCenter;
            lblRollno.Click += label1_Click;
            // 
            // txtRollno
            // 
            txtRollno.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtRollno.Location = new Point(242, 176);
            txtRollno.Name = "txtRollno";
            txtRollno.Size = new Size(230, 42);
            txtRollno.TabIndex = 1;
            txtRollno.TextChanged += txtRollno_TextChanged;
            // 
            // lblfee
            // 
            lblfee.BackColor = Color.Coral;
            lblfee.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblfee.Location = new Point(65, 270);
            lblfee.Name = "lblfee";
            lblfee.Size = new Size(107, 47);
            lblfee.TabIndex = 2;
            lblfee.Text = "Fee";
            lblfee.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblfeeinput
            // 
            lblfeeinput.BackColor = Color.White;
            lblfeeinput.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblfeeinput.Location = new Point(242, 270);
            lblfeeinput.Name = "lblfeeinput";
            lblfeeinput.Size = new Size(230, 46);
            lblfeeinput.TabIndex = 3;
            lblfeeinput.TextAlign = ContentAlignment.MiddleCenter;
            lblfeeinput.Click += lblfeeinput_Click;
            // 
            // lblmisc
            // 
            lblmisc.BackColor = Color.Coral;
            lblmisc.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblmisc.Location = new Point(65, 373);
            lblmisc.Name = "lblmisc";
            lblmisc.Size = new Size(107, 42);
            lblmisc.TabIndex = 4;
            lblmisc.Text = "Misc";
            lblmisc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtMisc
            // 
            txtMisc.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtMisc.Location = new Point(242, 373);
            txtMisc.Name = "txtMisc";
            txtMisc.Size = new Size(225, 42);
            txtMisc.TabIndex = 2;
            txtMisc.TextChanged += txtMisc_TextChanged;
            // 
            // lblfine
            // 
            lblfine.BackColor = Color.Coral;
            lblfine.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblfine.Location = new Point(65, 468);
            lblfine.Name = "lblfine";
            lblfine.Size = new Size(107, 45);
            lblfine.TabIndex = 6;
            lblfine.Text = "Fine";
            lblfine.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtfine
            // 
            txtfine.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtfine.Location = new Point(247, 471);
            txtfine.Name = "txtfine";
            txtfine.Size = new Size(220, 42);
            txtfine.TabIndex = 3;
            txtfine.TextChanged += txtfine_TextChanged;
            // 
            // lblDiscount
            // 
            lblDiscount.BackColor = Color.Coral;
            lblDiscount.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDiscount.Location = new Point(65, 569);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(127, 49);
            lblDiscount.TabIndex = 8;
            lblDiscount.Text = "Discount";
            lblDiscount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtdiscount
            // 
            txtdiscount.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtdiscount.Location = new Point(247, 576);
            txtdiscount.Name = "txtdiscount";
            txtdiscount.Size = new Size(220, 42);
            txtdiscount.TabIndex = 4;
            txtdiscount.TextChanged += txtdiscount_TextChanged;
            // 
            // lblmonth
            // 
            lblmonth.BackColor = Color.Coral;
            lblmonth.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblmonth.Location = new Point(63, 664);
            lblmonth.Name = "lblmonth";
            lblmonth.Size = new Size(129, 49);
            lblmonth.TabIndex = 10;
            lblmonth.Text = "Month";
            lblmonth.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbMonth
            // 
            cmbMonth.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbMonth.FormattingEnabled = true;
            cmbMonth.Items.AddRange(new object[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" });
            cmbMonth.Location = new Point(253, 669);
            cmbMonth.Name = "cmbMonth";
            cmbMonth.Size = new Size(214, 44);
            cmbMonth.TabIndex = 5;
            cmbMonth.SelectedIndexChanged += cmbMonth_SelectedIndexChanged;
            // 
            // btnPay
            // 
            btnPay.BackColor = Color.OrangeRed;
            btnPay.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            btnPay.Location = new Point(60, 756);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(407, 68);
            btnPay.TabIndex = 6;
            btnPay.Text = "Pay Fee";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            // 
            // btnclear
            // 
            btnclear.BackColor = Color.Coral;
            btnclear.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnclear.Location = new Point(324, 846);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(143, 62);
            btnclear.TabIndex = 8;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = false;
            btnclear.Click += btnclear_Click;
            // 
            // FeeForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1924, 1050);
            Controls.Add(btnclear);
            Controls.Add(btnPay);
            Controls.Add(cmbMonth);
            Controls.Add(lblmonth);
            Controls.Add(txtdiscount);
            Controls.Add(lblDiscount);
            Controls.Add(txtfine);
            Controls.Add(lblfine);
            Controls.Add(txtMisc);
            Controls.Add(lblmisc);
            Controls.Add(lblfeeinput);
            Controls.Add(lblfee);
            Controls.Add(txtRollno);
            Controls.Add(lblRollno);
            Controls.Add(dgFeeform);
            Name = "FeeForm";
            Text = "FeeForm";
            Load += FeeForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgFeeform).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgFeeform;
        private Label lblRollno;
        private TextBox txtRollno;
        private Label lblfee;
        private Label lblfeeinput;
        private Label lblmisc;
        private TextBox txtMisc;
        private Label lblfine;
        private TextBox txtfine;
        private Label lblDiscount;
        private TextBox txtdiscount;
        private Label lblmonth;
        private ComboBox cmbMonth;
        private Button btnPay;
        private Button btnclear;
    }
}