namespace HospitalManagementSystem
{
    partial class PatientsForm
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
            lblGender = new Label();
            lblLastName = new Label();
            lblFirstName = new Label();
            textBox1 = new TextBox();
            txtFirstName = new TextBox();
            cmbGender = new ComboBox();
            Patient_Phone = new Label();
            lblAddress = new Label();
            lblDOB = new Label();
            txtPhone = new TextBox();
            txtAddress = new TextBox();
            dtpDOB = new DateTimePicker();
            btnClear = new Button();
            btnSearch = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(49, 251);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(69, 25);
            lblGender.TabIndex = 1;
            lblGender.Text = "Gender";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(49, 166);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(95, 25);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last Name";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(49, 88);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(97, 25);
            lblFirstName.TabIndex = 3;
            lblFirstName.Text = "First Name";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(200, 160);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(294, 31);
            textBox1.TabIndex = 4;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(200, 85);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(294, 31);
            txtFirstName.TabIndex = 5;
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(200, 243);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(294, 33);
            cmbGender.TabIndex = 6;
            // 
            // Patient_Phone
            // 
            Patient_Phone.AutoSize = true;
            Patient_Phone.Location = new Point(59, 458);
            Patient_Phone.Name = "Patient_Phone";
            Patient_Phone.Size = new Size(62, 25);
            Patient_Phone.TabIndex = 7;
            Patient_Phone.Text = "Phone";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(59, 391);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(77, 25);
            lblAddress.TabIndex = 8;
            lblAddress.Text = "Address";
            // 
            // lblDOB
            // 
            lblDOB.AutoSize = true;
            lblDOB.Location = new Point(59, 315);
            lblDOB.Name = "lblDOB";
            lblDOB.Size = new Size(112, 25);
            lblDOB.TabIndex = 9;
            lblDOB.Text = "Date of Birth";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(200, 458);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(294, 31);
            txtPhone.TabIndex = 10;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(200, 388);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(294, 31);
            txtAddress.TabIndex = 11;
            // 
            // dtpDOB
            // 
            dtpDOB.Location = new Point(200, 315);
            dtpDOB.Name = "dtpDOB";
            dtpDOB.Size = new Size(294, 31);
            dtpDOB.TabIndex = 12;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(705, 519);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 42);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(531, 519);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 42);
            btnSearch.TabIndex = 14;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(364, 519);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 42);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(200, 519);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 42);
            btnUpdate.TabIndex = 16;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(34, 519);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 42);
            btnAdd.TabIndex = 17;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(641, 88);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(312, 401);
            dataGridView1.TabIndex = 18;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(488, 25);
            label1.Name = "label1";
            label1.Size = new Size(150, 30);
            label1.TabIndex = 19;
            label1.Text = "PatientsForm";
            // 
            // PatientsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 594);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnClear);
            Controls.Add(dtpDOB);
            Controls.Add(txtAddress);
            Controls.Add(txtPhone);
            Controls.Add(lblDOB);
            Controls.Add(lblAddress);
            Controls.Add(Patient_Phone);
            Controls.Add(cmbGender);
            Controls.Add(txtFirstName);
            Controls.Add(textBox1);
            Controls.Add(lblFirstName);
            Controls.Add(lblLastName);
            Controls.Add(lblGender);
            Name = "PatientsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PatientsForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblGender;
        private Label lblLastName;
        private Label lblFirstName;
        private TextBox textBox1;
        private TextBox txtFirstName;
        private ComboBox cmbGender;
        private Label Patient_Phone;
        private Label lblAddress;
        private Label lblDOB;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private DateTimePicker dtpDOB;
        private Button btnClear;
        private Button btnSearch;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private DataGridView dataGridView1;
        private Label label1;
    }
}