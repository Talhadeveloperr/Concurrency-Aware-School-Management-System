namespace School_Management_System
{
    partial class StudentForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgStudentform = new DataGridView();
            RollNo = new DataGridViewTextBoxColumn();
            StudentName = new DataGridViewTextBoxColumn();
            ClassID = new DataGridViewTextBoxColumn();
            Gender = new DataGridViewTextBoxColumn();
            Phone = new DataGridViewTextBoxColumn();
            H_Address = new DataGridViewTextBoxColumn();
            lblrollno = new Label();
            lblname = new Label();
            lblPhone = new Label();
            lblAddress = new Label();
            lblClass = new Label();
            lblGender = new Label();
            txtrollno = new TextBox();
            txtname = new TextBox();
            txtPhoneno = new TextBox();
            txtAddress = new TextBox();
            cmbClass = new ComboBox();
            cmbGender = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgStudentform).BeginInit();
            SuspendLayout();
            // 
            // dgStudentform
            // 
            dgStudentform.AllowUserToAddRows = false;
            dgStudentform.AllowUserToDeleteRows = false;
            dgStudentform.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgStudentform.BackgroundColor = Color.LightCoral;
            dgStudentform.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgStudentform.Columns.AddRange(new DataGridViewColumn[] { RollNo, StudentName, ClassID, Gender, Phone, H_Address });
            dgStudentform.GridColor = SystemColors.InfoText;
            dgStudentform.Location = new Point(882, 241);
            dgStudentform.Name = "dgStudentform";
            dgStudentform.ReadOnly = true;
            dgStudentform.RowHeadersWidth = 62;
            dgStudentform.Size = new Size(981, 537);
            dgStudentform.TabIndex = 0;
            dgStudentform.CellContentClick += dgStudentform_CellContentClick;
            // 
            // RollNo
            // 
            RollNo.DataPropertyName = "RollNo";
            RollNo.HeaderText = "Roll No";
            RollNo.MinimumWidth = 8;
            RollNo.Name = "RollNo";
            RollNo.ReadOnly = true;
            // 
            // StudentName
            // 
            StudentName.DataPropertyName = "Name";
            StudentName.HeaderText = "Name";
            StudentName.MinimumWidth = 8;
            StudentName.Name = "StudentName";
            StudentName.ReadOnly = true;
            // 
            // ClassID
            // 
            ClassID.DataPropertyName = "ClassName";
            ClassID.HeaderText = "Class ID";
            ClassID.MinimumWidth = 8;
            ClassID.Name = "ClassID";
            ClassID.ReadOnly = true;
            // 
            // Gender
            // 
            Gender.DataPropertyName = "Gender";
            Gender.HeaderText = "Gender";
            Gender.MinimumWidth = 8;
            Gender.Name = "Gender";
            Gender.ReadOnly = true;
            // 
            // Phone
            // 
            Phone.DataPropertyName = "Phone";
            Phone.HeaderText = "Phone";
            Phone.MinimumWidth = 8;
            Phone.Name = "Phone";
            Phone.ReadOnly = true;
            // 
            // H_Address
            // 
            H_Address.DataPropertyName = "H_Address";
            H_Address.HeaderText = "Address";
            H_Address.MinimumWidth = 8;
            H_Address.Name = "H_Address";
            H_Address.ReadOnly = true;
            // 
            // lblrollno
            // 
            lblrollno.BackColor = Color.Coral;
            lblrollno.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblrollno.Location = new Point(100, 328);
            lblrollno.Name = "lblrollno";
            lblrollno.Size = new Size(123, 46);
            lblrollno.TabIndex = 1;
            lblrollno.Text = "Roll No";
            lblrollno.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblname
            // 
            lblname.BackColor = Color.Coral;
            lblname.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblname.Location = new Point(100, 421);
            lblname.Name = "lblname";
            lblname.Size = new Size(123, 46);
            lblname.TabIndex = 2;
            lblname.Text = "Name";
            lblname.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPhone
            // 
            lblPhone.BackColor = Color.Coral;
            lblPhone.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPhone.Location = new Point(100, 509);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(123, 46);
            lblPhone.TabIndex = 3;
            lblPhone.Text = "Phone No";
            lblPhone.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAddress
            // 
            lblAddress.BackColor = Color.Coral;
            lblAddress.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAddress.Location = new Point(100, 602);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(123, 46);
            lblAddress.TabIndex = 4;
            lblAddress.Text = "Address";
            lblAddress.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblClass
            // 
            lblClass.BackColor = Color.Coral;
            lblClass.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblClass.Location = new Point(100, 241);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(123, 46);
            lblClass.TabIndex = 5;
            lblClass.Text = "Class";
            lblClass.TextAlign = ContentAlignment.MiddleCenter;
            lblClass.Click += label5_Click;
            // 
            // lblGender
            // 
            lblGender.BackColor = Color.Coral;
            lblGender.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGender.Location = new Point(100, 732);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(123, 46);
            lblGender.TabIndex = 6;
            lblGender.Text = "Gender";
            lblGender.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtrollno
            // 
            txtrollno.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtrollno.Location = new Point(287, 328);
            txtrollno.Name = "txtrollno";
            txtrollno.Size = new Size(196, 42);
            txtrollno.TabIndex = 2;
            txtrollno.TextChanged += txtrollno_TextChanged;
            // 
            // txtname
            // 
            txtname.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtname.Location = new Point(287, 421);
            txtname.Name = "txtname";
            txtname.Size = new Size(196, 42);
            txtname.TabIndex = 3;
            txtname.TextChanged += textBox2_TextChanged;
            // 
            // txtPhoneno
            // 
            txtPhoneno.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtPhoneno.Location = new Point(287, 509);
            txtPhoneno.Name = "txtPhoneno";
            txtPhoneno.Size = new Size(196, 42);
            txtPhoneno.TabIndex = 4;
            txtPhoneno.TextChanged += txtPhoneno_TextChanged;
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtAddress.Location = new Point(287, 602);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(196, 92);
            txtAddress.TabIndex = 5;
            txtAddress.TextChanged += textBox4_TextChanged;
            // 
            // cmbClass
            // 
            cmbClass.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbClass.FormattingEnabled = true;
            cmbClass.Location = new Point(287, 241);
            cmbClass.Name = "cmbClass";
            cmbClass.Size = new Size(196, 44);
            cmbClass.TabIndex = 1;
            cmbClass.SelectedIndexChanged += cmbClass_SelectedIndexChanged;
            cmbClass.SelectionChangeCommitted += cmbClass_SelectionChangeCommitted;
            // 
            // cmbGender
            // 
            cmbGender.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Others" });
            cmbGender.Location = new Point(287, 732);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(196, 44);
            cmbGender.TabIndex = 6;
            cmbGender.SelectedIndexChanged += cmbGender_SelectedIndexChanged;
            // 
            // btnAdd
            // 
            btnAdd.AutoSize = true;
            btnAdd.BackColor = Color.DarkSalmon;
            btnAdd.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnAdd.Location = new Point(100, 843);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(152, 101);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DarkSalmon;
            btnUpdate.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnUpdate.Location = new Point(320, 843);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(152, 101);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += button2_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DarkSalmon;
            btnDelete.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnDelete.Location = new Point(525, 843);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(152, 101);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.DarkSalmon;
            btnClear.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnClear.Location = new Point(743, 843);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(133, 101);
            btnClear.TabIndex = 10;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1924, 1050);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(cmbGender);
            Controls.Add(cmbClass);
            Controls.Add(txtAddress);
            Controls.Add(txtPhoneno);
            Controls.Add(txtname);
            Controls.Add(txtrollno);
            Controls.Add(lblGender);
            Controls.Add(lblClass);
            Controls.Add(lblAddress);
            Controls.Add(lblPhone);
            Controls.Add(lblname);
            Controls.Add(lblrollno);
            Controls.Add(dgStudentform);
            Name = "StudentForm";
            Text = "Student Management";
            Load += StudentForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgStudentform).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgStudentform;
        private Label lblrollno;
        private Label lblname;
        private Label lblPhone;
        private Label lblAddress;
        private Label lblClass;
        private Label lblGender;
        private TextBox txtrollno;
        private TextBox txtname;
        private TextBox txtPhoneno;
        private TextBox txtAddress;
        private ComboBox cmbClass;
        private ComboBox cmbGender;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private DataGridViewTextBoxColumn RollNo;
        private DataGridViewTextBoxColumn StudentName;
        private DataGridViewTextBoxColumn ClassID;
        private DataGridViewTextBoxColumn Gender;
        private DataGridViewTextBoxColumn Phone;
        private DataGridViewTextBoxColumn H_Address;
    }
}
