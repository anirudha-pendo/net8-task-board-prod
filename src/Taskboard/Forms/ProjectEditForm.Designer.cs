namespace Taskboard.Forms
{
    partial class ProjectEditForm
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
            lblProjectName = new Label();
            txtProjectName = new TextBox();
            lblProjectDescription = new Label();
            txtProjectDescription = new TextBox();
            lblError = new Label();
            btnSaveProject = new Button();
            btnCancel = new Button();
            SuspendLayout();
            //
            // lblProjectName
            //
            lblProjectName.AutoSize = true;
            lblProjectName.Location = new Point(20, 20);
            lblProjectName.Name = "lblProjectName";
            lblProjectName.Text = "Project name";
            //
            // txtProjectName
            //
            txtProjectName.Location = new Point(20, 40);
            txtProjectName.Name = "txtProjectName";
            txtProjectName.Size = new Size(380, 23);
            txtProjectName.TabIndex = 0;
            //
            // lblProjectDescription
            //
            lblProjectDescription.AutoSize = true;
            lblProjectDescription.Location = new Point(20, 75);
            lblProjectDescription.Name = "lblProjectDescription";
            lblProjectDescription.Text = "Description";
            //
            // txtProjectDescription
            //
            txtProjectDescription.Location = new Point(20, 95);
            txtProjectDescription.Multiline = true;
            txtProjectDescription.Name = "txtProjectDescription";
            txtProjectDescription.Size = new Size(380, 90);
            txtProjectDescription.TabIndex = 1;
            //
            // lblError
            //
            lblError.ForeColor = Color.Firebrick;
            lblError.Location = new Point(20, 192);
            lblError.Name = "lblError";
            lblError.Size = new Size(380, 20);
            //
            // btnSaveProject
            //
            btnSaveProject.Location = new Point(220, 218);
            btnSaveProject.Name = "btnSaveProject";
            btnSaveProject.Size = new Size(90, 30);
            btnSaveProject.TabIndex = 2;
            btnSaveProject.Text = "Save";
            btnSaveProject.UseVisualStyleBackColor = true;
            btnSaveProject.Click += btnSaveProject_Click;
            //
            // btnCancel
            //
            btnCancel.Location = new Point(310, 218);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 30);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            //
            // ProjectEditForm
            //
            AcceptButton = btnSaveProject;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(420, 265);
            Controls.Add(lblProjectName);
            Controls.Add(txtProjectName);
            Controls.Add(lblProjectDescription);
            Controls.Add(txtProjectDescription);
            Controls.Add(lblError);
            Controls.Add(btnSaveProject);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProjectEditForm";
            StartPosition = FormStartPosition.CenterParent;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblProjectName;
        private TextBox txtProjectName;
        private Label lblProjectDescription;
        private TextBox txtProjectDescription;
        private Label lblError;
        private Button btnSaveProject;
        private Button btnCancel;
    }
}
