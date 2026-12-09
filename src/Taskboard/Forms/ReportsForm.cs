using System.Collections.Generic;
using System.Text;
using Pendo.Desktop;
using Taskboard.Data;

namespace Taskboard.Forms
{
    /// <summary>Task report for the company, filtered by date, status and assignee, with CSV export.</summary>
    public partial class ReportsForm : Form
    {
        private List<TaskItem> _rows = new();

        public ReportsForm()
        {
            InitializeComponent();
            gridReport.AutoGenerateColumns = false;
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
            cmbReportStatus.Items.AddRange(new object[] { "Any status", "To do", "In progress", "Done" });
            cmbReportStatus.SelectedIndex = 0;
            cmbReportAssignee.DisplayMember = nameof(User.FullName);
            cmbReportAssignee.Items.Add(new User { Id = 0, FullName = "Anyone" });
            foreach (var member in UserRepository.ListByAccount(Session.CurrentAccount.Id)) cmbReportAssignee.Items.Add(member);
            cmbReportAssignee.SelectedIndex = 0;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RunReport();
        }

        private void btnRunReport_Click(object sender, EventArgs e) => RunReport();

        private void RunReport()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("The start date must be before the end date.", "Report", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaskState? state = cmbReportStatus.SelectedIndex switch
            {
                1 => TaskState.Todo,
                2 => TaskState.InProgress,
                3 => TaskState.Done,
                _ => null,
            };
            var assignee = (User)cmbReportAssignee.SelectedItem;
            _rows = TaskRepository.Report(Session.CurrentAccount.Id, dtpFrom.Value.Date, dtpTo.Value.Date, state, assignee.Id == 0 ? null : assignee.Id);
            gridReport.DataSource = _rows;

            var done = _rows.Count(t => t.State == TaskState.Done);
            lblReportSummary.Text = _rows.Count == 0
                ? "No tasks match these filters."
                : $"{_rows.Count} tasks, {done} done ({done * 100 / _rows.Count}%)";
            btnExportCsv.Enabled = _rows.Count > 0;
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv",
                FileName = $"taskboard-report-{DateTime.Today:yyyy-MM-dd}.csv",
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            var csv = new StringBuilder("Task,Assignee,Status,Priority,Created,Due,Completed\n");
            foreach (var t in _rows)
            {
                csv.AppendLine(string.Join(",",
                    Quote(t.Title), Quote(t.AssigneeName), t.State, t.Priority,
                    t.CreatedAt.ToString("yyyy-MM-dd"), t.DueDate?.ToString("yyyy-MM-dd"), t.CompletedAt?.ToString("yyyy-MM-dd")));
            }
            File.WriteAllText(dialog.FileName, csv.ToString());
            ActivityRepository.Record($"exported a report of {_rows.Count} tasks");
            // Tracks a CSV file of report rows written to disk.
            PendoSdk.Track("Report exported", new Dictionary<string, object>
            {
                { "row_count", _rows.Count },
                { "done_count", _rows.Count(t => t.State == TaskState.Done) },
            });
            MessageBox.Show($"Saved {_rows.Count} rows to {dialog.FileName}", "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string Quote(string value) => "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
    }
}
