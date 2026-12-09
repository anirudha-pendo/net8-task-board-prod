namespace Taskboard.Forms
{
    partial class TeamForm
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
            lblSeats = new Label();
            lblAdminOnly = new Label();
            btnInviteMember = new Button();
            gridMembers = new DataGridView();
            colFullName = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colLastLogin = new DataGridViewTextBoxColumn();
            grpManage = new GroupBox();
            lblRole = new Label();
            cmbRole = new ComboBox();
            btnChangeRole = new Button();
            btnResetPassword = new Button();
            btnRemoveMember = new Button();
            ((System.ComponentModel.ISupportInitialize)gridMembers).BeginInit();
            grpManage.SuspendLayout();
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
            lblTitle.Text = "Team";
            //
            // lblSeats
            //
            lblSeats.AutoSize = true;
            lblSeats.Location = new Point(26, 100);
            lblSeats.Name = "lblSeats";
            //
            // lblAdminOnly
            //
            lblAdminOnly.AutoSize = true;
            lblAdminOnly.ForeColor = Color.DimGray;
            lblAdminOnly.Location = new Point(26, 120);
            lblAdminOnly.Name = "lblAdminOnly";
            lblAdminOnly.Text = "Only owners and admins can manage the team.";
            //
            // btnInviteMember
            //
            btnInviteMember.Location = new Point(880, 95);
            btnInviteMember.Name = "btnInviteMember";
            btnInviteMember.Size = new Size(145, 32);
            btnInviteMember.TabIndex = 0;
            btnInviteMember.Text = "Invite member";
            btnInviteMember.UseVisualStyleBackColor = true;
            btnInviteMember.Click += btnInviteMember_Click;
            //
            // gridMembers
            //
            gridMembers.AllowUserToAddRows = false;
            gridMembers.AllowUserToDeleteRows = false;
            gridMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridMembers.Columns.AddRange(new DataGridViewColumn[] { colFullName, colEmail, colRole, colLastLogin });
            gridMembers.Location = new Point(24, 145);
            gridMembers.MultiSelect = false;
            gridMembers.Name = "gridMembers";
            gridMembers.ReadOnly = true;
            gridMembers.RowHeadersVisible = false;
            gridMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridMembers.Size = new Size(720, 420);
            gridMembers.TabIndex = 1;
            gridMembers.SelectionChanged += gridMembers_SelectionChanged;
            colFullName.DataPropertyName = "FullName";
            colFullName.HeaderText = "Name";
            colFullName.Name = "colFullName";
            colEmail.DataPropertyName = "Email";
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colRole.DataPropertyName = "Role";
            colRole.FillWeight = 50F;
            colRole.HeaderText = "Role";
            colRole.Name = "colRole";
            colLastLogin.DataPropertyName = "LastLoginAt";
            colLastLogin.DefaultCellStyle.Format = "d MMM HH:mm";
            colLastLogin.FillWeight = 60F;
            colLastLogin.HeaderText = "Last sign in";
            colLastLogin.Name = "colLastLogin";
            //
            // grpManage
            //
            grpManage.Controls.Add(lblRole);
            grpManage.Controls.Add(cmbRole);
            grpManage.Controls.Add(btnChangeRole);
            grpManage.Controls.Add(btnResetPassword);
            grpManage.Controls.Add(btnRemoveMember);
            grpManage.Location = new Point(765, 145);
            grpManage.Name = "grpManage";
            grpManage.Size = new Size(260, 230);
            grpManage.TabIndex = 2;
            grpManage.TabStop = false;
            grpManage.Text = "Selected member";
            //
            // lblRole
            //
            lblRole.AutoSize = true;
            lblRole.Location = new Point(15, 28);
            lblRole.Name = "lblRole";
            lblRole.Text = "Role";
            //
            // cmbRole
            //
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Location = new Point(15, 48);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(130, 23);
            cmbRole.TabIndex = 0;
            //
            // btnChangeRole
            //
            btnChangeRole.Location = new Point(150, 46);
            btnChangeRole.Name = "btnChangeRole";
            btnChangeRole.Size = new Size(95, 27);
            btnChangeRole.TabIndex = 1;
            btnChangeRole.Text = "Change role";
            btnChangeRole.UseVisualStyleBackColor = true;
            btnChangeRole.Click += btnChangeRole_Click;
            //
            // btnResetPassword
            //
            btnResetPassword.Location = new Point(15, 100);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(230, 32);
            btnResetPassword.TabIndex = 2;
            btnResetPassword.Text = "Reset password";
            btnResetPassword.UseVisualStyleBackColor = true;
            btnResetPassword.Click += btnResetPassword_Click;
            //
            // btnRemoveMember
            //
            btnRemoveMember.ForeColor = Color.Firebrick;
            btnRemoveMember.Location = new Point(15, 145);
            btnRemoveMember.Name = "btnRemoveMember";
            btnRemoveMember.Size = new Size(230, 32);
            btnRemoveMember.TabIndex = 3;
            btnRemoveMember.Text = "Remove from team";
            btnRemoveMember.UseVisualStyleBackColor = true;
            btnRemoveMember.Click += btnRemoveMember_Click;
            //
            // TeamForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 590);
            Controls.Add(lblTitle);
            Controls.Add(lblSeats);
            Controls.Add(lblAdminOnly);
            Controls.Add(btnInviteMember);
            Controls.Add(gridMembers);
            Controls.Add(grpManage);
            Controls.Add(navBar);
            Name = "TeamForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Taskboard - Team";
            ((System.ComponentModel.ISupportInitialize)gridMembers).EndInit();
            grpManage.ResumeLayout(false);
            grpManage.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Controls.NavBar navBar;
        private Label lblTitle;
        private Label lblSeats;
        private Label lblAdminOnly;
        private Button btnInviteMember;
        private DataGridView gridMembers;
        private DataGridViewTextBoxColumn colFullName;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colRole;
        private DataGridViewTextBoxColumn colLastLogin;
        private GroupBox grpManage;
        private Label lblRole;
        private ComboBox cmbRole;
        private Button btnChangeRole;
        private Button btnResetPassword;
        private Button btnRemoveMember;
    }
}
