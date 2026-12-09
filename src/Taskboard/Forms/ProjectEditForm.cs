using System.Collections.Generic;
using Pendo.Desktop;
using Taskboard.Data;

namespace Taskboard.Forms
{
    /// <summary>Dialog for creating a project, or renaming an existing one.</summary>
    public partial class ProjectEditForm : Form
    {
        private readonly Project _project;

        public long SavedProjectId { get; private set; }

        public ProjectEditForm(Project project)
        {
            InitializeComponent();
            _project = project;
            Text = project == null ? "New project" : "Edit project";
            if (project != null)
            {
                txtProjectName.Text = project.Name;
                txtProjectDescription.Text = project.Description;
            }
        }

        private void btnSaveProject_Click(object sender, EventArgs e)
        {
            var name = txtProjectName.Text.Trim();
            if (name.Length < 3)
            {
                lblError.Text = "Project name needs at least 3 characters.";
                return;
            }

            if (_project == null)
            {
                var created = ProjectRepository.Create(Session.CurrentAccount, name, txtProjectDescription.Text.Trim());
                SavedProjectId = created.Id;
                ActivityRepository.Record($"created project {name}");
                // Tracks a new project in the company workspace.
                PendoSdk.Track("Project created", new Dictionary<string, object>
                {
                    { "has_description", txtProjectDescription.Text.Trim().Length > 0 },
                });
            }
            else
            {
                var nameChanged = name != _project.Name;
                var descriptionChanged = txtProjectDescription.Text.Trim() != (_project.Description ?? "");
                ProjectRepository.Update(_project.Id, name, txtProjectDescription.Text.Trim());
                SavedProjectId = _project.Id;
                ActivityRepository.Record($"updated project {name}");
                // Tracks a change to an existing project's name or description.
                PendoSdk.Track("Project updated", new Dictionary<string, object>
                {
                    { "name_changed", nameChanged },
                    { "description_changed", descriptionChanged },
                });
            }
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
