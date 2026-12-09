using Taskboard.Forms;

namespace Taskboard.Controls
{
    /// <summary>Top navigation shown on every signed-in screen.</summary>
    public partial class NavBar : UserControl
    {
        public NavBar()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Session.CurrentUser != null)
            {
                lblSignedInAs.Text = $"{Session.CurrentUser.FullName} · {Session.CurrentAccount.Name} ({Session.CurrentAccount.Plan})";
            }
        }

        private void btnNavDashboard_Click(object sender, EventArgs e) => AppNavigator.Current.ShowDashboard();

        private void btnNavProjects_Click(object sender, EventArgs e) => AppNavigator.Current.Navigate(new ProjectsForm());

        private void btnNavTeam_Click(object sender, EventArgs e) => AppNavigator.Current.Navigate(new TeamForm());

        private void btnNavReports_Click(object sender, EventArgs e) => AppNavigator.Current.Navigate(new ReportsForm());

        private void btnNavSettings_Click(object sender, EventArgs e) => AppNavigator.Current.Navigate(new SettingsForm());

        private void btnNavProfile_Click(object sender, EventArgs e) => AppNavigator.Current.Navigate(new ProfileForm());

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Log out of Taskboard?", "Log out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                AppNavigator.Current.LogOut();
            }
        }
    }
}
