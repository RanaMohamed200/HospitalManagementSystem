namespace HospitalManagementSystem
{
    partial class MedAvailForm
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
            dgvMedAvail = new DataGridView();
            btnAdd = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            cmbDoctor = new ComboBox();
            cmbPharmacy = new ComboBox();
            lblDoctor = new Label();
            lblPharmacy = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMedAvail).BeginInit();
            SuspendLayout();
            // 
            // dgvMedAvail
            // 
            dgvMedAvail.AllowUserToAddRows = false;
            dgvMedAvail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedAvail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedAvail.Location = new Point(583, 26);
            dgvMedAvail.MultiSelect = false;
            dgvMedAvail.Name = "dgvMedAvail";
            dgvMedAvail.ReadOnly = true;
            dgvMedAvail.RowHeadersWidth = 62;
            dgvMedAvail.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedAvail.Size = new Size(312, 401);
            dgvMedAvail.TabIndex = 113;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(-7, 449);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 42);
            btnAdd.TabIndex = 112;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(323, 449);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 42);
            btnDelete.TabIndex = 111;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(677, 449);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 42);
            btnClear.TabIndex = 110;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // cmbDoctor
            // 
            cmbDoctor.FormattingEnabled = true;
            cmbDoctor.Location = new Point(189, 82);
            cmbDoctor.Name = "cmbDoctor";
            cmbDoctor.Size = new Size(294, 33);
            cmbDoctor.TabIndex = 117;
            // 
            // cmbPharmacy
            // 
            cmbPharmacy.FormattingEnabled = true;
            cmbPharmacy.Location = new Point(189, 156);
            cmbPharmacy.Name = "cmbPharmacy";
            cmbPharmacy.Size = new Size(294, 33);
            cmbPharmacy.TabIndex = 116;
            // 
            // lblDoctor
            // 
            lblDoctor.AutoSize = true;
            lblDoctor.Location = new Point(38, 85);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(67, 25);
            lblDoctor.TabIndex = 115;
            lblDoctor.Text = "Doctor\n";
            // 
            // lblPharmacy
            // 
            lblPharmacy.AutoSize = true;
            lblPharmacy.Location = new Point(38, 164);
            lblPharmacy.Name = "lblPharmacy";
            lblPharmacy.Size = new Size(89, 25);
            lblPharmacy.TabIndex = 114;
            lblPharmacy.Text = "Pharmacy";
            // 
            // MedAvailForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(889, 516);
            Controls.Add(cmbDoctor);
            Controls.Add(cmbPharmacy);
            Controls.Add(lblDoctor);
            Controls.Add(lblPharmacy);
            Controls.Add(dgvMedAvail);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Name = "MedAvailForm";
            Text = "MedAvailForm";
            ((System.ComponentModel.ISupportInitialize)dgvMedAvail).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvMedAvail;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnClear;
        private ComboBox cmbDoctor;
        private ComboBox cmbPharmacy;
        private Label lblDoctor;
        private Label lblPharmacy;
    }
}