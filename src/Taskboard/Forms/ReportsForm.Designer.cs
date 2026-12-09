namespace Taskboard.Forms
{
    partial class ReportsForm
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
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            lblReportStatus = new Label();
            cmbReportStatus = new ComboBox();
            lblReportAssignee = new Label();
            cmbReportAssignee = new ComboBox();
            btnRunReport = new Button();
            btnExportCsv = new Button();
            lblReportSummary = new Label();
            gridReport = new DataGridView();
            colTitle = new DataGridViewTextBoxColumn();
            colAssignee = new DataGridViewTextBoxColumn();
            colState = new DataGridViewTextBoxColumn();
            colPriority = new DataGridViewTextBoxColumn();
            colCreated = new DataGridViewTextBoxColumn();
            colCompleted = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)gridReport).BeginInit();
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
            lblTitle.Text = "Reports";
            //
            // lblFrom
            //
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(24, 105);
            lblFrom.Name = "lblFrom";
            lblFrom.Text = "Created from";
            //
            // dtpFrom
            //
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(24, 125);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(130, 23);
            dtpFrom.TabIndex = 0;
            //
            // lblTo
            //
            lblTo.AutoSize = true;
            lblTo.Location = new Point(170, 105);
            lblTo.Name = "lblTo";
            lblTo.Text = "to";
            //
            // dtpTo
            //
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(170, 125);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(130, 23);
            dtpTo.TabIndex = 1;
            //
            // lblReportStatus
            //
            lblReportStatus.AutoSize = true;
            lblReportStatus.Location = new Point(320, 105);
            lblReportStatus.Name = "lblReportStatus";
            lblReportStatus.Text = "Status";
            //
            // cmbReportStatus
            //
            cmbReportStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportStatus.Location = new Point(320, 125);
            cmbReportStatus.Name = "cmbReportStatus";
            cmbReportStatus.Size = new Size(140, 23);
            cmbReportStatus.TabIndex = 2;
            //
            // lblReportAssignee
            //
            lblReportAssignee.AutoSize = true;
            lblReportAssignee.Location = new Point(475, 105);
            lblReportAssignee.Name = "lblReportAssignee";
            lblReportAssignee.Text = "Assignee";
            //
            // cmbReportAssignee
            //
            cmbReportAssignee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportAssignee.Location = new Point(475, 125);
            cmbReportAssignee.Name = "cmbReportAssignee";
            cmbReportAssignee.Size = new Size(180, 23);
            cmbReportAssignee.TabIndex = 3;
            //
            // btnRunReport
            //
            btnRunReport.Location = new Point(780, 121);
            btnRunReport.Name = "btnRunReport";
            btnRunReport.Size = new Size(115, 30);
            btnRunReport.TabIndex = 4;
            btnRunReport.Text = "Run report";
            btnRunReport.UseVisualStyleBackColor = true;
            btnRunReport.Click += btnRunReport_Click;
            //
            // btnExportCsv
            //
            btnExportCsv.Location = new Point(910, 121);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(115, 30);
            btnExportCsv.TabIndex = 5;
            btnExportCsv.Text = "Export CSV";
            btnExportCsv.UseVisualStyleBackColor = true;
            btnExportCsv.Click += btnExportCsv_Click;
            //
            // lblReportSummary
            //
            lblReportSummary.AutoSize = true;
            lblReportSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblReportSummary.Location = new Point(24, 165);
            lblReportSummary.Name = "lblReportSummary";
            //
            // gridReport
            //
            gridReport.AllowUserToAddRows = false;
            gridReport.AllowUserToDeleteRows = false;
            gridReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridReport.Columns.AddRange(new DataGridViewColumn[] { colTitle, colAssignee, colState, colPriority, colCreated, colCompleted });
            gridReport.Location = new Point(24, 195);
            gridReport.Name = "gridReport";
            gridReport.ReadOnly = true;
            gridReport.RowHeadersVisible = false;
            gridReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridReport.Size = new Size(1001, 370);
            gridReport.TabIndex = 6;
            colTitle.DataPropertyName = "Title";
            colTitle.FillWeight = 40F;
            colTitle.HeaderText = "Task";
            colTitle.Name = "colTitle";
            colAssignee.DataPropertyName = "AssigneeName";
            colAssignee.FillWeight = 18F;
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
            colCreated.DataPropertyName = "CreatedAt";
            colCreated.DefaultCellStyle.Format = "d MMM yyyy";
            colCreated.FillWeight = 10F;
            colCreated.HeaderText = "Created";
            colCreated.Name = "colCreated";
            colCompleted.DataPropertyName = "CompletedAt";
            colCompleted.DefaultCellStyle.Format = "d MMM yyyy";
            colCompleted.FillWeight = 10F;
            colCompleted.HeaderText = "Completed";
            colCompleted.Name = "colCompleted";
            //
            // ReportsForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 590);
            Controls.Add(lblTitle);
            Controls.Add(lblFrom);
            Controls.Add(dtpFrom);
            Controls.Add(lblTo);
            Controls.Add(dtpTo);
            Controls.Add(lblReportStatus);
            Controls.Add(cmbReportStatus);
            Controls.Add(lblReportAssignee);
            Controls.Add(cmbReportAssignee);
            Controls.Add(btnRunReport);
            Controls.Add(btnExportCsv);
            Controls.Add(lblReportSummary);
            Controls.Add(gridReport);
            Controls.Add(navBar);
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Taskboard - Reports";
            ((System.ComponentModel.ISupportInitialize)gridReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Controls.NavBar navBar;
        private Label lblTitle;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Label lblReportStatus;
        private ComboBox cmbReportStatus;
        private Label lblReportAssignee;
        private ComboBox cmbReportAssignee;
        private Button btnRunReport;
        private Button btnExportCsv;
        private Label lblReportSummary;
        private DataGridView gridReport;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colAssignee;
        private DataGridViewTextBoxColumn colState;
        private DataGridViewTextBoxColumn colPriority;
        private DataGridViewTextBoxColumn colCreated;
        private DataGridViewTextBoxColumn colCompleted;
    }
}
