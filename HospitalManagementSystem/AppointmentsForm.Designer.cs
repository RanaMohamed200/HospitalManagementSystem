namespace HospitalManagementSystem
{
    partial class AppointmentsForm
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
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            dgvAppointments = new DataGridView();
            btnCheck = new Button();
            dtpDate = new DateTimePicker();
            txtReason = new TextBox();
            lblDate = new Label();
            lblTime = new Label();
            lblReason = new Label();
            cmbReceptionist = new ComboBox();
            lblPatient = new Label();
            lblDoctor = new Label();
            lblReceptionist = new Label();
            cmbPatient = new ComboBox();
            cmbDoctor = new ComboBox();
            dtpTime = new DateTimePicker();
            cmbStatus = new ComboBox();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(21, 461);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 42);
            btnAdd.TabIndex = 76;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(164, 461);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 42);
            btnUpdate.TabIndex = 75;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(311, 461);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 42);
            btnDelete.TabIndex = 74;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(642, 461);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 42);
            btnSearch.TabIndex = 73;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(777, 461);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 42);
            btnClear.TabIndex = 72;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // dgvAppointments
            // 
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Location = new Point(568, 28);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersWidth = 62;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(312, 401);
            dgvAppointments.TabIndex = 71;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(450, 457);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(165, 50);
            btnCheck.TabIndex = 77;
            btnCheck.Text = "Check Availability";
            btnCheck.UseVisualStyleBackColor = true;
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(172, 225);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(294, 31);
            dtpDate.TabIndex = 89;
            // 
            // txtReason
            // 
            txtReason.Location = new Point(172, 398);
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(294, 31);
            txtReason.TabIndex = 87;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(22, 231);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(49, 25);
            lblDate.TabIndex = 86;
            lblDate.Text = "Date";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(22, 300);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(50, 25);
            lblTime.TabIndex = 85;
            lblTime.Text = "Time";
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Location = new Point(22, 401);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(69, 25);
            lblReason.TabIndex = 84;
            lblReason.Text = "Reason";
            // 
            // cmbReceptionist
            // 
            cmbReceptionist.FormattingEnabled = true;
            cmbReceptionist.Location = new Point(172, 159);
            cmbReceptionist.Name = "cmbReceptionist";
            cmbReceptionist.Size = new Size(294, 33);
            cmbReceptionist.TabIndex = 83;
            // 
            // lblPatient
            // 
            lblPatient.AutoSize = true;
            lblPatient.Location = new Point(21, 28);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new Size(65, 25);
            lblPatient.TabIndex = 80;
            lblPatient.Text = "Patient";
            // 
            // lblDoctor
            // 
            lblDoctor.AutoSize = true;
            lblDoctor.Location = new Point(21, 88);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(67, 25);
            lblDoctor.TabIndex = 79;
            lblDoctor.Text = "Doctor\n";
            // 
            // lblReceptionist
            // 
            lblReceptionist.AutoSize = true;
            lblReceptionist.Location = new Point(21, 167);
            lblReceptionist.Name = "lblReceptionist";
            lblReceptionist.Size = new Size(108, 25);
            lblReceptionist.TabIndex = 78;
            lblReceptionist.Text = "Receptionist";
            // 
            // cmbPatient
            // 
            cmbPatient.FormattingEnabled = true;
            cmbPatient.Location = new Point(172, 28);
            cmbPatient.Name = "cmbPatient";
            cmbPatient.Size = new Size(294, 33);
            cmbPatient.TabIndex = 90;
            // 
            // cmbDoctor
            // 
            cmbDoctor.FormattingEnabled = true;
            cmbDoctor.Location = new Point(172, 85);
            cmbDoctor.Name = "cmbDoctor";
            cmbDoctor.Size = new Size(294, 33);
            cmbDoctor.TabIndex = 91;
            // 
            // dtpTime
            // 
            dtpTime.Location = new Point(172, 294);
            dtpTime.Name = "dtpTime";
            dtpTime.Size = new Size(300, 31);
            dtpTime.TabIndex = 92;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(172, 348);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(294, 33);
            cmbStatus.TabIndex = 94;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(21, 356);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 25);
            lblStatus.TabIndex = 93;
            lblStatus.Text = "Status";
            // 
            // AppointmentsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(901, 530);
            Controls.Add(cmbStatus);
            Controls.Add(lblStatus);
            Controls.Add(dtpTime);
            Controls.Add(cmbDoctor);
            Controls.Add(cmbPatient);
            Controls.Add(dtpDate);
            Controls.Add(txtReason);
            Controls.Add(lblDate);
            Controls.Add(lblTime);
            Controls.Add(lblReason);
            Controls.Add(cmbReceptionist);
            Controls.Add(lblPatient);
            Controls.Add(lblDoctor);
            Controls.Add(lblReceptionist);
            Controls.Add(btnCheck);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnClear);
            Controls.Add(dgvAppointments);
            Name = "AppointmentsForm";
            Text = "Appointments Management";
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvAppointments;
        private Button btnCheck;
        private DateTimePicker dtpDate;
        private TextBox txtReason;
        private Label lblDate;
        private Label lblTime;
        private Label lblReason;
        private ComboBox cmbReceptionist;
        private Label lblPatient;
        private Label lblDoctor;
        private Label lblReceptionist;
        private ComboBox cmbPatient;
        private ComboBox cmbDoctor;
        private DateTimePicker dtpTime;
        private ComboBox cmbStatus;
        private Label lblStatus;
    }
}