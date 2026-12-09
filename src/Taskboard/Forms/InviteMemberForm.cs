using System.Collections.Generic;
using Pendo.Desktop;
using Taskboard.Data;

namespace Taskboard.Forms
{
    /// <summary>Adds a person to the current company with a temporary password.</summary>
    public partial class InviteMemberForm : Form
    {
        public InviteMemberForm()
        {
            InitializeComponent();
            cmbInviteRole.DataSource = new[] { UserRole.Member, UserRole.Admin };
        }

        private void btnSendInvite_Click(object sender, EventArgs e)
        {
            var name = txtInviteName.Text.Trim();
            var email = txtInviteEmail.Text.Trim();
            if (name.Length < 2)
            {
                lblError.Text = "Enter the person's name.";
                return;
            }
            if (!AuthService.IsValidEmail(email))
            {
                lblError.Text = "Enter a valid email.";
                return;
            }
            if (UserRepository.EmailExists(email))
            {
                lblError.Text = "That email already has a Taskboard account.";
                return;
            }

            var role = (UserRole)cmbInviteRole.SelectedItem;
            var temporary = PasswordHasher.TemporaryPassword();
            UserRepository.Create(Session.CurrentAccount, name, email, temporary, role);
            ActivityRepository.Record($"invited {name} as {role}");
            // Tracks a new teammate account created in the company with a temporary password.
            PendoSdk.Track("Member invited", new Dictionary<string, object>
            {
                { "role", role.ToString() },
                { "plan", Session.CurrentAccount.Plan.ToString() },
            });
            MessageBox.Show($"{name} can now sign in with:\n\n{email}\n{temporary}\n\nShare the temporary password privately.",
                "Member invited", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
