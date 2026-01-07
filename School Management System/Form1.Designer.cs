namespace School_Management_System
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblLoginheading = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            txtusername = new TextBox();
            txtpassword = new TextBox();
            btnLogin = new Button();
            btnclear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblLoginheading
            // 
            lblLoginheading.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblLoginheading.Location = new Point(481, 38);
            lblLoginheading.Name = "lblLoginheading";
            lblLoginheading.Size = new Size(540, 164);
            lblLoginheading.TabIndex = 0;
            lblLoginheading.Text = "Login";
            lblLoginheading.TextAlign = ContentAlignment.MiddleCenter;
            lblLoginheading.Click += lblLoginheading_Click;
            // 
            // lblUsername
            // 
            lblUsername.BackColor = Color.Coral;
            lblUsername.Location = new Point(447, 310);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(184, 47);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            lblUsername.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPassword
            // 
            lblPassword.BackColor = Color.Coral;
            lblPassword.Location = new Point(447, 396);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(184, 47);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            lblPassword.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtusername
            // 
            txtusername.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            txtusername.Location = new Point(718, 310);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(332, 47);
            txtusername.TabIndex = 1;
            txtusername.TextChanged += txtusername_TextChanged;
            // 
            // txtpassword
            // 
            txtpassword.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            txtpassword.Location = new Point(718, 396);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(332, 47);
            txtpassword.TabIndex = 2;
            txtpassword.UseSystemPasswordChar = true;
            txtpassword.TextChanged += textBox2_TextChanged;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Coral;
            btnLogin.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnLogin.Location = new Point(718, 584);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(332, 92);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "LOG IN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnclear
            // 
            btnclear.BackColor = Color.DarkSalmon;
            btnclear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnclear.Location = new Point(938, 488);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(112, 61);
            btnclear.TabIndex = 4;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = false;
            btnclear.Click += btnclear_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Linen;
            btnExit.ForeColor = Color.Black;
            btnExit.Location = new Point(832, 723);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(130, 75);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1507, 944);
            Controls.Add(btnExit);
            Controls.Add(btnclear);
            Controls.Add(btnLogin);
            Controls.Add(txtpassword);
            Controls.Add(txtusername);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Controls.Add(lblLoginheading);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Name = "Form1";
            Text = "Login";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLoginheading;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtusername;
        private TextBox txtpassword;
        private Button btnLogin;
        private Button btnclear;
        private Button btnExit;
    }
}
