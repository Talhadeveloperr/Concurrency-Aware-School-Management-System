namespace School_Management_System
{
    partial class AttendanceForm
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
            dgattendance = new DataGridView();
            lblclass = new Label();
            cmbclass = new ComboBox();
            lblDatepicker = new Label();
            dtpattendance = new DateTimePicker();
            btnLoadStudents = new Button();
            lblselectstudent = new Label();
            cmbselectstudent = new ComboBox();
            chkpresent = new CheckBox();
            chkabsent = new CheckBox();
            btnclear = new Button();
            btnSave = new Button();
            btnloadattendanceperstudent = new Button();
            ((System.ComponentModel.ISupportInitialize)dgattendance).BeginInit();
            SuspendLayout();
            // 
            // dgattendance
            // 
            dgattendance.BackgroundColor = Color.LightCoral;
            dgattendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgattendance.Location = new Point(955, 81);
            dgattendance.Margin = new Padding(4);
            dgattendance.Name = "dgattendance";
            dgattendance.RowHeadersWidth = 62;
            dgattendance.Size = new Size(858, 825);
            dgattendance.TabIndex = 0;
            dgattendance.CellContentClick += dgattendance_CellContentClick;
            // 
            // lblclass
            // 
            lblclass.BackColor = Color.Coral;
            lblclass.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblclass.Location = new Point(79, 42);
            lblclass.Margin = new Padding(4, 0, 4, 0);
            lblclass.Name = "lblclass";
            lblclass.Size = new Size(268, 68);
            lblclass.TabIndex = 1;
            lblclass.Text = "Class";
            lblclass.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbclass
            // 
            cmbclass.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbclass.FormattingEnabled = true;
            cmbclass.Location = new Point(464, 66);
            cmbclass.Margin = new Padding(4);
            cmbclass.Name = "cmbclass";
            cmbclass.Size = new Size(347, 44);
            cmbclass.TabIndex = 1;
            cmbclass.Text = "Select Class";
            cmbclass.SelectedIndexChanged += cmbclass_SelectedIndexChanged;
            // 
            // lblDatepicker
            // 
            lblDatepicker.BackColor = Color.Coral;
            lblDatepicker.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDatepicker.Location = new Point(79, 180);
            lblDatepicker.Margin = new Padding(4, 0, 4, 0);
            lblDatepicker.Name = "lblDatepicker";
            lblDatepicker.Size = new Size(268, 62);
            lblDatepicker.TabIndex = 2;
            lblDatepicker.Text = "Select Date";
            lblDatepicker.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dtpattendance
            // 
            dtpattendance.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            dtpattendance.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            dtpattendance.Location = new Point(464, 188);
            dtpattendance.Margin = new Padding(4);
            dtpattendance.Name = "dtpattendance";
            dtpattendance.Size = new Size(453, 42);
            dtpattendance.TabIndex = 2;
            dtpattendance.ValueChanged += dtpattendance_ValueChanged;
            // 
            // btnLoadStudents
            // 
            btnLoadStudents.BackColor = Color.Coral;
            btnLoadStudents.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnLoadStudents.Location = new Point(464, 292);
            btnLoadStudents.Margin = new Padding(4);
            btnLoadStudents.Name = "btnLoadStudents";
            btnLoadStudents.Size = new Size(347, 79);
            btnLoadStudents.TabIndex = 3;
            btnLoadStudents.Text = "Load Students";
            btnLoadStudents.UseVisualStyleBackColor = false;
            btnLoadStudents.Click += btnLoadStudents_Click;
            // 
            // lblselectstudent
            // 
            lblselectstudent.BackColor = Color.Coral;
            lblselectstudent.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblselectstudent.Location = new Point(79, 395);
            lblselectstudent.Name = "lblselectstudent";
            lblselectstudent.Size = new Size(268, 62);
            lblselectstudent.TabIndex = 4;
            lblselectstudent.Text = "Select Student";
            lblselectstudent.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbselectstudent
            // 
            cmbselectstudent.FormattingEnabled = true;
            cmbselectstudent.Location = new Point(464, 405);
            cmbselectstudent.Name = "cmbselectstudent";
            cmbselectstudent.Size = new Size(347, 44);
            cmbselectstudent.TabIndex = 4;
            cmbselectstudent.Text = "Select Student";
            cmbselectstudent.SelectedIndexChanged += cmbselectstudent_SelectedIndexChanged;
            // 
            // chkpresent
            // 
            chkpresent.BackColor = Color.Coral;
            chkpresent.Location = new Point(471, 619);
            chkpresent.Name = "chkpresent";
            chkpresent.Size = new Size(144, 64);
            chkpresent.TabIndex = 6;
            chkpresent.Text = "Present";
            chkpresent.UseVisualStyleBackColor = false;
            chkpresent.CheckedChanged += chkpresent_CheckedChanged;
            // 
            // chkabsent
            // 
            chkabsent.BackColor = Color.Coral;
            chkabsent.Location = new Point(667, 619);
            chkabsent.Name = "chkabsent";
            chkabsent.Size = new Size(144, 64);
            chkabsent.TabIndex = 7;
            chkabsent.Text = "Absent";
            chkabsent.UseVisualStyleBackColor = false;
            chkabsent.CheckedChanged += chkabsent_CheckedChanged;
            // 
            // btnclear
            // 
            btnclear.BackColor = Color.Linen;
            btnclear.Location = new Point(667, 733);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(144, 63);
            btnclear.TabIndex = 9;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = false;
            btnclear.Click += btnclear_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Coral;
            btnSave.Location = new Point(471, 733);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(144, 63);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnloadattendanceperstudent
            // 
            btnloadattendanceperstudent.BackColor = Color.Coral;
            btnloadattendanceperstudent.Location = new Point(471, 497);
            btnloadattendanceperstudent.Name = "btnloadattendanceperstudent";
            btnloadattendanceperstudent.Size = new Size(340, 76);
            btnloadattendanceperstudent.TabIndex = 5;
            btnloadattendanceperstudent.Text = "Load Attendance";
            btnloadattendanceperstudent.UseVisualStyleBackColor = false;
            btnloadattendanceperstudent.Click += btnloadattendanceperstudent_Click;
            // 
            // AttendanceForm
            // 
            AutoScaleDimensions = new SizeF(16F, 36F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1924, 1050);
            Controls.Add(btnloadattendanceperstudent);
            Controls.Add(btnSave);
            Controls.Add(btnclear);
            Controls.Add(chkabsent);
            Controls.Add(chkpresent);
            Controls.Add(cmbselectstudent);
            Controls.Add(lblselectstudent);
            Controls.Add(btnLoadStudents);
            Controls.Add(dtpattendance);
            Controls.Add(lblDatepicker);
            Controls.Add(cmbclass);
            Controls.Add(lblclass);
            Controls.Add(dgattendance);
            Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Margin = new Padding(4);
            Name = "AttendanceForm";
            Text = "AttendanceForm";
            Load += AttendanceForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgattendance).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgattendance;
        private Label lblclass;
        private ComboBox cmbclass;
        private Label lblDatepicker;
        private DateTimePicker dtpattendance;
        private Button btnLoadStudents;
        private Label lblselectstudent;
        private ComboBox cmbselectstudent;
        private CheckBox chkpresent;
        private CheckBox chkabsent;
        private Button btnclear;
        private Button btnSave;
        private Button btnloadattendanceperstudent;
    }
}