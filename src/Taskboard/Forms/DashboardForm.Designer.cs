namespace Taskboard.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            navBar = new Controls.NavBar();
            lblWelcome = new Label();
            grpOpenTasks = new GroupBox();
            lblOpenTasksValue = new Label();
            grpDoneTasks = new GroupBox();
            lblDoneTasksValue = new Label();
            grpOverdue = new GroupBox();
            lblOverdueValue = new Label();
            grpProjects = new GroupBox();
            lblProjectsValue = new Label();
            btnNewProject = new Button();
            btnViewProjects = new Button();
            btnRefresh = new Button();
            lblMyTasks = new Label();
            lvMyTasks = new ListView();
            colTaskTitle = new ColumnHeader();
            colTaskPriority = new ColumnHeader();
            colTaskDue = new ColumnHeader();
            lblActivity = new Label();
            lvActivity = new ListView();
            colActivityWhen = new ColumnHeader();
            colActivityWhat = new ColumnHeader();
            grpOpenTasks.SuspendLayout();
            grpDoneTasks.SuspendLayout();
            grpOverdue.SuspendLayout();
            grpProjects.SuspendLayout();
            SuspendLayout();
            //
            // navBar
            //
            navBar.Name = "navBar";
            //
            // lblWelcome
            //
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblWelcome.Location = new Point(24, 62);
            lblWelcome.Name = "lblWelcome";
            //
            // grpOpenTasks
            //
            grpOpenTasks.Controls.Add(lblOpenTasksValue);
            grpOpenTasks.Location = new Point(24, 105);
            grpOpenTasks.Name = "grpOpenTasks";
            grpOpenTasks.Size = new Size(170, 80);
            grpOpenTasks.Text = "Open tasks";
            //
            // lblOpenTasksValue
            //
            lblOpenTasksValue.Dock = DockStyle.Fill;
            lblOpenTasksValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblOpenTasksValue.Name = "lblOpenTasksValue";
            lblOpenTasksValue.TextAlign = ContentAlignment.MiddleCenter;
            //
            // grpDoneTasks
            //
            grpDoneTasks.Controls.Add(lblDoneTasksValue);
            grpDoneTasks.Location = new Point(210, 105);
            grpDoneTasks.Name = "grpDoneTasks";
            grpDoneTasks.Size = new Size(170, 80);
            grpDoneTasks.Text = "Done tasks";
            //
            // lblDoneTasksValue
            //
            lblDoneTasksValue.Dock = DockStyle.Fill;
            lblDoneTasksValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblDoneTasksValue.Name = "lblDoneTasksValue";
            lblDoneTasksValue.TextAlign = ContentAlignment.MiddleCenter;
            //
            // grpOverdue
            //
            grpOverdue.Controls.Add(lblOverdueValue);
            grpOverdue.Location = new Point(396, 105);
            grpOverdue.Name = "grpOverdue";
            grpOverdue.Size = new Size(170, 80);
            grpOverdue.Text = "Overdue";
            //
            // lblOverdueValue
            //
            lblOverdueValue.Dock = DockStyle.Fill;
            lblOverdueValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblOverdueValue.ForeColor = Color.Firebrick;
            lblOverdueValue.Name = "lblOverdueValue";
            lblOverdueValue.TextAlign = ContentAlignment.MiddleCenter;
            //
            // grpProjects
            //
            grpProjects.Controls.Add(lblProjectsValue);
            grpProjects.Location = new Point(582, 105);
            grpProjects.Name = "grpProjects";
            grpProjects.Size = new Size(170, 80);
            grpProjects.Text = "Active projects";
            //
            // lblProjectsValue
            //
            lblProjectsValue.Dock = DockStyle.Fill;
            lblProjectsValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblProjectsValue.Name = "lblProjectsValue";
            lblProjectsValue.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnNewProject
            //
            btnNewProject.Location = new Point(780, 110);
            btnNewProject.Name = "btnNewProject";
            btnNewProject.Size = new Size(140, 32);
            btnNewProject.TabIndex = 0;
            btnNewProject.Text = "New project";
            btnNewProject.UseVisualStyleBackColor = true;
            btnNewProject.Click += btnNewProject_Click;
            //
            // btnViewProjects
            //
            btnViewProjects.Location = new Point(780, 150);
            btnViewProjects.Name = "btnViewProjects";
            btnViewProjects.Size = new Size(140, 32);
            btnViewProjects.TabIndex = 1;
            btnViewProjects.Text = "View all projects";
            btnViewProjects.UseVisualStyleBackColor = true;
            btnViewProjects.Click += btnViewProjects_Click;
            //
            // btnRefresh
            //
            btnRefresh.Location = new Point(935, 110);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 32);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            //
            // lblMyTasks
            //
            lblMyTasks.AutoSize = true;
            lblMyTasks.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMyTasks.Location = new Point(24, 205);
            lblMyTasks.Name = "lblMyTasks";
            lblMyTasks.Text = "My open tasks";
            //
            // lvMyTasks
            //
            lvMyTasks.Columns.AddRange(new ColumnHeader[] { colTaskTitle, colTaskPriority, colTaskDue });
            lvMyTasks.FullRowSelect = true;
            lvMyTasks.Location = new Point(24, 230);
            lvMyTasks.MultiSelect = false;
            lvMyTasks.Name = "lvMyTasks";
            lvMyTasks.Size = new Size(480, 330);
            lvMyTasks.TabIndex = 3;
            lvMyTasks.View = View.Details;
            lvMyTasks.DoubleClick += lvMyTasks_DoubleClick;
            colTaskTitle.Text = "Task";
            colTaskTitle.Width = 290;
            colTaskPriority.Text = "Priority";
            colTaskPriority.Width = 80;
            colTaskDue.Text = "Due";
            colTaskDue.Width = 80;
            //
            // lblActivity
            //
            lblActivity.AutoSize = true;
            lblActivity.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblActivity.Location = new Point(530, 205);
            lblActivity.Name = "lblActivity";
            lblActivity.Text = "Recent activity";
            //
            // lvActivity
            //
            lvActivity.Columns.AddRange(new ColumnHeader[] { colActivityWhen, colActivityWhat });
            lvActivity.FullRowSelect = true;
            lvActivity.Location = new Point(530, 230);
            lvActivity.Name = "lvActivity";
            lvActivity.Size = new Size(495, 330);
            lvActivity.TabIndex = 4;
            lvActivity.View = View.Details;
            colActivityWhen.Text = "When";
            colActivityWhen.Width = 100;
            colActivityWhat.Text = "What happened";
            colActivityWhat.Width = 370;
            //
            // DashboardForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 590);
            Controls.Add(lblWelcome);
            Controls.Add(grpOpenTasks);
            Controls.Add(grpDoneTasks);
            Controls.Add(grpOverdue);
            Controls.Add(grpProjects);
            Controls.Add(btnNewProject);
            Controls.Add(btnViewProjects);
            Controls.Add(btnRefresh);
            Controls.Add(lblMyTasks);
            Controls.Add(lvMyTasks);
            Controls.Add(lblActivity);
            Controls.Add(lvActivity);
            Controls.Add(navBar);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Taskboard - Dashboard";
            grpOpenTasks.ResumeLayout(false);
            grpDoneTasks.ResumeLayout(false);
            grpOverdue.ResumeLayout(false);
            grpProjects.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Controls.NavBar navBar;
        private Label lblWelcome;
        private GroupBox grpOpenTasks;
        private Label lblOpenTasksValue;
        private GroupBox grpDoneTasks;
        private Label lblDoneTasksValue;
        private GroupBox grpOverdue;
        private Label lblOverdueValue;
        private GroupBox grpProjects;
        private Label lblProjectsValue;
        private Button btnNewProject;
        private Button btnViewProjects;
        private Button btnRefresh;
        private Label lblMyTasks;
        private ListView lvMyTasks;
        private ColumnHeader colTaskTitle;
        private ColumnHeader colTaskPriority;
        private ColumnHeader colTaskDue;
        private Label lblActivity;
        private ListView lvActivity;
        private ColumnHeader colActivityWhen;
        private ColumnHeader colActivityWhat;
    }
}
