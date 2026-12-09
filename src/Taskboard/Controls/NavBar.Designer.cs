namespace Taskboard.Controls
{
    partial class NavBar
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
            flowNav = new FlowLayoutPanel();
            btnNavDashboard = new Button();
            btnNavProjects = new Button();
            btnNavTeam = new Button();
            btnNavReports = new Button();
            btnNavSettings = new Button();
            btnNavProfile = new Button();
            btnLogOut = new Button();
            lblSignedInAs = new Label();
            flowNav.SuspendLayout();
            SuspendLayout();
            //
            // flowNav
            //
            flowNav.Controls.Add(btnNavDashboard);
            flowNav.Controls.Add(btnNavProjects);
            flowNav.Controls.Add(btnNavTeam);
            flowNav.Controls.Add(btnNavReports);
            flowNav.Controls.Add(btnNavSettings);
            flowNav.Controls.Add(btnNavProfile);
            flowNav.Controls.Add(btnLogOut);
            flowNav.Dock = DockStyle.Left;
            flowNav.Location = new Point(0, 0);
            flowNav.Name = "flowNav";
            flowNav.Padding = new Padding(6, 8, 0, 0);
            flowNav.Size = new Size(700, 48);
            flowNav.TabIndex = 0;
            //
            // btnNavDashboard
            //
            btnNavDashboard.Name = "btnNavDashboard";
            btnNavDashboard.Size = new Size(92, 30);
            btnNavDashboard.TabIndex = 0;
            btnNavDashboard.Text = "Dashboard";
            btnNavDashboard.UseVisualStyleBackColor = true;
            btnNavDashboard.Click += btnNavDashboard_Click;
            //
            // btnNavProjects
            //
            btnNavProjects.Name = "btnNavProjects";
            btnNavProjects.Size = new Size(92, 30);
            btnNavProjects.TabIndex = 1;
            btnNavProjects.Text = "Projects";
            btnNavProjects.UseVisualStyleBackColor = true;
            btnNavProjects.Click += btnNavProjects_Click;
            //
            // btnNavTeam
            //
            btnNavTeam.Name = "btnNavTeam";
            btnNavTeam.Size = new Size(92, 30);
            btnNavTeam.TabIndex = 2;
            btnNavTeam.Text = "Team";
            btnNavTeam.UseVisualStyleBackColor = true;
            btnNavTeam.Click += btnNavTeam_Click;
            //
            // btnNavReports
            //
            btnNavReports.Name = "btnNavReports";
            btnNavReports.Size = new Size(92, 30);
            btnNavReports.TabIndex = 3;
            btnNavReports.Text = "Reports";
            btnNavReports.UseVisualStyleBackColor = true;
            btnNavReports.Click += btnNavReports_Click;
            //
            // btnNavSettings
            //
            btnNavSettings.Name = "btnNavSettings";
            btnNavSettings.Size = new Size(92, 30);
            btnNavSettings.TabIndex = 4;
            btnNavSettings.Text = "Settings";
            btnNavSettings.UseVisualStyleBackColor = true;
            btnNavSettings.Click += btnNavSettings_Click;
            //
            // btnNavProfile
            //
            btnNavProfile.Name = "btnNavProfile";
            btnNavProfile.Size = new Size(92, 30);
            btnNavProfile.TabIndex = 5;
            btnNavProfile.Text = "Profile";
            btnNavProfile.UseVisualStyleBackColor = true;
            btnNavProfile.Click += btnNavProfile_Click;
            //
            // btnLogOut
            //
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(92, 30);
            btnLogOut.TabIndex = 6;
            btnLogOut.Text = "Log out";
            btnLogOut.UseVisualStyleBackColor = true;
            btnLogOut.Click += btnLogOut_Click;
            //
            // lblSignedInAs
            //
            lblSignedInAs.Dock = DockStyle.Fill;
            lblSignedInAs.Name = "lblSignedInAs";
            lblSignedInAs.Padding = new Padding(0, 0, 12, 0);
            lblSignedInAs.TabIndex = 1;
            lblSignedInAs.TextAlign = ContentAlignment.MiddleRight;
            //
            // NavBar
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(235, 240, 248);
            Controls.Add(lblSignedInAs);
            Controls.Add(flowNav);
            Dock = DockStyle.Top;
            Name = "NavBar";
            Size = new Size(1100, 48);
            flowNav.ResumeLayout(false);
            ResumeLayout(false);
        }

        private FlowLayoutPanel flowNav;
        private Button btnNavDashboard;
        private Button btnNavProjects;
        private Button btnNavTeam;
        private Button btnNavReports;
        private Button btnNavSettings;
        private Button btnNavProfile;
        private Button btnLogOut;
        private Label lblSignedInAs;
    }
}
