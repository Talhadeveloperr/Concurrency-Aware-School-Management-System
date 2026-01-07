namespace School_Management_System
{
    partial class ClassSubjects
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
            dgclasscourses = new DataGridView();
            lblclasses = new Label();
            cmbClasses = new ComboBox();
            lblcurrentcourses = new Label();
            cmbCurrentcourses = new ComboBox();
            lblAllcourses = new Label();
            cmballcourses = new ComboBox();
            btnAddcourse = new Button();
            btnremovecourse = new Button();
            ((System.ComponentModel.ISupportInitialize)dgclasscourses).BeginInit();
            SuspendLayout();
            // 
            // dgclasscourses
            // 
            dgclasscourses.BackgroundColor = Color.LightCoral;
            dgclasscourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgclasscourses.Location = new Point(1106, 226);
            dgclasscourses.Name = "dgclasscourses";
            dgclasscourses.RowHeadersWidth = 62;
            dgclasscourses.Size = new Size(508, 586);
            dgclasscourses.TabIndex = 0;
            dgclasscourses.CellContentClick += dgclasscourses_CellContentClick;
            // 
            // lblclasses
            // 
            lblclasses.BackColor = Color.Coral;
            lblclasses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblclasses.Location = new Point(333, 226);
            lblclasses.Name = "lblclasses";
            lblclasses.Size = new Size(272, 44);
            lblclasses.TabIndex = 1;
            lblclasses.Text = "Classes";
            lblclasses.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbClasses
            // 
            cmbClasses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbClasses.FormattingEnabled = true;
            cmbClasses.Location = new Point(713, 226);
            cmbClasses.Name = "cmbClasses";
            cmbClasses.Size = new Size(270, 44);
            cmbClasses.TabIndex = 1;
            cmbClasses.Text = "Select Class";
            cmbClasses.SelectedIndexChanged += cmbClasses_SelectedIndexChanged;
            cmbClasses.SelectionChangeCommitted += cmbClasses_SelectionChangeCommitted;
            // 
            // lblcurrentcourses
            // 
            lblcurrentcourses.BackColor = Color.Coral;
            lblcurrentcourses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblcurrentcourses.Location = new Point(335, 319);
            lblcurrentcourses.Name = "lblcurrentcourses";
            lblcurrentcourses.Size = new Size(270, 44);
            lblcurrentcourses.TabIndex = 2;
            lblcurrentcourses.Text = "Current Courses";
            lblcurrentcourses.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbCurrentcourses
            // 
            cmbCurrentcourses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbCurrentcourses.FormattingEnabled = true;
            cmbCurrentcourses.Location = new Point(713, 319);
            cmbCurrentcourses.Name = "cmbCurrentcourses";
            cmbCurrentcourses.Size = new Size(270, 44);
            cmbCurrentcourses.TabIndex = 2;
            cmbCurrentcourses.SelectedIndexChanged += cmbCurrentcourses_SelectedIndexChanged;
            cmbCurrentcourses.SelectionChangeCommitted += cmbCurrentcourses_SelectionChangeCommitted;
            // 
            // lblAllcourses
            // 
            lblAllcourses.BackColor = Color.Coral;
            lblAllcourses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblAllcourses.Location = new Point(333, 416);
            lblAllcourses.Name = "lblAllcourses";
            lblAllcourses.Size = new Size(272, 49);
            lblAllcourses.TabIndex = 3;
            lblAllcourses.Text = "All Courses";
            lblAllcourses.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmballcourses
            // 
            cmballcourses.BackColor = SystemColors.Window;
            cmballcourses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmballcourses.FormattingEnabled = true;
            cmballcourses.Location = new Point(712, 416);
            cmballcourses.Name = "cmballcourses";
            cmballcourses.Size = new Size(271, 44);
            cmballcourses.TabIndex = 3;
            cmballcourses.SelectedIndexChanged += cmballcourses_SelectedIndexChanged;
            // 
            // btnAddcourse
            // 
            btnAddcourse.BackColor = Color.Coral;
            btnAddcourse.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnAddcourse.Location = new Point(335, 600);
            btnAddcourse.Name = "btnAddcourse";
            btnAddcourse.Size = new Size(270, 95);
            btnAddcourse.TabIndex = 4;
            btnAddcourse.Text = "Add Course";
            btnAddcourse.UseVisualStyleBackColor = false;
            btnAddcourse.Click += btnAddcourse_Click;
            // 
            // btnremovecourse
            // 
            btnremovecourse.BackColor = Color.Coral;
            btnremovecourse.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnremovecourse.Location = new Point(713, 600);
            btnremovecourse.Name = "btnremovecourse";
            btnremovecourse.Size = new Size(270, 95);
            btnremovecourse.TabIndex = 5;
            btnremovecourse.Text = "Delete Course";
            btnremovecourse.UseVisualStyleBackColor = false;
            btnremovecourse.Click += btnremovecourse_Click;
            // 
            // ClassSubjects
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1924, 944);
            Controls.Add(btnremovecourse);
            Controls.Add(btnAddcourse);
            Controls.Add(cmballcourses);
            Controls.Add(lblAllcourses);
            Controls.Add(cmbCurrentcourses);
            Controls.Add(lblcurrentcourses);
            Controls.Add(cmbClasses);
            Controls.Add(lblclasses);
            Controls.Add(dgclasscourses);
            Name = "ClassSubjects";
            Text = "ClassSubjects";
            Load += ClassSubjects_Load;
            ((System.ComponentModel.ISupportInitialize)dgclasscourses).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgclasscourses;
        private Label lblclasses;
        private ComboBox cmbClasses;
        private Label lblcurrentcourses;
        private ComboBox cmbCurrentcourses;
        private Label lblAllcourses;
        private ComboBox cmballcourses;
        private Button btnAddcourse;
        private Button btnremovecourse;
    }
}