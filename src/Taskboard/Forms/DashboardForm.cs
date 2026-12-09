using Taskboard.Data;

namespace Taskboard.Forms
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            lblWelcome.Text = $"Good to see you, {Session.CurrentUser.FullName.Split(' ')[0]}";
            LoadSummary();
        }

        private void LoadSummary()
        {
            var (open, done, overdue) = TaskRepository.CountsForAccount(Session.CurrentAccount.Id);
            var projects = ProjectRepository.List(Session.CurrentAccount.Id, includeArchived: false, search: "");
            lblOpenTasksValue.Text = open.ToString();
            lblDoneTasksValue.Text = done.ToString();
            lblOverdueValue.Text = overdue.ToString();
            lblProjectsValue.Text = projects.Count.ToString();

            lvMyTasks.Items.Clear();
            foreach (var task in TaskRepository.ListAssignedTo(Session.CurrentUser.Id))
            {
                var item = new ListViewItem(task.Title) { Tag = task };
                item.SubItems.Add(task.Priority.ToString());
                item.SubItems.Add(task.DueDate?.ToString("d MMM") ?? "-");
                lvMyTasks.Items.Add(item);
            }

            lvActivity.Items.Clear();
            foreach (var entry in ActivityRepository.Recent(Session.CurrentAccount.Id, 20))
            {
                var item = new ListViewItem(entry.CreatedAt.ToLocalTime().ToString("d MMM HH:mm"));
                item.SubItems.Add($"{entry.UserName} {entry.Text}");
                lvActivity.Items.Add(item);
            }
        }

        private void btnNewProject_Click(object sender, EventArgs e)
        {
            using var dialog = new ProjectEditForm(null);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                AppNavigator.Current.Navigate(new ProjectDetailForm(dialog.SavedProjectId));
            }
        }

        private void btnViewProjects_Click(object sender, EventArgs e)
        {
            AppNavigator.Current.Navigate(new ProjectsForm());
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSummary();
        }

        private void lvMyTasks_DoubleClick(object sender, EventArgs e)
        {
            if (lvMyTasks.SelectedItems.Count == 1 && lvMyTasks.SelectedItems[0].Tag is TaskItem task)
            {
                AppNavigator.Current.Navigate(new ProjectDetailForm(task.ProjectId));
            }
        }
    }
}
