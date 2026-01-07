namespace School_Management_System
{
    partial class StudentResults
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
            lblclasses = new Label();
            cmballclasses = new ComboBox();
            lblallstudents = new Label();
            cmballstudents = new ComboBox();
            lblterm = new Label();
            cmballterms = new ComboBox();
            lblgrading = new Label();
            cmbgrading = new ComboBox();
            lblsubjects = new Label();
            cmballsubjects = new ComboBox();
            lbltotalmarks = new Label();
            txttotalmarks = new TextBox();
            lblobtainedmarks = new Label();
            txtobtainedmarks = new TextBox();
            btnSave = new Button();
            btndelete = new Button();
            btnloadresult = new Button();
            dgstudentresult = new DataGridView();
            lblmonth = new Label();
            cmbcurrentmonths = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgstudentresult).BeginInit();
            SuspendLayout();
            // 
            // lblclasses
            // 
            lblclasses.BackColor = Color.Coral;
            lblclasses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblclasses.Location = new Point(64, 107);
            lblclasses.Name = "lblclasses";
            lblclasses.Size = new Size(156, 44);
            lblclasses.TabIndex = 0;
            lblclasses.Text = "Class";
            lblclasses.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmballclasses
            // 
            cmballclasses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmballclasses.FormattingEnabled = true;
            cmballclasses.Location = new Point(317, 107);
            cmballclasses.Name = "cmballclasses";
            cmballclasses.Size = new Size(254, 44);
            cmballclasses.TabIndex = 1;
            cmballclasses.Text = "Select Class";
            cmballclasses.SelectedIndexChanged += cmballclasses_SelectedIndexChanged;
            cmballclasses.SelectionChangeCommitted += cmballclasses_SelectionChangeCommitted;
            // 
            // lblallstudents
            // 
            lblallstudents.BackColor = Color.Coral;
            lblallstudents.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblallstudents.Location = new Point(64, 216);
            lblallstudents.Name = "lblallstudents";
            lblallstudents.Size = new Size(156, 44);
            lblallstudents.TabIndex = 2;
            lblallstudents.Text = "Students";
            lblallstudents.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmballstudents
            // 
            cmballstudents.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmballstudents.FormattingEnabled = true;
            cmballstudents.Location = new Point(317, 216);
            cmballstudents.Name = "cmballstudents";
            cmballstudents.Size = new Size(254, 44);
            cmballstudents.TabIndex = 2;
            cmballstudents.Text = "Select Student";
            cmballstudents.SelectedIndexChanged += cmballstudents_SelectedIndexChanged;
            cmballstudents.SelectionChangeCommitted += cmballstudents_SelectionChangeCommitted;
            // 
            // lblterm
            // 
            lblterm.BackColor = Color.Coral;
            lblterm.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblterm.Location = new Point(64, 309);
            lblterm.Name = "lblterm";
            lblterm.Size = new Size(156, 44);
            lblterm.TabIndex = 4;
            lblterm.Text = "Term";
            lblterm.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmballterms
            // 
            cmballterms.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmballterms.FormattingEnabled = true;
            cmballterms.Location = new Point(317, 309);
            cmballterms.Name = "cmballterms";
            cmballterms.Size = new Size(254, 44);
            cmballterms.TabIndex = 3;
            cmballterms.Text = "Select Term";
            cmballterms.SelectedIndexChanged += cmballterms_SelectedIndexChanged;
            // 
            // lblgrading
            // 
            lblgrading.BackColor = Color.Coral;
            lblgrading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblgrading.Location = new Point(64, 412);
            lblgrading.Name = "lblgrading";
            lblgrading.Size = new Size(156, 44);
            lblgrading.TabIndex = 6;
            lblgrading.Text = "Grading";
            lblgrading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbgrading
            // 
            cmbgrading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbgrading.FormattingEnabled = true;
            cmbgrading.Location = new Point(317, 412);
            cmbgrading.Name = "cmbgrading";
            cmbgrading.Size = new Size(253, 44);
            cmbgrading.TabIndex = 4;
            cmbgrading.Text = "Select Type";
            cmbgrading.SelectedIndexChanged += cmbgrading_SelectedIndexChanged;
            // 
            // lblsubjects
            // 
            lblsubjects.BackColor = Color.Coral;
            lblsubjects.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblsubjects.Location = new Point(67, 613);
            lblsubjects.Name = "lblsubjects";
            lblsubjects.Size = new Size(156, 44);
            lblsubjects.TabIndex = 8;
            lblsubjects.Text = "Subjects";
            lblsubjects.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmballsubjects
            // 
            cmballsubjects.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmballsubjects.FormattingEnabled = true;
            cmballsubjects.Location = new Point(317, 613);
            cmballsubjects.Name = "cmballsubjects";
            cmballsubjects.Size = new Size(254, 44);
            cmballsubjects.TabIndex = 5;
            cmballsubjects.Text = "Select Subject";
            cmballsubjects.SelectedIndexChanged += cmballsubjects_SelectedIndexChanged;
            // 
            // lbltotalmarks
            // 
            lbltotalmarks.BackColor = Color.Coral;
            lbltotalmarks.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lbltotalmarks.Location = new Point(64, 720);
            lbltotalmarks.Name = "lbltotalmarks";
            lbltotalmarks.Size = new Size(211, 42);
            lbltotalmarks.TabIndex = 10;
            lbltotalmarks.Text = "Total Marks";
            lbltotalmarks.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txttotalmarks
            // 
            txttotalmarks.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txttotalmarks.Location = new Point(317, 720);
            txttotalmarks.Name = "txttotalmarks";
            txttotalmarks.Size = new Size(254, 42);
            txttotalmarks.TabIndex = 6;
            txttotalmarks.TextAlign = HorizontalAlignment.Center;
            txttotalmarks.TextChanged += txttotalmarks_TextChanged;
            // 
            // lblobtainedmarks
            // 
            lblobtainedmarks.BackColor = Color.Coral;
            lblobtainedmarks.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblobtainedmarks.Location = new Point(67, 815);
            lblobtainedmarks.Name = "lblobtainedmarks";
            lblobtainedmarks.Size = new Size(211, 42);
            lblobtainedmarks.TabIndex = 12;
            lblobtainedmarks.Text = "Obtained Marks";
            // 
            // txtobtainedmarks
            // 
            txtobtainedmarks.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtobtainedmarks.Location = new Point(317, 815);
            txtobtainedmarks.Name = "txtobtainedmarks";
            txtobtainedmarks.Size = new Size(254, 42);
            txtobtainedmarks.TabIndex = 7;
            txtobtainedmarks.TextAlign = HorizontalAlignment.Center;
            txtobtainedmarks.TextChanged += txtobtainedmarks_TextChanged;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Coral;
            btnSave.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnSave.Location = new Point(618, 765);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(211, 92);
            btnSave.TabIndex = 8;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btndelete
            // 
            btndelete.BackColor = Color.Coral;
            btndelete.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btndelete.Location = new Point(618, 539);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(211, 92);
            btndelete.TabIndex = 9;
            btndelete.Text = "DELETE";
            btndelete.UseVisualStyleBackColor = false;
            btndelete.Click += btndelete_Click;
            // 
            // btnloadresult
            // 
            btnloadresult.BackColor = Color.Coral;
            btnloadresult.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnloadresult.Location = new Point(618, 309);
            btnloadresult.Name = "btnloadresult";
            btnloadresult.Size = new Size(211, 92);
            btnloadresult.TabIndex = 10;
            btnloadresult.Text = "Load Result";
            btnloadresult.UseVisualStyleBackColor = false;
            btnloadresult.Click += btnloadresult_Click;
            // 
            // dgstudentresult
            // 
            dgstudentresult.BackgroundColor = Color.LightCoral;
            dgstudentresult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgstudentresult.Location = new Point(896, 107);
            dgstudentresult.Name = "dgstudentresult";
            dgstudentresult.RowHeadersWidth = 62;
            dgstudentresult.Size = new Size(798, 750);
            dgstudentresult.TabIndex = 13;
            dgstudentresult.CellContentClick += dgstudentresult_CellContentClick;
            // 
            // lblmonth
            // 
            lblmonth.BackColor = Color.Coral;
            lblmonth.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblmonth.Location = new Point(67, 523);
            lblmonth.Name = "lblmonth";
            lblmonth.Size = new Size(153, 38);
            lblmonth.TabIndex = 14;
            lblmonth.Text = "Month";
            lblmonth.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbcurrentmonths
            // 
            cmbcurrentmonths.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbcurrentmonths.FormattingEnabled = true;
            cmbcurrentmonths.Location = new Point(317, 523);
            cmbcurrentmonths.Name = "cmbcurrentmonths";
            cmbcurrentmonths.Size = new Size(253, 44);
            cmbcurrentmonths.TabIndex = 15;
            cmbcurrentmonths.Text = "Select Month";
            cmbcurrentmonths.SelectedIndexChanged += cmbcurrentmonths_SelectedIndexChanged;
            // 
            // StudentResults
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1778, 944);
            Controls.Add(cmbcurrentmonths);
            Controls.Add(lblmonth);
            Controls.Add(dgstudentresult);
            Controls.Add(btnloadresult);
            Controls.Add(btndelete);
            Controls.Add(btnSave);
            Controls.Add(txtobtainedmarks);
            Controls.Add(lblobtainedmarks);
            Controls.Add(txttotalmarks);
            Controls.Add(lbltotalmarks);
            Controls.Add(cmballsubjects);
            Controls.Add(lblsubjects);
            Controls.Add(cmbgrading);
            Controls.Add(lblgrading);
            Controls.Add(cmballterms);
            Controls.Add(lblterm);
            Controls.Add(cmballstudents);
            Controls.Add(lblallstudents);
            Controls.Add(cmballclasses);
            Controls.Add(lblclasses);
            Name = "StudentResults";
            Text = "StudentResults";
            Load += StudentResults_Load;
            ((System.ComponentModel.ISupportInitialize)dgstudentresult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblclasses;
        private ComboBox cmballclasses;
        private Label lblallstudents;
        private ComboBox cmballstudents;
        private Label lblterm;
        private ComboBox cmballterms;
        private Label lblgrading;
        private ComboBox cmbgrading;
        private Label lblsubjects;
        private ComboBox cmballsubjects;
        private Label lbltotalmarks;
        private TextBox txttotalmarks;
        private Label lblobtainedmarks;
        private TextBox txtobtainedmarks;
        private Button btnSave;
        private Button btndelete;
        private Button btnloadresult;
        private DataGridView dgstudentresult;
        private Label lblmonth;
        private ComboBox cmbcurrentmonths;
    }
}