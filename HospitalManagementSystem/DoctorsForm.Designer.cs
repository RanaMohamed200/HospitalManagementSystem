namespace HospitalManagementSystem
{
    partial class DoctorsForm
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
            dataGridView1 = new DataGridView();
            txtFirstName = new TextBox();
            textBox1 = new TextBox();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblEmail = new Label();
            lblSpecialization = new Label();
            lblDepartment = new Label();
            txtEmail = new TextBox();
            txtSpecialization = new TextBox();
            txtDepartment = new TextBox();
            txtPhone = new TextBox();
            Patient_Phone = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(44, 511);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 42);
            btnAdd.TabIndex = 22;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(210, 511);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 42);
            btnUpdate.TabIndex = 21;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(374, 511);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 42);
            btnDelete.TabIndex = 20;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(541, 511);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 42);
            btnSearch.TabIndex = 19;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(728, 511);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 42);
            btnClear.TabIndex = 18;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(715, 69);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(312, 401);
            dataGridView1.TabIndex = 23;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(192, 69);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(294, 31);
            txtFirstName.TabIndex = 27;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(192, 144);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(294, 31);
            textBox1.TabIndex = 26;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(41, 72);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(97, 25);
            lblFirstName.TabIndex = 25;
            lblFirstName.Text = "First Name";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(41, 150);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(95, 25);
            lblLastName.TabIndex = 24;
            lblLastName.Text = "Last Name";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(53, 345);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 25);
            lblEmail.TabIndex = 29;
            lblEmail.Text = "Email";
            // 
            // lblSpecialization
            // 
            lblSpecialization.AutoSize = true;
            lblSpecialization.Location = new Point(41, 275);
            lblSpecialization.Name = "lblSpecialization";
            lblSpecialization.Size = new Size(138, 25);
            lblSpecialization.TabIndex = 30;
            lblSpecialization.Text = "lblSpecialization";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new Point(44, 214);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(107, 25);
            lblDepartment.TabIndex = 31;
            lblDepartment.Text = "Department";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(192, 342);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(294, 31);
            txtEmail.TabIndex = 33;
            // 
            // txtSpecialization
            // 
            txtSpecialization.Location = new Point(192, 269);
            txtSpecialization.Name = "txtSpecialization";
            txtSpecialization.Size = new Size(294, 31);
            txtSpecialization.TabIndex = 34;
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new Point(192, 208);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(294, 31);
            txtDepartment.TabIndex = 35;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(192, 412);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(294, 31);
            txtPhone.TabIndex = 37;
            // 
            // Patient_Phone
            // 
            Patient_Phone.AutoSize = true;
            Patient_Phone.Location = new Point(53, 412);
            Patient_Phone.Name = "Patient_Phone";
            Patient_Phone.Size = new Size(62, 25);
            Patient_Phone.TabIndex = 36;
            Patient_Phone.Text = "Phone";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(488, 20);
            label1.Name = "label1";
            label1.Size = new Size(238, 30);
            label1.TabIndex = 38;
            label1.Text = "Doctors Management";
            // 
            // DoctorsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1102, 610);
            Controls.Add(label1);
            Controls.Add(txtPhone);
            Controls.Add(Patient_Phone);
            Controls.Add(txtDepartment);
            Controls.Add(txtSpecialization);
            Controls.Add(txtEmail);
            Controls.Add(lblDepartment);
            Controls.Add(lblSpecialization);
            Controls.Add(lblEmail);
            Controls.Add(txtFirstName);
            Controls.Add(textBox1);
            Controls.Add(lblFirstName);
            Controls.Add(lblLastName);
            Controls.Add(dataGridView1);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnClear);
            Name = "DoctorsForm";
            Text = "DoctorsForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dataGridView1;
        private TextBox txtFirstName;
        private TextBox textBox1;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblEmail;
        private Label lblSpecialization;
        private Label lblDepartment;
        private TextBox txtEmail;
        private TextBox txtSpecialization;
        private TextBox txtDepartment;
        private TextBox txtPhone;
        private Label Patient_Phone;
        private Label label1;
    }
}