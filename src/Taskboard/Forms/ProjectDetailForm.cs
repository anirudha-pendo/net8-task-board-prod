using System.Collections.Generic;
using Pendo.Desktop;
using Taskboard.Data;

namespace Taskboard.Forms
{
    public partial class ProjectDetailForm : Form
    {
        private readonly long _projectId;

        public ProjectDetailForm(long projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            gridTasks.AutoGenerateColumns = false;
            cmbStatusFilter.Items.AddRange(new object[] { "All tasks", "To do", "In progress", "Done" });
            cmbStatusFilter.SelectedIndex = 0;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadProject();
        }

        private TaskState? StatusFilter => cmbStatusFilter.SelectedIndex switch
        {
            1 => TaskState.Todo,
            2 => TaskState.InProgress,
            3 => TaskState.Done,
            _ => null,
        };

        private TaskItem SelectedTask => gridTasks.CurrentRow?.DataBoundItem as TaskItem;

        private void LoadProject()
        {
            var project = ProjectRepository.Get(_projectId);
            lblProjectName.Text = project.Name;
            lblProjectDescription.Text = project.Description;
            var total = project.OpenTasks + project.DoneTasks;
            progressProject.Value = total == 0 ? 0 : project.DoneTasks * 100 / total;
            lblProgress.Text = $"{project.DoneTasks} of {total} tasks done";
            gridTasks.DataSource = TaskRepository.ListByProject(_projectId, StatusFilter);
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            var task = SelectedTask;
            btnEditTask.Enabled = task != null;
            btnCompleteTask.Enabled = task != null && task.State != TaskState.Done;
            btnDeleteTask.Enabled = task != null && Session.IsAdmin;
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated) LoadProject();
        }

        private void gridTasks_SelectionChanged(object sender, EventArgs e) => UpdateButtons();

        private void gridTasks_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) EditSelected();
        }

        private void btnNewTask_Click(object sender, EventArgs e)
        {
            using var dialog = new TaskEditForm(ProjectRepository.Get(_projectId), null);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                LoadProject();
            }
        }

        private void btnEditTask_Click(object sender, EventArgs e) => EditSelected();

        private void EditSelected()
        {
            if (SelectedTask == null) return;
            using var dialog = new TaskEditForm(ProjectRepository.Get(_projectId), SelectedTask);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                LoadProject();
            }
        }

        private void btnCompleteTask_Click(object sender, EventArgs e)
        {
            var task = SelectedTask;
            TaskRepository.Complete(task.Id);
            ActivityRepository.Record($"completed task {task.Title}");
            // Tracks a task reaching the Done state.
            PendoSdk.Track("Task completed", new Dictionary<string, object>
            {
                { "previous_status", task.State.ToString() },
                { "priority", task.Priority.ToString() },
                { "is_assigned", task.AssigneeId.HasValue },
                { "was_overdue", task.DueDate.HasValue && task.DueDate.Value.Date < DateTime.Today },
            });
            LoadProject();
        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            var task = SelectedTask;
            if (MessageBox.Show($"Delete task \"{task.Title}\"? This cannot be undone.", "Delete task",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }
            TaskRepository.Delete(task.Id);
            ActivityRepository.Record($"deleted task {task.Title}");
            // Tracks a task being permanently removed.
            PendoSdk.Track("Task deleted", new Dictionary<string, object>
            {
                { "status", task.State.ToString() },
                { "priority", task.Priority.ToString() },
                { "is_assigned", task.AssigneeId.HasValue },
            });
            LoadProject();
        }

        private void btnBackToProjects_Click(object sender, EventArgs e)
        {
            AppNavigator.Current.Navigate(new ProjectsForm());
        }
    }
}
