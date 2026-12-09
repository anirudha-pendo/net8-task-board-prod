using System.Collections.Generic;
using Pendo.Desktop;
using Taskboard.Data;

namespace Taskboard.Forms
{
    /// <summary>Company members. Owners and admins can invite, change roles, reset passwords and remove members.</summary>
    public partial class TeamForm : Form
    {
        public TeamForm()
        {
            InitializeComponent();
            gridMembers.AutoGenerateColumns = false;
            cmbRole.DataSource = new[] { UserRole.Admin, UserRole.Member };
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadMembers();
        }

        private User SelectedMember => gridMembers.CurrentRow?.DataBoundItem as User;

        private void LoadMembers()
        {
            var members = UserRepository.ListByAccount(Session.CurrentAccount.Id);
            gridMembers.DataSource = members;
            var limit = AccountRepository.MemberLimit(Session.CurrentAccount.Plan);
            lblSeats.Text = $"{members.Count} of {limit} seats used on the {Session.CurrentAccount.Plan} plan";
            lblAdminOnly.Visible = !Session.IsAdmin;
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            var member = SelectedMember;
            var canManage = Session.IsAdmin && member != null && member.Role != UserRole.Owner && member.Id != Session.CurrentUser.Id;
            btnInviteMember.Enabled = Session.IsAdmin;
            cmbRole.Enabled = canManage;
            btnChangeRole.Enabled = canManage;
            btnResetPassword.Enabled = canManage;
            btnRemoveMember.Enabled = canManage;
            if (member != null && member.Role != UserRole.Owner)
            {
                cmbRole.SelectedItem = member.Role;
            }
        }

        private void gridMembers_SelectionChanged(object sender, EventArgs e) => UpdateButtons();

        private void btnInviteMember_Click(object sender, EventArgs e)
        {
            var limit = AccountRepository.MemberLimit(Session.CurrentAccount.Plan);
            if (UserRepository.ListByAccount(Session.CurrentAccount.Id).Count >= limit)
            {
                MessageBox.Show($"The {Session.CurrentAccount.Plan} plan allows {limit} members. Upgrade in Settings to add more.",
                    "Seat limit reached", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new InviteMemberForm();
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                LoadMembers();
            }
        }

        private void btnChangeRole_Click(object sender, EventArgs e)
        {
            var member = SelectedMember;
            var role = (UserRole)cmbRole.SelectedItem;
            if (role == member.Role) return;
            UserRepository.ChangeRole(member.Id, role);
            ActivityRepository.Record($"changed {member.FullName}'s role to {role}");
            // Tracks a teammate becoming an Admin or a Member.
            PendoSdk.Track("Member role changed", new Dictionary<string, object>
            {
                { "previous_role", member.Role.ToString() },
                { "new_role", role.ToString() },
            });
            LoadMembers();
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            var member = SelectedMember;
            var temporary = PasswordHasher.TemporaryPassword();
            UserRepository.SetPassword(member.Id, temporary);
            ActivityRepository.Record($"reset the password for {member.FullName}");
            // Tracks an admin issuing a temporary password for a teammate.
            PendoSdk.Track("Member password reset", new Dictionary<string, object>
            {
                { "member_role", member.Role.ToString() },
            });
            MessageBox.Show($"Temporary password for {member.Email}:\n\n{temporary}\n\nShare it with them privately.",
                "Password reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRemoveMember_Click(object sender, EventArgs e)
        {
            var member = SelectedMember;
            if (MessageBox.Show($"Remove {member.FullName} from {Session.CurrentAccount.Name}? Their tasks become unassigned.",
                    "Remove member", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }
            UserRepository.Remove(member.Id);
            ActivityRepository.Record($"removed {member.FullName} from the team");
            // Tracks a teammate no longer belonging to the company.
            PendoSdk.Track("Member removed", new Dictionary<string, object>
            {
                { "member_role", member.Role.ToString() },
            });
            LoadMembers();
        }
    }
}
