namespace HospitalManagementSystem
{
    partial class PharmaciesForm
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
            dataGridView1 = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            txtPhone = new TextBox();
            Patient_Phone = new Label();
            lblMedStatus = new Label();
            lblPharmName = new Label();
            txtMedStatus = new TextBox();
            txtPharmName = new TextBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(597, 81);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(312, 401);
            dataGridView1.TabIndex = 55;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(50, 514);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 42);
            btnAdd.TabIndex = 60;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(216, 514);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 42);
            btnUpdate.TabIndex = 59;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(380, 514);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 42);
            btnDelete.TabIndex = 58;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(560, 514);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 42);
            btnSearch.TabIndex = 57;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(734, 514);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 42);
            btnClear.TabIndex = 56;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(216, 221);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(294, 31);
            txtPhone.TabIndex = 62;
            // 
            // Patient_Phone
            // 
            Patient_Phone.AutoSize = true;
            Patient_Phone.Location = new Point(49, 218);
            Patient_Phone.Name = "Patient_Phone";
            Patient_Phone.Size = new Size(62, 25);
            Patient_Phone.TabIndex = 61;
            Patient_Phone.Text = "Phone";
            // 
            // lblMedStatus
            // 
            lblMedStatus.AutoSize = true;
            lblMedStatus.Location = new Point(52, 309);
            lblMedStatus.Name = "lblMedStatus";
            lblMedStatus.Size = new Size(136, 25);
            lblMedStatus.TabIndex = 63;
            lblMedStatus.Text = "Medicine Status";
            // 
            // lblPharmName
            // 
            lblPharmName.AutoSize = true;
            lblPharmName.Location = new Point(49, 133);
            lblPharmName.Name = "lblPharmName";
            lblPharmName.Size = new Size(141, 25);
            lblPharmName.TabIndex = 64;
            lblPharmName.Text = "Pharmacy Name";
            // 
            // txtMedStatus
            // 
            txtMedStatus.Location = new Point(216, 306);
            txtMedStatus.Name = "txtMedStatus";
            txtMedStatus.Size = new Size(294, 31);
            txtMedStatus.TabIndex = 65;
            // 
            // txtPharmName
            // 
            txtPharmName.Location = new Point(216, 133);
            txtPharmName.Name = "txtPharmName";
            txtPharmName.Size = new Size(294, 31);
            txtPharmName.TabIndex = 66;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(396, 9);
            label3.Name = "label3";
            label3.Size = new Size(276, 30);
            label3.TabIndex = 67;
            label3.Text = "Pharmacies Management";
            // 
            // PharmaciesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(949, 585);
            Controls.Add(label3);
            Controls.Add(txtPharmName);
            Controls.Add(txtMedStatus);
            Controls.Add(lblPharmName);
            Controls.Add(lblMedStatus);
            Controls.Add(txtPhone);
            Controls.Add(Patient_Phone);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnClear);
            Controls.Add(dataGridView1);
            Name = "PharmaciesForm";
            Text = "Pharmacies Management";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private TextBox txtPhone;
        private Label Patient_Phone;
        private Label lblMedStatus;
        private Label lblPharmName;
        private TextBox txtMedStatus;
        private TextBox txtPharmName;
        private Label label3;
    }
}