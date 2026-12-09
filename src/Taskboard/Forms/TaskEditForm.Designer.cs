namespace Taskboard.Forms
{
    partial class TaskEditForm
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
            lblTaskTitle = new Label();
            txtTaskTitle = new TextBox();
            lblTaskDescription = new Label();
            txtTaskDescription = new TextBox();
            lblAssignee = new Label();
            cmbAssignee = new ComboBox();
            lblPriority = new Label();
            cmbPriority = new ComboBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            chkHasDueDate = new CheckBox();
            dtpDueDate = new DateTimePicker();
            lblError = new Label();
            btnSaveTask = new Button();
            btnCancel = new Button();
            SuspendLayout();
            //
            // lblTaskTitle
            //
            lblTaskTitle.AutoSize = true;
            lblTaskTitle.Location = new Point(20, 20);
            lblTaskTitle.Name = "lblTaskTitle";
            lblTaskTitle.Text = "Title";
            //
            // txtTaskTitle
            //
            txtTaskTitle.Location = new Point(20, 40);
            txtTaskTitle.Name = "txtTaskTitle";
            txtTaskTitle.Size = new Size(420, 23);
            txtTaskTitle.TabIndex = 0;
            //
            // lblTaskDescription
            //
            lblTaskDescription.AutoSize = true;
            lblTaskDescription.Location = new Point(20, 72);
            lblTaskDescription.Name = "lblTaskDescription";
            lblTaskDescription.Text = "Details";
            //
            // txtTaskDescription
            //
            txtTaskDescription.Location = new Point(20, 92);
            txtTaskDescription.Multiline = true;
            txtTaskDescription.Name = "txtTaskDescription";
            txtTaskDescription.Size = new Size(420, 80);
            txtTaskDescription.TabIndex = 1;
            //
            // lblAssignee
            //
            lblAssignee.AutoSize = true;
            lblAssignee.Location = new Point(20, 182);
            lblAssignee.Name = "lblAssignee";
            lblAssignee.Text = "Assignee";
            //
            // cmbAssignee
            //
            cmbAssignee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAssignee.Location = new Point(20, 202);
            cmbAssignee.Name = "cmbAssignee";
            cmbAssignee.Size = new Size(200, 23);
            cmbAssignee.TabIndex = 2;
            //
            // lblPriority
            //
            lblPriority.AutoSize = true;
            lblPriority.Location = new Point(240, 182);
            lblPriority.Name = "lblPriority";
            lblPriority.Text = "Priority";
            //
            // cmbPriority
            //
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.Location = new Point(240, 202);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(200, 23);
            cmbPriority.TabIndex = 3;
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(20, 235);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Status";
            //
            // cmbStatus
            //
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Location = new Point(20, 255);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(200, 23);
            cmbStatus.TabIndex = 4;
            //
            // chkHasDueDate
            //
            chkHasDueDate.AutoSize = true;
            chkHasDueDate.Location = new Point(240, 234);
            chkHasDueDate.Name = "chkHasDueDate";
            chkHasDueDate.TabIndex = 5;
            chkHasDueDate.Text = "Due date";
            chkHasDueDate.CheckedChanged += chkHasDueDate_CheckedChanged;
            //
            // dtpDueDate
            //
            dtpDueDate.Format = DateTimePickerFormat.Short;
            dtpDueDate.Location = new Point(240, 255);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(200, 23);
            dtpDueDate.TabIndex = 6;
            //
            // lblError
            //
            lblError.ForeColor = Color.Firebrick;
            lblError.Location = new Point(20, 290);
            lblError.Name = "lblError";
            lblError.Size = new Size(420, 20);
            //
            // btnSaveTask
            //
            btnSaveTask.Location = new Point(260, 315);
            btnSaveTask.Name = "btnSaveTask";
            btnSaveTask.Size = new Size(90, 30);
            btnSaveTask.TabIndex = 7;
            btnSaveTask.Text = "Save task";
            btnSaveTask.UseVisualStyleBackColor = true;
            btnSaveTask.Click += btnSaveTask_Click;
            //
            // btnCancel
            //
            btnCancel.Location = new Point(350, 315);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 30);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            //
            // TaskEditForm
            //
            AcceptButton = btnSaveTask;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(460, 362);
            Controls.Add(lblTaskTitle);
            Controls.Add(txtTaskTitle);
            Controls.Add(lblTaskDescription);
            Controls.Add(txtTaskDescription);
            Controls.Add(lblAssignee);
            Controls.Add(cmbAssignee);
            Controls.Add(lblPriority);
            Controls.Add(cmbPriority);
            Controls.Add(lblStatus);
            Controls.Add(cmbStatus);
            Controls.Add(chkHasDueDate);
            Controls.Add(dtpDueDate);
            Controls.Add(lblError);
            Controls.Add(btnSaveTask);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TaskEditForm";
            StartPosition = FormStartPosition.CenterParent;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTaskTitle;
        private TextBox txtTaskTitle;
        private Label lblTaskDescription;
        private TextBox txtTaskDescription;
        private Label lblAssignee;
        private ComboBox cmbAssignee;
        private Label lblPriority;
        private ComboBox cmbPriority;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private CheckBox chkHasDueDate;
        private DateTimePicker dtpDueDate;
        private Label lblError;
        private Button btnSaveTask;
        private Button btnCancel;
    }
}
