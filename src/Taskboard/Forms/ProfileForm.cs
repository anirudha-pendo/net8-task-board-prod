using System.Collections.Generic;
using Pendo.Desktop;
using Taskboard.Data;

namespace Taskboard.Forms
{
    /// <summary>The signed-in person's details, preferences and password.</summary>
    public partial class ProfileForm : Form
    {
        public ProfileForm()
        {
            InitializeComponent();
            cmbTheme.Items.AddRange(new object[] { "Light", "Dark", "System" });
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            var user = Session.CurrentUser;
            txtProfileName.Text = user.FullName;
            txtProfileEmail.Text = user.Email;
            lblProfileRole.Text = $"{user.Role} at {Session.CurrentAccount.Name}";
            cmbTheme.SelectedItem = user.Theme;
            chkEmailNotifications.Checked = user.EmailNotifications;
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            var name = txtProfileName.Text.Trim();
            var email = txtProfileEmail.Text.Trim();
            if (name.Length < 2 || !AuthService.IsValidEmail(email))
            {
                MessageBox.Show("Enter your name and a valid email.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!email.Equals(Session.CurrentUser.Email, StringComparison.OrdinalIgnoreCase) && UserRepository.EmailExists(email))
            {
                MessageBox.Show("That email is already used by another account.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var nameChanged = name != Session.CurrentUser.FullName;
            var emailChanged = !email.Equals(Session.CurrentUser.Email, StringComparison.OrdinalIgnoreCase);
            UserRepository.UpdateProfile(Session.CurrentUser.Id, name, email);
            UserRepository.UpdatePreferences(Session.CurrentUser.Id, (string)cmbTheme.SelectedItem, chkEmailNotifications.Checked);
            Session.RefreshUser();
            ActivityRepository.Record("updated their profile");
            // Tracks a save of the person's name, email or preferences.
            PendoSdk.Track("Profile saved", new Dictionary<string, object>
            {
                { "name_changed", nameChanged },
                { "email_changed", emailChanged },
                { "theme", Session.CurrentUser.Theme },
                { "email_notifications", Session.CurrentUser.EmailNotifications },
            });
            MessageBox.Show("Profile saved.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            var check = AuthService.SignIn(Session.CurrentUser.Email, txtCurrentPassword.Text);
            if (check.Status != SignInStatus.Success)
            {
                lblPasswordError.Text = "Current password is wrong.";
                return;
            }
            var problem = AuthService.CheckPasswordStrength(txtNewPassword.Text);
            if (problem != null)
            {
                lblPasswordError.Text = problem;
                return;
            }
            if (txtNewPassword.Text != txtConfirmNewPassword.Text)
            {
                lblPasswordError.Text = "New passwords do not match.";
                return;
            }
            UserRepository.SetPassword(Session.CurrentUser.Id, txtNewPassword.Text);
            ActivityRepository.Record("changed their password");
            // Tracks the person setting a new password.
            PendoSdk.Track("Password changed");
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();
            txtConfirmNewPassword.Clear();
            lblPasswordError.Text = "";
            MessageBox.Show("Password changed.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSignOutProfile_Click(object sender, EventArgs e)
        {
            AppNavigator.Current.LogOut();
        }
    }
}
