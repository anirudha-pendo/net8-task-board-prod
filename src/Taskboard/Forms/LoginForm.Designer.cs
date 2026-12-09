namespace Taskboard.Forms
{
    partial class LoginForm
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

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnSignIn = new Button();
            lblError = new Label();
            lnkForgotPassword = new LinkLabel();
            lnkSignUp = new LinkLabel();
            btnExit = new Button();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(40, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Taskboard";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(42, 72);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Sign in to your company workspace";
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(42, 110);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Work email";
            //
            // txtEmail
            //
            txtEmail.Location = new Point(42, 130);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(300, 23);
            txtEmail.TabIndex = 0;
            txtEmail.TextChanged += credentials_TextChanged;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(42, 165);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            //
            // txtPassword
            //
            txtPassword.Location = new Point(42, 185);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(300, 23);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += credentials_TextChanged;
            //
            // chkShowPassword
            //
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(42, 214);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.TabIndex = 2;
            chkShowPassword.Text = "Show password";
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            //
            // btnSignIn
            //
            btnSignIn.Location = new Point(42, 245);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(300, 34);
            btnSignIn.TabIndex = 3;
            btnSignIn.Text = "Sign in";
            btnSignIn.UseVisualStyleBackColor = true;
            btnSignIn.Click += btnSignIn_Click;
            //
            // lblError
            //
            lblError.ForeColor = Color.Firebrick;
            lblError.Location = new Point(42, 285);
            lblError.Name = "lblError";
            lblError.Size = new Size(300, 36);
            //
            // lnkForgotPassword
            //
            lnkForgotPassword.AutoSize = true;
            lnkForgotPassword.Location = new Point(42, 325);
            lnkForgotPassword.Name = "lnkForgotPassword";
            lnkForgotPassword.TabIndex = 4;
            lnkForgotPassword.TabStop = true;
            lnkForgotPassword.Text = "Forgot password?";
            lnkForgotPassword.LinkClicked += lnkForgotPassword_LinkClicked;
            //
            // lnkSignUp
            //
            lnkSignUp.AutoSize = true;
            lnkSignUp.Location = new Point(42, 350);
            lnkSignUp.Name = "lnkSignUp";
            lnkSignUp.TabIndex = 5;
            lnkSignUp.TabStop = true;
            lnkSignUp.Text = "New to Taskboard? Sign up";
            lnkSignUp.LinkClicked += lnkSignUp_LinkClicked;
            //
            // btnExit
            //
            btnExit.Location = new Point(267, 345);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 27);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            //
            // LoginForm
            //
            AcceptButton = btnSignIn;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 400);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(chkShowPassword);
            Controls.Add(btnSignIn);
            Controls.Add(lblError);
            Controls.Add(lnkForgotPassword);
            Controls.Add(lnkSignUp);
            Controls.Add(btnExit);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Taskboard - Sign in";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnSignIn;
        private Label lblError;
        private LinkLabel lnkForgotPassword;
        private LinkLabel lnkSignUp;
        private Button btnExit;
    }
}
