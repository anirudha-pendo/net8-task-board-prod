using System.Collections.Generic;
using Pendo.Desktop;
using Taskboard.Data;

namespace Taskboard.Forms
{
    public partial class ProjectsForm : Form
    {
        public ProjectsForm()
        {
            InitializeComponent();
            gridProjects.AutoGenerateColumns = false;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadProjects();
        }

        private void LoadProjects()
        {
            gridProjects.DataSource = ProjectRepository.List(Session.CurrentAccount.Id, chkShowArchived.Checked, txtSearch.Text);
            UpdateButtons();
        }

        private Project SelectedProject => gridProjects.CurrentRow?.DataBoundItem as Project;

        private void UpdateButtons()
        {
            var project = SelectedProject;
            btnOpenProject.Enabled = project != null;
            btnEditProject.Enabled = project != null;
            btnArchiveProject.Enabled = project != null && Session.IsAdmin;
            btnArchiveProject.Text = project?.Archived == true ? "Restore" : "Archive";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadProjects();

        private void chkShowArchived_CheckedChanged(object sender, EventArgs e) => LoadProjects();

        private void gridProjects_SelectionChanged(object sender, EventArgs e) => UpdateButtons();

        private void gridProjects_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) OpenSelected();
        }

        private void btnOpenProject_Click(object sender, EventArgs e) => OpenSelected();

        private void OpenSelected()
        {
            if (SelectedProject != null)
            {
                AppNavigator.Current.Navigate(new ProjectDetailForm(SelectedProject.Id));
            }
        }

        private void btnNewProject_Click(object sender, EventArgs e)
        {
            using var dialog = new ProjectEditForm(null);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                LoadProjects();
            }
        }

        private void btnEditProject_Click(object sender, EventArgs e)
        {
            using var dialog = new ProjectEditForm(SelectedProject);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                LoadProjects();
            }
        }

        private void btnArchiveProject_Click(object sender, EventArgs e)
        {
            var project = SelectedProject;
            var archive = !project.Archived;
            var verb = archive ? "Archive" : "Restore";
            if (MessageBox.Show($"{verb} \"{project.Name}\"?", verb, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            ProjectRepository.SetArchived(project.Id, archive);
            ActivityRepository.Record($"{(archive ? "archived" : "restored")} project {project.Name}");
            // Tracks a project moving to the archived state, or an archived project becoming active again.
            PendoSdk.Track(archive ? "Project archived" : "Project restored", new Dictionary<string, object>
            {
                { "open_tasks", project.OpenTasks },
                { "done_tasks", project.DoneTasks },
            });
            LoadProjects();
        }
    }
}
