using System.Collections.Generic;
using Pendo.Desktop;
using Taskboard.Data;

namespace Taskboard.Forms
{
    /// <summary>Dialog for creating a task in a project, or editing one.</summary>
    public partial class TaskEditForm : Form
    {
        private readonly Project _project;
        private readonly TaskItem _task;

        public TaskEditForm(Project project, TaskItem task)
        {
            InitializeComponent();
            _project = project;
            _task = task;
            Text = task == null ? $"New task in {project.Name}" : "Edit task";

            var members = UserRepository.ListByAccount(Session.CurrentAccount.Id);
            cmbAssignee.DisplayMember = nameof(User.FullName);
            cmbAssignee.Items.Add(new User { Id = 0, FullName = "Unassigned" });
            foreach (var member in members) cmbAssignee.Items.Add(member);
            cmbPriority.DataSource = Enum.GetValues<Priority>();
            cmbStatus.DataSource = Enum.GetValues<TaskState>();

            if (task == null)
            {
                cmbAssignee.SelectedItem = members.FirstOrDefault(m => m.Id == Session.CurrentUser.Id);
                dtpDueDate.Value = DateTime.Today.AddDays(7);
                chkHasDueDate.Checked = true;
                cmbStatus.Enabled = false;
                return;
            }

            txtTaskTitle.Text = task.Title;
            txtTaskDescription.Text = task.Description;
            cmbAssignee.SelectedIndex = task.AssigneeId.HasValue ? members.FindIndex(m => m.Id == task.AssigneeId) + 1 : 0;
            chkHasDueDate.Checked = task.DueDate.HasValue;
            dtpDueDate.Value = task.DueDate ?? DateTime.Today.AddDays(7);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (_task != null)
            {
                cmbPriority.SelectedItem = _task.Priority;
                cmbStatus.SelectedItem = _task.State;
            }
            else
            {
                cmbPriority.SelectedItem = Priority.Medium;
            }
        }

        private void chkHasDueDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpDueDate.Enabled = chkHasDueDate.Checked;
        }

        private void btnSaveTask_Click(object sender, EventArgs e)
        {
            var title = txtTaskTitle.Text.Trim();
            if (title.Length < 3)
            {
                lblError.Text = "Task title needs at least 3 characters.";
                return;
            }

            var assignee = cmbAssignee.SelectedItem as User;
            var assigneeOrNone = assignee == null || assignee.Id == 0 ? null : assignee;
            DateTime? dueDate = chkHasDueDate.Checked ? dtpDueDate.Value.Date : null;
            var priority = (Priority)cmbPriority.SelectedItem;

            if (_task == null)
            {
                TaskRepository.Create(_project, title, txtTaskDescription.Text.Trim(), assigneeOrNone, priority, dueDate);
                ActivityRepository.Record($"added task {title} to {_project.Name}");
                // Tracks a new task added to a project.
                PendoSdk.Track("Task created", new Dictionary<string, object>
                {
                    { "priority", priority.ToString() },
                    { "has_due_date", dueDate.HasValue },
                    { "is_assigned", assigneeOrNone != null },
                    { "assigned_to_self", assigneeOrNone?.Id == Session.CurrentUser.Id },
                });
            }
            else
            {
                var previousAssignee = _task.AssigneeId;
                var previousState = _task.State;
                _task.Title = title;
                _task.Description = txtTaskDescription.Text.Trim();
                _task.AssigneeId = assigneeOrNone?.Id;
                _task.Priority = priority;
                _task.State = (TaskState)cmbStatus.SelectedItem;
                _task.DueDate = dueDate;
                TaskRepository.Save(_task);
                ActivityRepository.Record(previousAssignee != _task.AssigneeId && assigneeOrNone != null
                    ? $"assigned task {title} to {assigneeOrNone.FullName}"
                    : $"updated task {title}");
                // Tracks a save of an existing task's fields.
                PendoSdk.Track("Task updated", new Dictionary<string, object>
                {
                    { "status", _task.State.ToString() },
                    { "priority", priority.ToString() },
                    { "has_due_date", dueDate.HasValue },
                    { "status_changed", previousState != _task.State },
                    { "assignee_changed", previousAssignee != _task.AssigneeId },
                });
                if (previousAssignee != _task.AssigneeId && assigneeOrNone != null)
                {
                    // Tracks a task assigned to a different teammate.
                    PendoSdk.Track("Task reassigned", new Dictionary<string, object>
                    {
                        { "was_unassigned", !previousAssignee.HasValue },
                        { "assigned_to_self", assigneeOrNone.Id == Session.CurrentUser.Id },
                        { "status", _task.State.ToString() },
                    });
                }
            }
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
