namespace School_Management_System
{
    partial class Timetable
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
            dgAttendance = new DataGridView();
            lblselectclass = new Label();
            cmballclasses = new ComboBox();
            btncurrentclasstimetable = new Button();
            lbllectureslot = new Label();
            cmblectureslots = new ComboBox();
            lblcurrentcourses = new Label();
            cmbcurrentcourses = new ComboBox();
            lblallday = new Label();
            cmballdays = new ComboBox();
            btnAdd = new Button();
            lblTeachername = new Label();
            lblteachernameofcourse = new Label();
            ((System.ComponentModel.ISupportInitialize)dgAttendance).BeginInit();
            SuspendLayout();
            // 
            // dgAttendance
            // 
            dgAttendance.BackgroundColor = Color.LightCoral;
            dgAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgAttendance.Location = new Point(1, 511);
            dgAttendance.Name = "dgAttendance";
            dgAttendance.RowHeadersWidth = 62;
            dgAttendance.Size = new Size(1917, 495);
            dgAttendance.TabIndex = 0;
            dgAttendance.CellContentClick += dgAttendance_CellContentClick;
            // 
            // lblselectclass
            // 
            lblselectclass.BackColor = Color.Coral;
            lblselectclass.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblselectclass.Location = new Point(109, 67);
            lblselectclass.Name = "lblselectclass";
            lblselectclass.Size = new Size(223, 45);
            lblselectclass.TabIndex = 1;
            lblselectclass.Text = "Class";
            lblselectclass.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmballclasses
            // 
            cmballclasses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmballclasses.FormattingEnabled = true;
            cmballclasses.Location = new Point(405, 68);
            cmballclasses.Name = "cmballclasses";
            cmballclasses.Size = new Size(333, 44);
            cmballclasses.TabIndex = 1;
            cmballclasses.Text = "Select Class";
            cmballclasses.SelectedIndexChanged += cmballclasses_SelectedIndexChanged;
            cmballclasses.SelectionChangeCommitted += cmballclasses_SelectionChangeCommitted;
            // 
            // btncurrentclasstimetable
            // 
            btncurrentclasstimetable.BackColor = Color.Coral;
            btncurrentclasstimetable.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btncurrentclasstimetable.Location = new Point(858, 48);
            btncurrentclasstimetable.Name = "btncurrentclasstimetable";
            btncurrentclasstimetable.Size = new Size(369, 76);
            btncurrentclasstimetable.TabIndex = 2;
            btncurrentclasstimetable.Text = "Load Attendance";
            btncurrentclasstimetable.UseVisualStyleBackColor = false;
            btncurrentclasstimetable.Click += btncurrentclassattendance_Click;
            // 
            // lbllectureslot
            // 
            lbllectureslot.BackColor = Color.Coral;
            lbllectureslot.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lbllectureslot.Location = new Point(109, 174);
            lbllectureslot.Name = "lbllectureslot";
            lbllectureslot.Size = new Size(223, 44);
            lbllectureslot.TabIndex = 4;
            lbllectureslot.Text = "Lecture Slots";
            lbllectureslot.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmblectureslots
            // 
            cmblectureslots.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmblectureslots.FormattingEnabled = true;
            cmblectureslots.Location = new Point(405, 174);
            cmblectureslots.Name = "cmblectureslots";
            cmblectureslots.Size = new Size(333, 44);
            cmblectureslots.TabIndex = 3;
            cmblectureslots.Text = "Select Slot";
            cmblectureslots.SelectedIndexChanged += cmblectureslots_SelectedIndexChanged;
            // 
            // lblcurrentcourses
            // 
            lblcurrentcourses.BackColor = Color.Coral;
            lblcurrentcourses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblcurrentcourses.Location = new Point(109, 269);
            lblcurrentcourses.Name = "lblcurrentcourses";
            lblcurrentcourses.Size = new Size(223, 38);
            lblcurrentcourses.TabIndex = 6;
            lblcurrentcourses.Text = "Current Courses";
            lblcurrentcourses.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbcurrentcourses
            // 
            cmbcurrentcourses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbcurrentcourses.FormattingEnabled = true;
            cmbcurrentcourses.Location = new Point(405, 267);
            cmbcurrentcourses.Name = "cmbcurrentcourses";
            cmbcurrentcourses.Size = new Size(333, 44);
            cmbcurrentcourses.TabIndex = 4;
            cmbcurrentcourses.Text = "Select Course";
            cmbcurrentcourses.SelectedIndexChanged += cmbcurrentcourses_SelectedIndexChanged;
            cmbcurrentcourses.SelectionChangeCommitted += cmbcurrentcourses_SelectionChangeCommitted;
            // 
            // lblallday
            // 
            lblallday.BackColor = Color.Coral;
            lblallday.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblallday.Location = new Point(109, 434);
            lblallday.Name = "lblallday";
            lblallday.Size = new Size(225, 38);
            lblallday.TabIndex = 8;
            lblallday.Text = "Day";
            lblallday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmballdays
            // 
            cmballdays.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmballdays.FormattingEnabled = true;
            cmballdays.Items.AddRange(new object[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" });
            cmballdays.Location = new Point(405, 428);
            cmballdays.Name = "cmballdays";
            cmballdays.Size = new Size(333, 44);
            cmballdays.TabIndex = 5;
            cmballdays.Text = "Select Day";
            cmballdays.SelectedIndexChanged += cmballdays_SelectedIndexChanged;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Tomato;
            btnAdd.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnAdd.Location = new Point(858, 337);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(201, 135);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "UPDATE";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblTeachername
            // 
            lblTeachername.BackColor = Color.Coral;
            lblTeachername.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTeachername.Location = new Point(109, 349);
            lblTeachername.Name = "lblTeachername";
            lblTeachername.Size = new Size(223, 38);
            lblTeachername.TabIndex = 9;
            lblTeachername.Text = "Teacher";
            lblTeachername.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblteachernameofcourse
            // 
            lblteachernameofcourse.BackColor = Color.White;
            lblteachernameofcourse.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblteachernameofcourse.Location = new Point(404, 352);
            lblteachernameofcourse.Name = "lblteachernameofcourse";
            lblteachernameofcourse.Size = new Size(334, 38);
            lblteachernameofcourse.TabIndex = 10;
            lblteachernameofcourse.Click += lblteachernameofcourse_Click;
            // 
            // Timetable
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1924, 1018);
            Controls.Add(lblteachernameofcourse);
            Controls.Add(lblTeachername);
            Controls.Add(btnAdd);
            Controls.Add(cmballdays);
            Controls.Add(lblallday);
            Controls.Add(cmbcurrentcourses);
            Controls.Add(lblcurrentcourses);
            Controls.Add(cmblectureslots);
            Controls.Add(lbllectureslot);
            Controls.Add(btncurrentclasstimetable);
            Controls.Add(cmballclasses);
            Controls.Add(lblselectclass);
            Controls.Add(dgAttendance);
            Name = "Timetable";
            Text = "Timetable";
            Load += Timetable_Load;
            ((System.ComponentModel.ISupportInitialize)dgAttendance).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgAttendance;
        private Label lblselectclass;
        private ComboBox cmballclasses;
        private Button btncurrentclasstimetable;
        private Label lbllectureslot;
        private ComboBox cmblectureslots;
        private Label lblcurrentcourses;
        private ComboBox cmbcurrentcourses;
        private Label lblallday;
        private ComboBox cmballdays;
        private Button btnAdd;
        private Label lblTeachername;
        private Label lblteachernameofcourse;
    }
}