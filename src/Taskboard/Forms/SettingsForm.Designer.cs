namespace Taskboard.Forms
{
    partial class SettingsForm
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
            lblPermissions = new Label();
            grpCompany = new GroupBox();
            lblCompanyName = new Label();
            txtCompanyName = new TextBox();
            lblSettingsIndustry = new Label();
            cmbSettingsIndustry = new ComboBox();
            lblCreated = new Label();
            btnSaveCompany = new Button();
            grpPlan = new GroupBox();
            lblCurrentPlan = new Label();
            lblNewPlan = new Label();
            cmbNewPlan = new ComboBox();
            btnChangePlan = new Button();
            grpCompany.SuspendLayout();
            grpPlan.SuspendLayout();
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
            lblTitle.Text = "Company settings";
            //
            // lblPermissions
            //
            lblPermissions.AutoSize = true;
            lblPermissions.ForeColor = Color.DimGray;
            lblPermissions.Location = new Point(26, 100);
            lblPermissions.Name = "lblPermissions";
            lblPermissions.Text = "Only owners and admins can change company settings.";
            //
            // grpCompany
            //
            grpCompany.Controls.Add(lblCompanyName);
            grpCompany.Controls.Add(txtCompanyName);
            grpCompany.Controls.Add(lblSettingsIndustry);
            grpCompany.Controls.Add(cmbSettingsIndustry);
            grpCompany.Controls.Add(lblCreated);
            grpCompany.Controls.Add(btnSaveCompany);
            grpCompany.Location = new Point(24, 130);
            grpCompany.Name = "grpCompany";
            grpCompany.Size = new Size(460, 230);
            grpCompany.TabIndex = 0;
            grpCompany.TabStop = false;
            grpCompany.Text = "Company";
            //
            // lblCompanyName
            //
            lblCompanyName.AutoSize = true;
            lblCompanyName.Location = new Point(15, 28);
            lblCompanyName.Name = "lblCompanyName";
            lblCompanyName.Text = "Company name";
            //
            // txtCompanyName
            //
            txtCompanyName.Location = new Point(15, 48);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new Size(425, 23);
            txtCompanyName.TabIndex = 0;
            //
            // lblSettingsIndustry
            //
            lblSettingsIndustry.AutoSize = true;
            lblSettingsIndustry.Location = new Point(15, 82);
            lblSettingsIndustry.Name = "lblSettingsIndustry";
            lblSettingsIndustry.Text = "Industry";
            //
            // cmbSettingsIndustry
            //
            cmbSettingsIndustry.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSettingsIndustry.Location = new Point(15, 102);
            cmbSettingsIndustry.Name = "cmbSettingsIndustry";
            cmbSettingsIndustry.Size = new Size(200, 23);
            cmbSettingsIndustry.TabIndex = 1;
            //
            // lblCreated
            //
            lblCreated.AutoSize = true;
            lblCreated.ForeColor = Color.DimGray;
            lblCreated.Location = new Point(15, 140);
            lblCreated.Name = "lblCreated";
            //
            // btnSaveCompany
            //
            btnSaveCompany.Location = new Point(15, 175);
            btnSaveCompany.Name = "btnSaveCompany";
            btnSaveCompany.Size = new Size(140, 32);
            btnSaveCompany.TabIndex = 2;
            btnSaveCompany.Text = "Save settings";
            btnSaveCompany.UseVisualStyleBackColor = true;
            btnSaveCompany.Click += btnSaveCompany_Click;
            //
            // grpPlan
            //
            grpPlan.Controls.Add(lblCurrentPlan);
            grpPlan.Controls.Add(lblNewPlan);
            grpPlan.Controls.Add(cmbNewPlan);
            grpPlan.Controls.Add(btnChangePlan);
            grpPlan.Location = new Point(510, 130);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new Size(460, 230);
            grpPlan.TabIndex = 1;
            grpPlan.TabStop = false;
            grpPlan.Text = "Plan (owner only)";
            //
            // lblCurrentPlan
            //
            lblCurrentPlan.AutoSize = true;
            lblCurrentPlan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCurrentPlan.Location = new Point(15, 30);
            lblCurrentPlan.Name = "lblCurrentPlan";
            //
            // lblNewPlan
            //
            lblNewPlan.AutoSize = true;
            lblNewPlan.Location = new Point(15, 82);
            lblNewPlan.Name = "lblNewPlan";
            lblNewPlan.Text = "Switch to";
            //
            // cmbNewPlan
            //
            cmbNewPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNewPlan.Location = new Point(15, 102);
            cmbNewPlan.Name = "cmbNewPlan";
            cmbNewPlan.Size = new Size(200, 23);
            cmbNewPlan.TabIndex = 0;
            //
            // btnChangePlan
            //
            btnChangePlan.Location = new Point(15, 175);
            btnChangePlan.Name = "btnChangePlan";
            btnChangePlan.Size = new Size(140, 32);
            btnChangePlan.TabIndex = 1;
            btnChangePlan.Text = "Change plan";
            btnChangePlan.UseVisualStyleBackColor = true;
            btnChangePlan.Click += btnChangePlan_Click;
            //
            // SettingsForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 590);
            Controls.Add(lblTitle);
            Controls.Add(lblPermissions);
            Controls.Add(grpCompany);
            Controls.Add(grpPlan);
            Controls.Add(navBar);
            Name = "SettingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Taskboard - Settings";
            grpCompany.ResumeLayout(false);
            grpCompany.PerformLayout();
            grpPlan.ResumeLayout(false);
            grpPlan.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Controls.NavBar navBar;
        private Label lblTitle;
        private Label lblPermissions;
        private GroupBox grpCompany;
        private Label lblCompanyName;
        private TextBox txtCompanyName;
        private Label lblSettingsIndustry;
        private ComboBox cmbSettingsIndustry;
        private Label lblCreated;
        private Button btnSaveCompany;
        private GroupBox grpPlan;
        private Label lblCurrentPlan;
        private Label lblNewPlan;
        private ComboBox cmbNewPlan;
        private Button btnChangePlan;
    }
}
