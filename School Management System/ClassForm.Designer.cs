namespace School_Management_System
{
    partial class ClassForm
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
            dgclasses = new DataGridView();
            lblClassname = new Label();
            cmbClasses = new ComboBox();
            lblFee = new Label();
            txtfee = new TextBox();
            btnUpdate = new Button();
            btnclear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgclasses).BeginInit();
            SuspendLayout();
            // 
            // dgclasses
            // 
            dgclasses.BackgroundColor = Color.LightCoral;
            dgclasses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgclasses.Location = new Point(985, 234);
            dgclasses.Name = "dgclasses";
            dgclasses.RowHeadersWidth = 62;
            dgclasses.Size = new Size(452, 573);
            dgclasses.TabIndex = 0;
            dgclasses.CellContentClick += dgclasses_CellContentClick;
            // 
            // lblClassname
            // 
            lblClassname.BackColor = Color.Coral;
            lblClassname.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblClassname.Location = new Point(126, 234);
            lblClassname.Name = "lblClassname";
            lblClassname.Size = new Size(189, 41);
            lblClassname.TabIndex = 1;
            lblClassname.Text = "Class Name";
            lblClassname.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbClasses
            // 
            cmbClasses.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            cmbClasses.FormattingEnabled = true;
            cmbClasses.Items.AddRange(new object[] { "Class 1", "Class 2", "Class 3", "Class 4", "Class 5", "Class 6", "Class 7", "Class 8", "Class 9", "Class 10" });
            cmbClasses.Location = new Point(387, 236);
            cmbClasses.Name = "cmbClasses";
            cmbClasses.Size = new Size(242, 44);
            cmbClasses.TabIndex = 1;
            cmbClasses.SelectedIndexChanged += cmbClasses_SelectedIndexChanged;
            // 
            // lblFee
            // 
            lblFee.BackColor = Color.Coral;
            lblFee.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblFee.Location = new Point(129, 330);
            lblFee.Name = "lblFee";
            lblFee.Size = new Size(186, 44);
            lblFee.TabIndex = 2;
            lblFee.Text = "Fee";
            lblFee.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtfee
            // 
            txtfee.BackColor = SystemColors.Window;
            txtfee.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            txtfee.Location = new Point(387, 329);
            txtfee.Name = "txtfee";
            txtfee.Size = new Size(242, 45);
            txtfee.TabIndex = 2;
            txtfee.TextChanged += txtfee_TextChanged;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DarkSalmon;
            btnUpdate.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnUpdate.Location = new Point(387, 429);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(242, 69);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update Fee";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnclear
            // 
            btnclear.BackColor = Color.Linen;
            btnclear.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnclear.Location = new Point(504, 531);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(112, 63);
            btnclear.TabIndex = 4;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = false;
            btnclear.Click += btnclear_Click;
            // 
            // ClassForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1924, 1050);
            Controls.Add(btnclear);
            Controls.Add(btnUpdate);
            Controls.Add(txtfee);
            Controls.Add(lblFee);
            Controls.Add(cmbClasses);
            Controls.Add(lblClassname);
            Controls.Add(dgclasses);
            Name = "ClassForm";
            Text = "ClassForm";
            Load += ClassForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgclasses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgclasses;
        private Label lblClassname;
        private ComboBox cmbClasses;
        private Label lblFee;
        private TextBox txtfee;
        private Button btnUpdate;
        private Button btnclear;
    }
}