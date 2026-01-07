namespace School_Management_System
{
    partial class TeacherForm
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
            dgTeacher = new DataGridView();
            lblteachername = new Label();
            txtTeachername = new TextBox();
            lblGender = new Label();
            cmbGender = new ComboBox();
            lblphone = new Label();
            txtphone = new TextBox();
            lblemail = new Label();
            txtemail = new TextBox();
            lbladdress = new Label();
            txtaddress = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnclear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgTeacher).BeginInit();
            SuspendLayout();
            // 
            // dgTeacher
            // 
            dgTeacher.BackgroundColor = Color.LightCoral;
            dgTeacher.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTeacher.Location = new Point(1010, 116);
            dgTeacher.Name = "dgTeacher";
            dgTeacher.RowHeadersWidth = 62;
            dgTeacher.Size = new Size(760, 699);
            dgTeacher.TabIndex = 0;
            dgTeacher.CellContentClick += dgTeacher_CellContentClick;
            // 
            // lblteachername
            // 
            lblteachername.BackColor = Color.Coral;
            lblteachername.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblteachername.Location = new Point(158, 128);
            lblteachername.Name = "lblteachername";
            lblteachername.Size = new Size(220, 48);
            lblteachername.TabIndex = 1;
            lblteachername.Text = "Teacher Name";
            lblteachername.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtTeachername
            // 
            txtTeachername.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            txtTeachername.Location = new Point(471, 129);
            txtTeachername.Name = "txtTeachername";
            txtTeachername.Size = new Size(300, 47);
            txtTeachername.TabIndex = 1;
            txtTeachername.TextChanged += txtTeachername_TextChanged;
            // 
            // lblGender
            // 
            lblGender.BackColor = Color.Coral;
            lblGender.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblGender.Location = new Point(161, 226);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(217, 48);
            lblGender.TabIndex = 2;
            lblGender.Text = "Gender";
            lblGender.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbGender
            // 
            cmbGender.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Others" });
            cmbGender.Location = new Point(471, 226);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(300, 44);
            cmbGender.TabIndex = 2;
            cmbGender.Text = "Select Gender";
            cmbGender.SelectedIndexChanged += cmbGender_SelectedIndexChanged;
            // 
            // lblphone
            // 
            lblphone.BackColor = Color.Coral;
            lblphone.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblphone.Location = new Point(158, 352);
            lblphone.Name = "lblphone";
            lblphone.Size = new Size(220, 48);
            lblphone.TabIndex = 3;
            lblphone.Text = "Phone No";
            lblphone.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtphone
            // 
            txtphone.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtphone.Location = new Point(471, 352);
            txtphone.Name = "txtphone";
            txtphone.Size = new Size(300, 42);
            txtphone.TabIndex = 3;
            txtphone.TextChanged += txtphone_TextChanged;
            // 
            // lblemail
            // 
            lblemail.BackColor = Color.Coral;
            lblemail.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblemail.Location = new Point(158, 467);
            lblemail.Name = "lblemail";
            lblemail.Size = new Size(220, 48);
            lblemail.TabIndex = 4;
            lblemail.Text = "Email";
            lblemail.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtemail
            // 
            txtemail.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtemail.Location = new Point(476, 471);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(295, 42);
            txtemail.TabIndex = 4;
            txtemail.TextChanged += txtemail_TextChanged;
            // 
            // lbladdress
            // 
            lbladdress.BackColor = Color.Coral;
            lbladdress.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lbladdress.Location = new Point(161, 589);
            lbladdress.Name = "lbladdress";
            lbladdress.Size = new Size(217, 48);
            lbladdress.TabIndex = 5;
            lbladdress.Text = "Address";
            lbladdress.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtaddress
            // 
            txtaddress.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtaddress.Location = new Point(471, 589);
            txtaddress.Multiline = true;
            txtaddress.Name = "txtaddress";
            txtaddress.Size = new Size(300, 122);
            txtaddress.TabIndex = 5;
            txtaddress.TextChanged += txtaddress_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Coral;
            btnAdd.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnAdd.Location = new Point(169, 746);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(152, 69);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Coral;
            btnUpdate.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnUpdate.Location = new Point(403, 746);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(152, 69);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Coral;
            btnDelete.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnDelete.Location = new Point(638, 746);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(152, 69);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnclear
            // 
            btnclear.BackColor = Color.Coral;
            btnclear.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnclear.Location = new Point(844, 746);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(152, 69);
            btnclear.TabIndex = 9;
            btnclear.Text = "CLEAR";
            btnclear.UseVisualStyleBackColor = false;
            btnclear.Click += btnclear_Click;
            // 
            // TeacherForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1924, 1050);
            Controls.Add(btnclear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtaddress);
            Controls.Add(lbladdress);
            Controls.Add(txtemail);
            Controls.Add(lblemail);
            Controls.Add(txtphone);
            Controls.Add(lblphone);
            Controls.Add(cmbGender);
            Controls.Add(lblGender);
            Controls.Add(txtTeachername);
            Controls.Add(lblteachername);
            Controls.Add(dgTeacher);
            Name = "TeacherForm";
            Text = "TeacherForm";
            Load += TeacherForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgTeacher).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgTeacher;
        private Label lblteachername;
        private TextBox txtTeachername;
        private Label lblGender;
        private ComboBox cmbGender;
        private Label lblphone;
        private TextBox txtphone;
        private Label lblemail;
        private TextBox txtemail;
        private Label lbladdress;
        private TextBox txtaddress;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnclear;
    }
}