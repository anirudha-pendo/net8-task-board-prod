namespace Taskboard.Forms
{
    partial class ProfileForm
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
            navBar = new Controls.NavBar();
            lblTitle = new Label();
            lblProfileRole = new Label();
            grpDetails = new GroupBox();
            lblProfileName = new Label();
            txtProfileName = new TextBox();
            lblProfileEmail = new Label();
            txtProfileEmail = new TextBox();
            lblTheme = new Label();
            cmbTheme = new ComboBox();
            chkEmailNotifications = new CheckBox();
            btnSaveProfile = new Button();
            grpPassword = new GroupBox();
            lblCurrentPassword = new Label();
            txtCurrentPassword = new TextBox();
            lblNewPassword = new Label();
            txtNewPassword = new TextBox();
            lblConfirmNewPassword = new Label();
            txtConfirmNewPassword = new TextBox();
            lblPasswordError = new Label();
            btnChangePassword = new Button();
            btnSignOutProfile = new Button();
            grpDetails.SuspendLayout();
            grpPassword.SuspendLayout();
            SuspendLayout();
            //
            // navBar
            //
            navBar.Name = "navBar";
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.Location = new Point(24, 62);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Your profile";
            //
            // lblProfileRole
            //
            lblProfileRole.AutoSize = true;
            lblProfileRole.ForeColor = Color.DimGray;
            lblProfileRole.Location = new Point(26, 100);
            lblProfileRole.Name = "lblProfileRole";
            //
            // grpDetails
            //
            grpDetails.Controls.Add(lblProfileName);
            grpDetails.Controls.Add(txtProfileName);
            grpDetails.Controls.Add(lblProfileEmail);
            grpDetails.Controls.Add(txtProfileEmail);
            grpDetails.Controls.Add(lblTheme);
            grpDetails.Controls.Add(cmbTheme);
            grpDetails.Controls.Add(chkEmailNotifications);
            grpDetails.Controls.Add(btnSaveProfile);
            grpDetails.Location = new Point(24, 130);
            grpDetails.Name = "grpDetails";
            grpDetails.Size = new Size(460, 300);
            grpDetails.TabIndex = 0;
            grpDetails.TabStop = false;
            grpDetails.Text = "Details and preferences";
            //
            // lblProfileName
            //
            lblProfileName.AutoSize = true;
            lblProfileName.Location = new Point(15, 28);
            lblProfileName.Name = "lblProfileName";
            lblProfileName.Text = "Full name";
            //
            // txtProfileName
            //
            txtProfileName.Location = new Point(15, 48);
            txtProfileName.Name = "txtProfileName";
            txtProfileName.Size = new Size(425, 23);
            txtProfileName.TabIndex = 0;
            //
            // lblProfileEmail
            //
            lblProfileEmail.AutoSize = true;
            lblProfileEmail.Location = new Point(15, 82);
            lblProfileEmail.Name = "lblProfileEmail";
            lblProfileEmail.Text = "Email";
            //
            // txtProfileEmail
            //
            txtProfileEmail.Location = new Point(15, 102);
            txtProfileEmail.Name = "txtProfileEmail";
            txtProfileEmail.Size = new Size(425, 23);
            txtProfileEmail.TabIndex = 1;
            //
            // lblTheme
            //
            lblTheme.AutoSize = true;
            lblTheme.Location = new Point(15, 136);
            lblTheme.Name = "lblTheme";
            lblTheme.Text = "Theme";
            //
            // cmbTheme
            //
            cmbTheme.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTheme.Location = new Point(15, 156);
            cmbTheme.Name = "cmbTheme";
            cmbTheme.Size = new Size(160, 23);
            cmbTheme.TabIndex = 2;
            //
            // chkEmailNotifications
            //
            chkEmailNotifications.AutoSize = true;
            chkEmailNotifications.Location = new Point(15, 195);
            chkEmailNotifications.Name = "chkEmailNotifications";
            chkEmailNotifications.TabIndex = 3;
            chkEmailNotifications.Text = "Email me when a task is assigned to me";
            //
            // btnSaveProfile
            //
            btnSaveProfile.Location = new Point(15, 245);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Size = new Size(140, 32);
            btnSaveProfile.TabIndex = 4;
            btnSaveProfile.Text = "Save profile";
            btnSaveProfile.UseVisualStyleBackColor = true;
            btnSaveProfile.Click += btnSaveProfile_Click;
            //
            // grpPassword
            //
            grpPassword.Controls.Add(lblCurrentPassword);
            grpPassword.Controls.Add(txtCurrentPassword);
            grpPassword.Controls.Add(lblNewPassword);
            grpPassword.Controls.Add(txtNewPassword);
            grpPassword.Controls.Add(lblConfirmNewPassword);
            grpPassword.Controls.Add(txtConfirmNewPassword);
            grpPassword.Controls.Add(lblPasswordError);
            grpPassword.Controls.Add(btnChangePassword);
            grpPassword.Location = new Point(510, 130);
            grpPassword.Name = "grpPassword";
            grpPassword.Size = new Size(460, 300);
            grpPassword.TabIndex = 1;
            grpPassword.TabStop = false;
            grpPassword.Text = "Change password";
            //
            // lblCurrentPassword
            //
            lblCurrentPassword.AutoSize = true;
            lblCurrentPassword.Location = new Point(15, 28);
            lblCurrentPassword.Name = "lblCurrentPassword";
            lblCurrentPassword.Text = "Current password";
            //
            // txtCurrentPassword
            //
            txtCurrentPassword.Location = new Point(15, 48);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.Size = new Size(425, 23);
            txtCurrentPassword.TabIndex = 0;
            txtCurrentPassword.UseSystemPasswordChar = true;
            //
            // lblNewPassword
            //
            lblNewPassword.AutoSize = true;
            lblNewPassword.Location = new Point(15, 82);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Text = "New password";
            //
            // txtNewPassword
            //
            txtNewPassword.Location = new Point(15, 102);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(425, 23);
            txtNewPassword.TabIndex = 1;
            txtNewPassword.UseSystemPasswordChar = true;
            //
            // lblConfirmNewPassword
            //
            lblConfirmNewPassword.AutoSize = true;
            lblConfirmNewPassword.Location = new Point(15, 136);
            lblConfirmNewPassword.Name = "lblConfirmNewPassword";
            lblConfirmNewPassword.Text = "Confirm new password";
            //
            // txtConfirmNewPassword
            //
            txtConfirmNewPassword.Location = new Point(15, 156);
            txtConfirmNewPassword.Name = "txtConfirmNewPassword";
            txtConfirmNewPassword.Size = new Size(425, 23);
            txtConfirmNewPassword.TabIndex = 2;
            txtConfirmNewPassword.UseSystemPasswordChar = true;
            //
            // lblPasswordError
            //
            lblPasswordError.ForeColor = Color.Firebrick;
            lblPasswordError.Location = new Point(15, 195);
            lblPasswordError.Name = "lblPasswordError";
            lblPasswordError.Size = new Size(425, 40);
            //
            // btnChangePassword
            //
            btnChangePassword.Location = new Point(15, 245);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(160, 32);
            btnChangePassword.TabIndex = 3;
            btnChangePassword.Text = "Change password";
            btnChangePassword.UseVisualStyleBackColor = true;
            btnChangePassword.Click += btnChangePassword_Click;
            //
            // btnSignOutProfile
            //
            btnSignOutProfile.Location = new Point(24, 450);
            btnSignOutProfile.Name = "btnSignOutProfile";
            btnSignOutProfile.Size = new Size(140, 32);
            btnSignOutProfile.TabIndex = 2;
            btnSignOutProfile.Text = "Sign out";
            btnSignOutProfile.UseVisualStyleBackColor = true;
            btnSignOutProfile.Click += btnSignOutProfile_Click;
            //
            // ProfileForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 590);
            Controls.Add(lblTitle);
            Controls.Add(lblProfileRole);
            Controls.Add(grpDetails);
            Controls.Add(grpPassword);
            Controls.Add(btnSignOutProfile);
            Controls.Add(navBar);
            Name = "ProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Taskboard - Profile";
            grpDetails.ResumeLayout(false);
            grpDetails.PerformLayout();
            grpPassword.ResumeLayout(false);
            grpPassword.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Controls.NavBar navBar;
        private Label lblTitle;
        private Label lblProfileRole;
        private GroupBox grpDetails;
        private Label lblProfileName;
        private TextBox txtProfileName;
        private Label lblProfileEmail;
        private TextBox txtProfileEmail;
        private Label lblTheme;
        private ComboBox cmbTheme;
        private CheckBox chkEmailNotifications;
        private Button btnSaveProfile;
        private GroupBox grpPassword;
        private Label lblCurrentPassword;
        private TextBox txtCurrentPassword;
        private Label lblNewPassword;
        private TextBox txtNewPassword;
        private Label lblConfirmNewPassword;
        private TextBox txtConfirmNewPassword;
        private Label lblPasswordError;
        private Button btnChangePassword;
        private Button btnSignOutProfile;
    }
}
