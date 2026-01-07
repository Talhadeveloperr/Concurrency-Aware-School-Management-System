namespace School_Management_System
{
    partial class TeacherCourses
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
            dgTeacherCourses = new DataGridView();
            lblTeacher = new Label();
            cmbTeachers = new ComboBox();
            Class = new Label();
            cmbcurrentclasses = new ComboBox();
            lblCourses = new Label();
            cmbcurrentcourses = new ComboBox();
            lblallclasses = new Label();
            cmballclasses = new ComboBox();
            lblallcourses = new Label();
            cmballcourses = new ComboBox();
            btnadd = new Button();
            btnremove = new Button();
            ((System.ComponentModel.ISupportInitialize)dgTeacherCourses).BeginInit();
            SuspendLayout();
            // 
            // dgTeacherCourses
            // 
            dgTeacherCourses.BackgroundColor = Color.LightCoral;
            dgTeacherCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTeacherCourses.Location = new Point(1037, 178);
            dgTeacherCourses.Name = "dgTeacherCourses";
            dgTeacherCourses.RowHeadersWidth = 62;
            dgTeacherCourses.Size = new Size(480, 627);
            dgTeacherCourses.TabIndex = 0;
            // 
            // lblTeacher
            // 
            lblTeacher.BackColor = Color.Coral;
            lblTeacher.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTeacher.Location = new Point(271, 178);
            lblTeacher.Name = "lblTeacher";
            lblTeacher.Size = new Size(155, 44);
            lblTeacher.TabIndex = 1;
            lblTeacher.Text = "Teacher";
            lblTeacher.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbTeachers
            // 
            cmbTeachers.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbTeachers.FormattingEnabled = true;
            cmbTeachers.Location = new Point(547, 178);
            cmbTeachers.Name = "cmbTeachers";
            cmbTeachers.Size = new Size(283, 44);
            cmbTeachers.TabIndex = 1;
            cmbTeachers.Text = "Select Teacher";
            cmbTeachers.SelectedIndexChanged += cmbTeachers_SelectedIndexChanged;
            cmbTeachers.SelectionChangeCommitted += cmbTeachers_SelectionChangeCommitted;
            // 
            // Class
            // 
            Class.BackColor = Color.Coral;
            Class.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Class.Location = new Point(269, 287);
            Class.Name = "Class";
            Class.Size = new Size(155, 44);
            Class.TabIndex = 2;
            Class.Text = "Class";
            Class.TextAlign = ContentAlignment.MiddleCenter;
            Class.Click += Class_Click;
            // 
            // cmbcurrentclasses
            // 
            cmbcurrentclasses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbcurrentclasses.FormattingEnabled = true;
            cmbcurrentclasses.Location = new Point(547, 287);
            cmbcurrentclasses.Name = "cmbcurrentclasses";
            cmbcurrentclasses.Size = new Size(283, 44);
            cmbcurrentclasses.TabIndex = 2;
            cmbcurrentclasses.Text = "Current Classes";
            cmbcurrentclasses.SelectedIndexChanged += cmbcurrentclasses_SelectedIndexChanged;
            cmbcurrentclasses.SelectionChangeCommitted += cmbcurrentclasses_SelectionChangeCommitted;
            // 
            // lblCourses
            // 
            lblCourses.BackColor = Color.Coral;
            lblCourses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblCourses.Location = new Point(269, 398);
            lblCourses.Name = "lblCourses";
            lblCourses.Size = new Size(157, 44);
            lblCourses.TabIndex = 3;
            lblCourses.Text = "Course";
            lblCourses.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbcurrentcourses
            // 
            cmbcurrentcourses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbcurrentcourses.FormattingEnabled = true;
            cmbcurrentcourses.Location = new Point(547, 398);
            cmbcurrentcourses.Name = "cmbcurrentcourses";
            cmbcurrentcourses.Size = new Size(283, 44);
            cmbcurrentcourses.TabIndex = 3;
            cmbcurrentcourses.Text = "Current Courses";
            cmbcurrentcourses.SelectedIndexChanged += cmbcurrentcourses_SelectedIndexChanged;
            // 
            // lblallclasses
            // 
            lblallclasses.BackColor = Color.Coral;
            lblallclasses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblallclasses.Location = new Point(272, 502);
            lblallclasses.Name = "lblallclasses";
            lblallclasses.Size = new Size(154, 44);
            lblallclasses.TabIndex = 4;
            lblallclasses.Text = "All Classes";
            lblallclasses.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmballclasses
            // 
            cmballclasses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmballclasses.FormattingEnabled = true;
            cmballclasses.Location = new Point(547, 502);
            cmballclasses.Name = "cmballclasses";
            cmballclasses.Size = new Size(283, 44);
            cmballclasses.TabIndex = 4;
            cmballclasses.SelectedIndexChanged += cmballclasses_SelectedIndexChanged;
            cmballclasses.SelectionChangeCommitted += cmballclasses_SelectionChangeCommitted;
            // 
            // lblallcourses
            // 
            lblallcourses.BackColor = Color.Coral;
            lblallcourses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblallcourses.Location = new Point(272, 607);
            lblallcourses.Name = "lblallcourses";
            lblallcourses.Size = new Size(154, 44);
            lblallcourses.TabIndex = 5;
            lblallcourses.Text = "All Courses";
            lblallcourses.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmballcourses
            // 
            cmballcourses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmballcourses.FormattingEnabled = true;
            cmballcourses.Location = new Point(547, 607);
            cmballcourses.Name = "cmballcourses";
            cmballcourses.Size = new Size(283, 44);
            cmballcourses.TabIndex = 5;
            cmballcourses.SelectedIndexChanged += cmballcourses_SelectedIndexChanged;
            // 
            // btnadd
            // 
            btnadd.BackColor = Color.Coral;
            btnadd.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnadd.Location = new Point(269, 704);
            btnadd.Name = "btnadd";
            btnadd.Size = new Size(267, 101);
            btnadd.TabIndex = 6;
            btnadd.Text = "Add Course";
            btnadd.UseVisualStyleBackColor = false;
            btnadd.Click += btnadd_Click;
            // 
            // btnremove
            // 
            btnremove.BackColor = Color.Coral;
            btnremove.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnremove.Location = new Point(563, 704);
            btnremove.Name = "btnremove";
            btnremove.Size = new Size(267, 101);
            btnremove.TabIndex = 7;
            btnremove.Text = "Delete Course";
            btnremove.UseVisualStyleBackColor = false;
            btnremove.Click += btnremove_Click;
            // 
            // TeacherCourses
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1778, 944);
            Controls.Add(btnremove);
            Controls.Add(btnadd);
            Controls.Add(cmballcourses);
            Controls.Add(lblallcourses);
            Controls.Add(cmballclasses);
            Controls.Add(lblallclasses);
            Controls.Add(cmbcurrentcourses);
            Controls.Add(lblCourses);
            Controls.Add(cmbcurrentclasses);
            Controls.Add(Class);
            Controls.Add(cmbTeachers);
            Controls.Add(lblTeacher);
            Controls.Add(dgTeacherCourses);
            Name = "TeacherCourses";
            Text = "TeacherCourses";
            Load += TeacherCourses_Load;
            ((System.ComponentModel.ISupportInitialize)dgTeacherCourses).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgTeacherCourses;
        private Label lblTeacher;
        private ComboBox cmbTeachers;
        private Label Class;
        private ComboBox cmbcurrentclasses;
        private Label lblCourses;
        private ComboBox cmbcurrentcourses;
        private Label lblallclasses;
        private ComboBox cmballclasses;
        private Label lblallcourses;
        private ComboBox cmballcourses;
        private Button btnadd;
        private Button btnremove;
    }
}