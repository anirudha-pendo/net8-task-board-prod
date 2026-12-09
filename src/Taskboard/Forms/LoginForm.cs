using System.Collections.Generic;
using Pendo.Desktop;
using Taskboard.Data;

namespace Taskboard.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            btnSignIn.Enabled = false;
        }

        private void credentials_TextChanged(object sender, EventArgs e)
        {
            btnSignIn.Enabled = txtEmail.Text.Trim().Length > 0 && txtPassword.Text.Length > 0;
            lblError.Text = "";
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            var result = AuthService.SignIn(txtEmail.Text, txtPassword.Text);
            switch (result.Status)
            {
                case SignInStatus.Success:
                    Session.Start(result.User, result.Account);
                    PendoSdk.Identify(Session.CurrentUser.Id.ToString(), visitorMetadata: new Dictionary<string, object>
                    {
                        ["email"] = Session.CurrentUser.Email,
                        ["fullName"] = Session.CurrentUser.FullName,
                        ["role"] = Session.CurrentUser.Role.ToString(),
                        ["accountId"] = Session.CurrentUser.AccountId,
                        ["theme"] = Session.CurrentUser.Theme,
                        ["createdAt"] = Session.CurrentUser.CreatedAt,
                        ["lastLoginAt"] = Session.CurrentUser.LastLoginAt,
                    });
                    ActivityRepository.Record("signed in");
                    // Tracks a successful sign-in that started a session.
                    PendoSdk.Track("Signed in", new Dictionary<string, object>
                    {
                        { "role", result.User.Role.ToString() },
                        { "plan", result.Account.Plan.ToString() },
                    });
                    AppNavigator.Current.ShowDashboard();
                    break;
                case SignInStatus.UnknownEmail:
                    lblError.Text = "No account uses that email. Create one with Sign up.";
                    break;
                case SignInStatus.WrongPassword:
                    lblError.Text = $"Wrong password. {result.AttemptsLeft} attempt(s) left before a short lockout.";
                    txtPassword.SelectAll();
                    txtPassword.Focus();
                    break;
                case SignInStatus.LockedOut:
                    lblError.Text = $"Too many attempts. Try again after {result.LockedUntil.Value.ToLocalTime():t}.";
                    break;
            }
        }

        private void lnkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AppNavigator.Current.ShowSignUp();
        }

        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "Ask your company's Taskboard owner to reset your password from the Team screen.",
                "Forgot password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
