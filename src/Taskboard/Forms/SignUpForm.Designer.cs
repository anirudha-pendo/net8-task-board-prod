namespace Taskboard.Forms
{
    partial class SignUpForm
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
            grpYou = new GroupBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblPasswordHint = new Label();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            grpCompany = new GroupBox();
            lblCompany = new Label();
            txtCompany = new TextBox();
            lblIndustry = new Label();
            cmbIndustry = new ComboBox();
            lblPlan = new Label();
            cmbPlan = new ComboBox();
            chkAcceptTerms = new CheckBox();
            btnCreateAccount = new Button();
            lblError = new Label();
            lnkBackToSignIn = new LinkLabel();
            grpYou.SuspendLayout();
            grpCompany.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Create your Taskboard account";
            //
            // grpYou
            //
            grpYou.Controls.Add(lblFullName);
            grpYou.Controls.Add(txtFullName);
            grpYou.Controls.Add(lblEmail);
            grpYou.Controls.Add(txtEmail);
            grpYou.Controls.Add(lblPassword);
            grpYou.Controls.Add(txtPassword);
            grpYou.Controls.Add(lblPasswordHint);
            grpYou.Controls.Add(lblConfirmPassword);
            grpYou.Controls.Add(txtConfirmPassword);
            grpYou.Location = new Point(30, 65);
            grpYou.Name = "grpYou";
            grpYou.Size = new Size(380, 250);
            grpYou.TabIndex = 0;
            grpYou.TabStop = false;
            grpYou.Text = "About you";
            //
            // lblFullName
            //
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(15, 25);
            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Full name";
            //
            // txtFullName
            //
            txtFullName.Location = new Point(15, 45);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(345, 23);
            txtFullName.TabIndex = 0;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(15, 75);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Work email";
            //
            // txtEmail
            //
            txtEmail.Location = new Point(15, 95);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(345, 23);
            txtEmail.TabIndex = 1;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(15, 125);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            //
            // txtPassword
            //
            txtPassword.Location = new Point(15, 145);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(345, 23);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += txtPassword_TextChanged;
            //
            // lblPasswordHint
            //
            lblPasswordHint.AutoSize = true;
            lblPasswordHint.ForeColor = Color.DimGray;
            lblPasswordHint.Location = new Point(15, 171);
            lblPasswordHint.Name = "lblPasswordHint";
            lblPasswordHint.Text = "At least 8 characters, one upper-case letter and one number.";
            //
            // lblConfirmPassword
            //
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Location = new Point(15, 192);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Text = "Confirm password";
            //
            // txtConfirmPassword
            //
            txtConfirmPassword.Location = new Point(15, 212);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(345, 23);
            txtConfirmPassword.TabIndex = 3;
            txtConfirmPassword.UseSystemPasswordChar = true;
            //
            // grpCompany
            //
            grpCompany.Controls.Add(lblCompany);
            grpCompany.Controls.Add(txtCompany);
            grpCompany.Controls.Add(lblIndustry);
            grpCompany.Controls.Add(cmbIndustry);
            grpCompany.Controls.Add(lblPlan);
            grpCompany.Controls.Add(cmbPlan);
            grpCompany.Location = new Point(30, 325);
            grpCompany.Name = "grpCompany";
            grpCompany.Size = new Size(380, 140);
            grpCompany.TabIndex = 1;
            grpCompany.TabStop = false;
            grpCompany.Text = "Your company";
            //
            // lblCompany
            //
            lblCompany.AutoSize = true;
            lblCompany.Location = new Point(15, 25);
            lblCompany.Name = "lblCompany";
            lblCompany.Text = "Company name";
            //
            // txtCompany
            //
            txtCompany.Location = new Point(15, 45);
            txtCompany.Name = "txtCompany";
            txtCompany.Size = new Size(345, 23);
            txtCompany.TabIndex = 0;
            //
            // lblIndustry
            //
            lblIndustry.AutoSize = true;
            lblIndustry.Location = new Point(15, 80);
            lblIndustry.Name = "lblIndustry";
            lblIndustry.Text = "Industry";
            //
            // cmbIndustry
            //
            cmbIndustry.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIndustry.Location = new Point(15, 100);
            cmbIndustry.Name = "cmbIndustry";
            cmbIndustry.Size = new Size(165, 23);
            cmbIndustry.TabIndex = 1;
            //
            // lblPlan
            //
            lblPlan.AutoSize = true;
            lblPlan.Location = new Point(195, 80);
            lblPlan.Name = "lblPlan";
            lblPlan.Text = "Plan";
            //
            // cmbPlan
            //
            cmbPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlan.Location = new Point(195, 100);
            cmbPlan.Name = "cmbPlan";
            cmbPlan.Size = new Size(165, 23);
            cmbPlan.TabIndex = 2;
            //
            // chkAcceptTerms
            //
            chkAcceptTerms.AutoSize = true;
            chkAcceptTerms.Location = new Point(32, 475);
            chkAcceptTerms.Name = "chkAcceptTerms";
            chkAcceptTerms.TabIndex = 2;
            chkAcceptTerms.Text = "I accept the terms of service";
            //
            // btnCreateAccount
            //
            btnCreateAccount.Location = new Point(30, 505);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(380, 34);
            btnCreateAccount.TabIndex = 3;
            btnCreateAccount.Text = "Create account";
            btnCreateAccount.UseVisualStyleBackColor = true;
            btnCreateAccount.Click += btnCreateAccount_Click;
            //
            // lblError
            //
            lblError.ForeColor = Color.Firebrick;
            lblError.Location = new Point(30, 545);
            lblError.Name = "lblError";
            lblError.Size = new Size(380, 22);
            //
            // lnkBackToSignIn
            //
            lnkBackToSignIn.AutoSize = true;
            lnkBackToSignIn.Location = new Point(30, 572);
            lnkBackToSignIn.Name = "lnkBackToSignIn";
            lnkBackToSignIn.TabIndex = 4;
            lnkBackToSignIn.TabStop = true;
            lnkBackToSignIn.Text = "Already have an account? Sign in";
            lnkBackToSignIn.LinkClicked += lnkBackToSignIn_LinkClicked;
            //
            // SignUpForm
            //
            AcceptButton = btnCreateAccount;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(440, 605);
            Controls.Add(lblTitle);
            Controls.Add(grpYou);
            Controls.Add(grpCompany);
            Controls.Add(chkAcceptTerms);
            Controls.Add(btnCreateAccount);
            Controls.Add(lblError);
            Controls.Add(lnkBackToSignIn);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "SignUpForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Taskboard - Sign up";
            grpYou.ResumeLayout(false);
            grpYou.PerformLayout();
            grpCompany.ResumeLayout(false);
            grpCompany.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private GroupBox grpYou;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblPasswordHint;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private GroupBox grpCompany;
        private Label lblCompany;
        private TextBox txtCompany;
        private Label lblIndustry;
        private ComboBox cmbIndustry;
        private Label lblPlan;
        private ComboBox cmbPlan;
        private CheckBox chkAcceptTerms;
        private Button btnCreateAccount;
        private Label lblError;
        private LinkLabel lnkBackToSignIn;
    }
}
