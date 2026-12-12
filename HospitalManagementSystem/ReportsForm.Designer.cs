namespace HospitalManagementSystem
{
    partial class ReportsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbReports = new ComboBox();
            lblReports = new Label();
            dgvReports = new DataGridView();
            btnRun = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReports).BeginInit();
            SuspendLayout();
            // 
            // cmbReports
            // 
            cmbReports.FormattingEnabled = true;
            cmbReports.Location = new Point(223, 113);
            cmbReports.Name = "cmbReports";
            cmbReports.Size = new Size(294, 33);
            cmbReports.TabIndex = 111;
            // 
            // lblReports
            // 
            lblReports.AutoSize = true;
            lblReports.Location = new Point(57, 113);
            lblReports.Name = "lblReports";
            lblReports.Size = new Size(116, 25);
            lblReports.TabIndex = 110;
            lblReports.Text = "Select Report\n";
            // 
            // dgvReports
            // 
            dgvReports.AllowUserToAddRows = false;
            dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReports.Location = new Point(540, 58);
            dgvReports.MultiSelect = false;
            dgvReports.Name = "dgvReports";
            dgvReports.ReadOnly = true;
            dgvReports.RowHeadersWidth = 62;
            dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReports.Size = new Size(312, 401);
            dgvReports.TabIndex = 112;
            // 
            // btnRun
            // 
            btnRun.Location = new Point(181, 291);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(153, 71);
            btnRun.TabIndex = 113;
            btnRun.Text = "Run Report\n";
            btnRun.UseVisualStyleBackColor = true;
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(877, 528);
            Controls.Add(btnRun);
            Controls.Add(dgvReports);
            Controls.Add(cmbReports);
            Controls.Add(lblReports);
            Name = "ReportsForm";
            Text = "ReportsForm";
            ((System.ComponentModel.ISupportInitialize)dgvReports).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbReports;
        private Label lblReports;
        private DataGridView dgvReports;
        private Button btnRun;
    }
}