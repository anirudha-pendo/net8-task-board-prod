namespace Taskboard.Forms
{
    partial class InviteMemberForm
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
            lblInviteName = new Label();
            txtInviteName = new TextBox();
            lblInviteEmail = new Label();
            txtInviteEmail = new TextBox();
            lblInviteRole = new Label();
            cmbInviteRole = new ComboBox();
            lblError = new Label();
            btnSendInvite = new Button();
            btnCancel = new Button();
            SuspendLayout();
            //
            // lblInviteName
            //
            lblInviteName.AutoSize = true;
            lblInviteName.Location = new Point(20, 20);
            lblInviteName.Name = "lblInviteName";
            lblInviteName.Text = "Name";
            //
            // txtInviteName
            //
            txtInviteName.Location = new Point(20, 40);
            txtInviteName.Name = "txtInviteName";
            txtInviteName.Size = new Size(340, 23);
            txtInviteName.TabIndex = 0;
            //
            // lblInviteEmail
            //
            lblInviteEmail.AutoSize = true;
            lblInviteEmail.Location = new Point(20, 72);
            lblInviteEmail.Name = "lblInviteEmail";
            lblInviteEmail.Text = "Email";
            //
            // txtInviteEmail
            //
            txtInviteEmail.Location = new Point(20, 92);
            txtInviteEmail.Name = "txtInviteEmail";
            txtInviteEmail.Size = new Size(340, 23);
            txtInviteEmail.TabIndex = 1;
            //
            // lblInviteRole
            //
            lblInviteRole.AutoSize = true;
            lblInviteRole.Location = new Point(20, 124);
            lblInviteRole.Name = "lblInviteRole";
            lblInviteRole.Text = "Role";
            //
            // cmbInviteRole
            //
            cmbInviteRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbInviteRole.Location = new Point(20, 144);
            cmbInviteRole.Name = "cmbInviteRole";
            cmbInviteRole.Size = new Size(160, 23);
            cmbInviteRole.TabIndex = 2;
            //
            // lblError
            //
            lblError.ForeColor = Color.Firebrick;
            lblError.Location = new Point(20, 175);
            lblError.Name = "lblError";
            lblError.Size = new Size(340, 20);
            //
            // btnSendInvite
            //
            btnSendInvite.Location = new Point(180, 200);
            btnSendInvite.Name = "btnSendInvite";
            btnSendInvite.Size = new Size(90, 30);
            btnSendInvite.TabIndex = 3;
            btnSendInvite.Text = "Invite";
            btnSendInvite.UseVisualStyleBackColor = true;
            btnSendInvite.Click += btnSendInvite_Click;
            //
            // btnCancel
            //
            btnCancel.Location = new Point(270, 200);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 30);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            //
            // InviteMemberForm
            //
            AcceptButton = btnSendInvite;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(380, 248);
            Controls.Add(lblInviteName);
            Controls.Add(txtInviteName);
            Controls.Add(lblInviteEmail);
            Controls.Add(txtInviteEmail);
            Controls.Add(lblInviteRole);
            Controls.Add(cmbInviteRole);
            Controls.Add(lblError);
            Controls.Add(btnSendInvite);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "InviteMemberForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Invite a team member";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblInviteName;
        private TextBox txtInviteName;
        private Label lblInviteEmail;
        private TextBox txtInviteEmail;
        private Label lblInviteRole;
        private ComboBox cmbInviteRole;
        private Label lblError;
        private Button btnSendInvite;
        private Button btnCancel;
    }
}
