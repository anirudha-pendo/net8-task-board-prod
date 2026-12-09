namespace Taskboard.Forms
{
    partial class ProjectsForm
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
            lblTitle = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            chkShowArchived = new CheckBox();
            btnNewProject = new Button();
            btnOpenProject = new Button();
            btnEditProject = new Button();
            btnArchiveProject = new Button();
            gridProjects = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colOpen = new DataGridViewTextBoxColumn();
            colDone = new DataGridViewTextBoxColumn();
            colArchived = new DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)gridProjects).BeginInit();
            SuspendLayout();
            //
            // navBar
            //
            navBar.Name = "navBar";
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.Location = new Point(24, 62);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Projects";
            //
            // lblSearch
            //
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(24, 112);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Search";
            //
            // txtSearch
            //
            txtSearch.Location = new Point(75, 108);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Project name";
            txtSearch.Size = new Size(240, 23);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            //
            // chkShowArchived
            //
            chkShowArchived.AutoSize = true;
            chkShowArchived.Location = new Point(335, 110);
            chkShowArchived.Name = "chkShowArchived";
            chkShowArchived.TabIndex = 1;
            chkShowArchived.Text = "Show archived";
            chkShowArchived.CheckedChanged += chkShowArchived_CheckedChanged;
            //
            // btnNewProject
            //
            btnNewProject.Location = new Point(560, 104);
            btnNewProject.Name = "btnNewProject";
            btnNewProject.Size = new Size(110, 30);
            btnNewProject.TabIndex = 2;
            btnNewProject.Text = "New project";
            btnNewProject.UseVisualStyleBackColor = true;
            btnNewProject.Click += btnNewProject_Click;
            //
            // btnOpenProject
            //
            btnOpenProject.Location = new Point(680, 104);
            btnOpenProject.Name = "btnOpenProject";
            btnOpenProject.Size = new Size(110, 30);
            btnOpenProject.TabIndex = 3;
            btnOpenProject.Text = "Open";
            btnOpenProject.UseVisualStyleBackColor = true;
            btnOpenProject.Click += btnOpenProject_Click;
            //
            // btnEditProject
            //
            btnEditProject.Location = new Point(800, 104);
            btnEditProject.Name = "btnEditProject";
            btnEditProject.Size = new Size(110, 30);
            btnEditProject.TabIndex = 4;
            btnEditProject.Text = "Edit";
            btnEditProject.UseVisualStyleBackColor = true;
            btnEditProject.Click += btnEditProject_Click;
            //
            // btnArchiveProject
            //
            btnArchiveProject.Location = new Point(920, 104);
            btnArchiveProject.Name = "btnArchiveProject";
            btnArchiveProject.Size = new Size(105, 30);
            btnArchiveProject.TabIndex = 5;
            btnArchiveProject.Text = "Archive";
            btnArchiveProject.UseVisualStyleBackColor = true;
            btnArchiveProject.Click += btnArchiveProject_Click;
            //
            // gridProjects
            //
            gridProjects.AllowUserToAddRows = false;
            gridProjects.AllowUserToDeleteRows = false;
            gridProjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridProjects.Columns.AddRange(new DataGridViewColumn[] { colName, colDescription, colOpen, colDone, colArchived });
            gridProjects.Location = new Point(24, 145);
            gridProjects.MultiSelect = false;
            gridProjects.Name = "gridProjects";
            gridProjects.ReadOnly = true;
            gridProjects.RowHeadersVisible = false;
            gridProjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridProjects.Size = new Size(1001, 420);
            gridProjects.TabIndex = 6;
            gridProjects.CellDoubleClick += gridProjects_CellDoubleClick;
            gridProjects.SelectionChanged += gridProjects_SelectionChanged;
            colName.DataPropertyName = "Name";
            colName.FillWeight = 30F;
            colName.HeaderText = "Project";
            colName.Name = "colName";
            colDescription.DataPropertyName = "Description";
            colDescription.FillWeight = 50F;
            colDescription.HeaderText = "Description";
            colDescription.Name = "colDescription";
            colOpen.DataPropertyName = "OpenTasks";
            colOpen.FillWeight = 8F;
            colOpen.HeaderText = "Open";
            colOpen.Name = "colOpen";
            colDone.DataPropertyName = "DoneTasks";
            colDone.FillWeight = 8F;
            colDone.HeaderText = "Done";
            colDone.Name = "colDone";
            colArchived.DataPropertyName = "Archived";
            colArchived.FillWeight = 8F;
            colArchived.HeaderText = "Archived";
            colArchived.Name = "colArchived";
            //
            // ProjectsForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 590);
            Controls.Add(lblTitle);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(chkShowArchived);
            Controls.Add(btnNewProject);
            Controls.Add(btnOpenProject);
            Controls.Add(btnEditProject);
            Controls.Add(btnArchiveProject);
            Controls.Add(gridProjects);
            Controls.Add(navBar);
            Name = "ProjectsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Taskboard - Projects";
            ((System.ComponentModel.ISupportInitialize)gridProjects).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Controls.NavBar navBar;
        private Label lblTitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private CheckBox chkShowArchived;
        private Button btnNewProject;
        private Button btnOpenProject;
        private Button btnEditProject;
        private Button btnArchiveProject;
        private DataGridView gridProjects;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colOpen;
        private DataGridViewTextBoxColumn colDone;
        private DataGridViewCheckBoxColumn colArchived;
    }
}
