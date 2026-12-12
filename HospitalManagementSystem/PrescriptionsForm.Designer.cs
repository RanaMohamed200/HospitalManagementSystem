namespace HospitalManagementSystem
{
    partial class PrescriptionsForm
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
            txtNote = new TextBox();
            txtDose = new TextBox();
            lblNote = new Label();
            lblDose = new Label();
            cmbPatient = new ComboBox();
            cmbDoctor = new ComboBox();
            lblPatient = new Label();
            lblDoctor = new Label();
            dtpPrescriptionDate = new DateTimePicker();
            lblDate = new Label();
            dgvPrescriptions = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPrescriptions).BeginInit();
            SuspendLayout();
            // 
            // txtNote
            // 
            txtNote.Location = new Point(182, 269);
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(294, 31);
            txtNote.TabIndex = 11;
            // 
            // txtDose
            // 
            txtDose.Location = new Point(182, 344);
            txtDose.Name = "txtDose";
            txtDose.Size = new Size(294, 31);
            txtDose.TabIndex = 10;
            // 
            // lblNote
            // 
            lblNote.AutoSize = true;
            lblNote.Location = new Point(31, 272);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(53, 25);
            lblNote.TabIndex = 9;
            lblNote.Text = "Dose";
            // 
            // lblDose
            // 
            lblDose.AutoSize = true;
            lblDose.Location = new Point(31, 350);
            lblDose.Name = "lblDose";
            lblDose.Size = new Size(53, 25);
            lblDose.TabIndex = 8;
            lblDose.Text = "Dose";
            // 
            // cmbPatient
            // 
            cmbPatient.FormattingEnabled = true;
            cmbPatient.Location = new Point(182, 73);
            cmbPatient.Name = "cmbPatient";
            cmbPatient.Size = new Size(294, 33);
            cmbPatient.TabIndex = 13;
            // 
            // cmbDoctor
            // 
            cmbDoctor.FormattingEnabled = true;
            cmbDoctor.Location = new Point(182, 131);
            cmbDoctor.Name = "cmbDoctor";
            cmbDoctor.Size = new Size(294, 33);
            cmbDoctor.TabIndex = 14;
            // 
            // lblPatient
            // 
            lblPatient.AutoSize = true;
            lblPatient.Location = new Point(31, 81);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new Size(65, 25);
            lblPatient.TabIndex = 15;
            lblPatient.Text = "Patient";
            // 
            // lblDoctor
            // 
            lblDoctor.AutoSize = true;
            lblDoctor.Location = new Point(31, 139);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(67, 25);
            lblDoctor.TabIndex = 16;
            lblDoctor.Text = "Doctor";
            // 
            // dtpPrescriptionDate
            // 
            dtpPrescriptionDate.Location = new Point(181, 202);
            dtpPrescriptionDate.Name = "dtpPrescriptionDate";
            dtpPrescriptionDate.Size = new Size(294, 31);
            dtpPrescriptionDate.TabIndex = 91;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(31, 208);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(49, 25);
            lblDate.TabIndex = 90;
            lblDate.Text = "Date";
            // 
            // dgvPrescriptions
            // 
            dgvPrescriptions.AllowUserToAddRows = false;
            dgvPrescriptions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrescriptions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrescriptions.Location = new Point(609, 56);
            dgvPrescriptions.MultiSelect = false;
            dgvPrescriptions.Name = "dgvPrescriptions";
            dgvPrescriptions.ReadOnly = true;
            dgvPrescriptions.RowHeadersWidth = 62;
            dgvPrescriptions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrescriptions.Size = new Size(312, 401);
            dgvPrescriptions.TabIndex = 97;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(19, 479);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 42);
            btnAdd.TabIndex = 96;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(185, 479);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 42);
            btnUpdate.TabIndex = 95;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(349, 479);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 42);
            btnDelete.TabIndex = 94;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(529, 479);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 42);
            btnSearch.TabIndex = 93;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(703, 479);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 42);
            btnClear.TabIndex = 92;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Dubai", 10.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(324, 9);
            label1.Name = "label1";
            label1.Size = new Size(273, 37);
            label1.TabIndex = 98;
            label1.Text = "Prescriptions Management";
            // 
            // PrescriptionsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 565);
            Controls.Add(label1);
            Controls.Add(dgvPrescriptions);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnClear);
            Controls.Add(dtpPrescriptionDate);
            Controls.Add(lblDate);
            Controls.Add(lblDoctor);
            Controls.Add(lblPatient);
            Controls.Add(cmbDoctor);
            Controls.Add(cmbPatient);
            Controls.Add(txtNote);
            Controls.Add(txtDose);
            Controls.Add(lblNote);
            Controls.Add(lblDose);
            Name = "PrescriptionsForm";
            Text = "Prescriptions Management";
            ((System.ComponentModel.ISupportInitialize)dgvPrescriptions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtNote;
        private TextBox txtDose;
        private Label lblNote;
        private Label lblDose;
        private ComboBox cmbPatient;
        private ComboBox cmbDoctor;
        private Label lblPatient;
        private Label lblDoctor;
        private DateTimePicker dtpPrescriptionDate;
        private Label lblDate;
        private DataGridView dgvPrescriptions;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private Label label1;
    }
}