using System.Collections.Generic;
using Pendo.Desktop;
using Taskboard.Data;

namespace Taskboard.Forms
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
            cmbIndustry.Items.AddRange(new object[] { "Software", "Logistics", "Design", "Retail", "Healthcare", "Education", "Other" });
            cmbIndustry.SelectedIndex = 0;
            cmbPlan.DataSource = Enum.GetValues<Plan>();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            var problem = AuthService.CheckPasswordStrength(txtPassword.Text);
            lblPasswordHint.ForeColor = problem == null ? Color.SeaGreen : Color.DimGray;
            lblPasswordHint.Text = problem ?? "Strong password.";
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            var error = ValidateSignUp();
            if (error != null)
            {
                lblError.Text = error;
                return;
            }

            var (user, account) = AuthService.SignUp(
                txtFullName.Text, txtEmail.Text, txtPassword.Text, txtCompany.Text, (string)cmbIndustry.SelectedItem, (Plan)cmbPlan.SelectedItem);
            Session.Start(user, account);
            ActivityRepository.Record($"created the {account.Name} workspace");
            // Tracks a new user and company workspace, with the owner signed in.
            PendoSdk.Track("Company workspace created", new Dictionary<string, object>
            {
                { "plan", account.Plan.ToString() },
                { "industry", account.Industry },
            });
            MessageBox.Show($"Welcome to Taskboard, {user.FullName}!", "Account created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AppNavigator.Current.ShowDashboard();
        }

        private string ValidateSignUp()
        {
            if (txtFullName.Text.Trim().Length < 2) return "Enter your full name.";
            if (!AuthService.IsValidEmail(txtEmail.Text)) return "Enter a valid work email.";
            if (UserRepository.EmailExists(txtEmail.Text)) return "That email already has an account. Sign in instead.";
            var passwordProblem = AuthService.CheckPasswordStrength(txtPassword.Text);
            if (passwordProblem != null) return passwordProblem;
            if (txtPassword.Text != txtConfirmPassword.Text) return "Passwords do not match.";
            if (txtCompany.Text.Trim().Length < 2) return "Enter your company name.";
            if (!chkAcceptTerms.Checked) return "Accept the terms of service to continue.";
            return null;
        }

        private void lnkBackToSignIn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AppNavigator.Current.ShowLogin();
        }
    }
}
