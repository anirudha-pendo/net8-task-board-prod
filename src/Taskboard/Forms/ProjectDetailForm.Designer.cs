namespace Taskboard.Forms
{
    partial class ProjectDetailForm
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
            btnBackToProjects = new Button();
            lblProjectName = new Label();
            lblProjectDescription = new Label();
            progressProject = new ProgressBar();
            lblProgress = new Label();
            lblStatusFilter = new Label();
            cmbStatusFilter = new ComboBox();
            btnNewTask = new Button();
            btnEditTask = new Button();
            btnCompleteTask = new Button();
            btnDeleteTask = new Button();
            gridTasks = new DataGridView();
            colTitle = new DataGridViewTextBoxColumn();
            colAssignee = new DataGridViewTextBoxColumn();
            colState = new DataGridViewTextBoxColumn();
            colPriority = new DataGridViewTextBoxColumn();
            colDue = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)gridTasks).BeginInit();
            SuspendLayout();
            //
            // navBar
            //
            navBar.Name = "navBar";
            //
            // btnBackToProjects
            //
            btnBackToProjects.Location = new Point(24, 60);
            btnBackToProjects.Name = "btnBackToProjects";
            btnBackToProjects.Size = new Size(110, 28);
            btnBackToProjects.TabIndex = 0;
            btnBackToProjects.Text = "< All projects";
            btnBackToProjects.UseVisualStyleBackColor = true;
            btnBackToProjects.Click += btnBackToProjects_Click;
            //
            // lblProjectName
            //
            lblProjectName.AutoSize = true;
            lblProjectName.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblProjectName.Location = new Point(24, 95);
            lblProjectName.Name = "lblProjectName";
            //
            // lblProjectDescription
            //
            lblProjectDescription.ForeColor = Color.DimGray;
            lblProjectDescription.Location = new Point(26, 130);
            lblProjectDescription.Name = "lblProjectDescription";
            lblProjectDescription.Size = new Size(600, 20);
            //
            // progressProject
            //
            progressProject.Location = new Point(700, 100);
            progressProject.Name = "progressProject";
            progressProject.Size = new Size(325, 20);
            //
            // lblProgress
            //
            lblProgress.Location = new Point(700, 125);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(325, 20);
            lblProgress.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblStatusFilter
            //
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Location = new Point(24, 170);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Text = "Show";
            //
            // cmbStatusFilter
            //
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Location = new Point(65, 166);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(150, 23);
            cmbStatusFilter.TabIndex = 1;
            cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;
            //
            // btnNewTask
            //
            btnNewTask.Location = new Point(560, 162);
            btnNewTask.Name = "btnNewTask";
            btnNewTask.Size = new Size(110, 30);
            btnNewTask.TabIndex = 2;
            btnNewTask.Text = "New task";
            btnNewTask.UseVisualStyleBackColor = true;
            btnNewTask.Click += btnNewTask_Click;
            //
            // btnEditTask
            //
            btnEditTask.Location = new Point(680, 162);
            btnEditTask.Name = "btnEditTask";
            btnEditTask.Size = new Size(110, 30);
            btnEditTask.TabIndex = 3;
            btnEditTask.Text = "Edit task";
            btnEditTask.UseVisualStyleBackColor = true;
            btnEditTask.Click += btnEditTask_Click;
            //
            // btnCompleteTask
            //
            btnCompleteTask.Location = new Point(800, 162);
            btnCompleteTask.Name = "btnCompleteTask";
            btnCompleteTask.Size = new Size(110, 30);
            btnCompleteTask.TabIndex = 4;
            btnCompleteTask.Text = "Mark complete";
            btnCompleteTask.UseVisualStyleBackColor = true;
            btnCompleteTask.Click += btnCompleteTask_Click;
            //
            // btnDeleteTask
            //
            btnDeleteTask.Location = new Point(920, 162);
            btnDeleteTask.Name = "btnDeleteTask";
            btnDeleteTask.Size = new Size(105, 30);
            btnDeleteTask.TabIndex = 5;
            btnDeleteTask.Text = "Delete";
            btnDeleteTask.UseVisualStyleBackColor = true;
            btnDeleteTask.Click += btnDeleteTask_Click;
            //
            // gridTasks
            //
            gridTasks.AllowUserToAddRows = false;
            gridTasks.AllowUserToDeleteRows = false;
            gridTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridTasks.Columns.AddRange(new DataGridViewColumn[] { colTitle, colAssignee, colState, colPriority, colDue });
            gridTasks.Location = new Point(24, 205);
            gridTasks.MultiSelect = false;
            gridTasks.Name = "gridTasks";
            gridTasks.ReadOnly = true;
            gridTasks.RowHeadersVisible = false;
            gridTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridTasks.Size = new Size(1001, 360);
            gridTasks.TabIndex = 6;
            gridTasks.CellDoubleClick += gridTasks_CellDoubleClick;
            gridTasks.SelectionChanged += gridTasks_SelectionChanged;
            colTitle.DataPropertyName = "Title";
            colTitle.FillWeight = 45F;
            colTitle.HeaderText = "Task";
            colTitle.Name = "colTitle";
            colAssignee.DataPropertyName = "AssigneeName";
            colAssignee.FillWeight = 20F;
            colAssignee.HeaderText = "Assignee";
            colAssignee.Name = "colAssignee";
            colState.DataPropertyName = "State";
            colState.FillWeight = 12F;
            colState.HeaderText = "Status";
            colState.Name = "colState";
            colPriority.DataPropertyName = "Priority";
            colPriority.FillWeight = 10F;
            colPriority.HeaderText = "Priority";
            colPriority.Name = "colPriority";
            colDue.DataPropertyName = "DueDate";
            colDue.DefaultCellStyle.Format = "d MMM yyyy";
            colDue.FillWeight = 13F;
            colDue.HeaderText = "Due";
            colDue.Name = "colDue";
            //
            // ProjectDetailForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 590);
            Controls.Add(btnBackToProjects);
            Controls.Add(lblProjectName);
            Controls.Add(lblProjectDescription);
            Controls.Add(progressProject);
            Controls.Add(lblProgress);
            Controls.Add(lblStatusFilter);
            Controls.Add(cmbStatusFilter);
            Controls.Add(btnNewTask);
            Controls.Add(btnEditTask);
            Controls.Add(btnCompleteTask);
            Controls.Add(btnDeleteTask);
            Controls.Add(gridTasks);
            Controls.Add(navBar);
            Name = "ProjectDetailForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Taskboard - Project";
            ((System.ComponentModel.ISupportInitialize)gridTasks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Controls.NavBar navBar;
        private Button btnBackToProjects;
        private Label lblProjectName;
        private Label lblProjectDescription;
        private ProgressBar progressProject;
        private Label lblProgress;
        private Label lblStatusFilter;
        private ComboBox cmbStatusFilter;
        private Button btnNewTask;
        private Button btnEditTask;
        private Button btnCompleteTask;
        private Button btnDeleteTask;
        private DataGridView gridTasks;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colAssignee;
        private DataGridViewTextBoxColumn colState;
        private DataGridViewTextBoxColumn colPriority;
        private DataGridViewTextBoxColumn colDue;
    }
}
