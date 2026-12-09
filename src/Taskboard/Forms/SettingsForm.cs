using System.Collections.Generic;
using Pendo.Desktop;
using Taskboard.Data;

namespace Taskboard.Forms
{
    /// <summary>Company settings (owners and admins) and the plan.</summary>
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            cmbSettingsIndustry.Items.AddRange(new object[] { "Software", "Logistics", "Design", "Retail", "Healthcare", "Education", "Other" });
            cmbNewPlan.DataSource = Enum.GetValues<Plan>();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            var account = Session.CurrentAccount;
            txtCompanyName.Text = account.Name;
            cmbSettingsIndustry.SelectedItem = account.Industry;
            lblCurrentPlan.Text = $"Current plan: {account.Plan} (up to {AccountRepository.MemberLimit(account.Plan)} members)";
            cmbNewPlan.SelectedItem = account.Plan;
            lblCreated.Text = $"Workspace created {account.CreatedAt.ToLocalTime():d MMM yyyy}";

            grpCompany.Enabled = Session.IsAdmin;
            grpPlan.Enabled = Session.CurrentUser.Role == UserRole.Owner;
            lblPermissions.Visible = !Session.IsAdmin;
        }

        private void btnSaveCompany_Click(object sender, EventArgs e)
        {
            var name = txtCompanyName.Text.Trim();
            if (name.Length < 2)
            {
                MessageBox.Show("Company name needs at least 2 characters.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var industry = (string)cmbSettingsIndustry.SelectedItem;
            var nameChanged = name != Session.CurrentAccount.Name;
            var industryChanged = industry != Session.CurrentAccount.Industry;
            AccountRepository.UpdateDetails(Session.CurrentAccount.Id, name, industry);
            Session.RefreshAccount();
            ActivityRepository.Record("updated company settings");
            // Tracks a save of the company name or industry.
            PendoSdk.Track("Company settings saved", new Dictionary<string, object>
            {
                { "industry", industry },
                { "name_changed", nameChanged },
                { "industry_changed", industryChanged },
            });
            MessageBox.Show("Company settings saved.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnChangePlan_Click(object sender, EventArgs e)
        {
            var current = Session.CurrentAccount.Plan;
            var target = (Plan)cmbNewPlan.SelectedItem;
            if (target == current) return;

            var members = UserRepository.ListByAccount(Session.CurrentAccount.Id).Count;
            if (members > AccountRepository.MemberLimit(target))
            {
                MessageBox.Show($"You have {members} members. The {target} plan allows {AccountRepository.MemberLimit(target)}.",
                    "Cannot change plan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var verb = target > current ? "Upgrade" : "Downgrade";
            if (MessageBox.Show($"{verb} from {current} to {target}?", $"{verb} plan", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            AccountRepository.ChangePlan(Session.CurrentAccount.Id, target);
            Session.RefreshAccount();
            ActivityRepository.Record($"{verb.ToLowerInvariant()}d the plan from {current} to {target}");
            // Tracks the company moving to a higher or a lower plan.
            PendoSdk.Track(target > current ? "Plan upgraded" : "Plan downgraded", new Dictionary<string, object>
            {
                { "from_plan", current.ToString() },
                { "to_plan", target.ToString() },
                { "member_count", members },
            });
            AppNavigator.Current.Navigate(new SettingsForm());
        }
    }
}
