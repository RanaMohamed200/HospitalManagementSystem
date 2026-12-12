namespace HospitalManagementSystem
{
    partial class ReceptionistsForm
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
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            lblFirstName = new Label();
            lblLastName = new Label();
            txtPhone = new TextBox();
            Patient_Phone = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            dgvReceptionists = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReceptionists).BeginInit();
            SuspendLayout();
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(208, 109);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(294, 31);
            txtFirstName.TabIndex = 31;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(208, 184);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(294, 31);
            txtLastName.TabIndex = 30;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(57, 112);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(97, 25);
            lblFirstName.TabIndex = 29;
            lblFirstName.Text = "First Name";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(57, 190);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(95, 25);
            lblLastName.TabIndex = 28;
            lblLastName.Text = "Last Name";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(208, 328);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(294, 31);
            txtPhone.TabIndex = 41;
            // 
            // Patient_Phone
            // 
            Patient_Phone.AutoSize = true;
            Patient_Phone.Location = new Point(69, 328);
            Patient_Phone.Name = "Patient_Phone";
            Patient_Phone.Size = new Size(62, 25);
            Patient_Phone.TabIndex = 40;
            Patient_Phone.Text = "Phone";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(208, 258);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(294, 31);
            txtEmail.TabIndex = 39;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(69, 261);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 25);
            lblEmail.TabIndex = 38;
            lblEmail.Text = "Email";
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(72, 393);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(59, 25);
            lblNotes.TabIndex = 42;
            lblNotes.Text = "Notes";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(208, 393);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(294, 31);
            txtNotes.TabIndex = 43;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(57, 512);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 42);
            btnAdd.TabIndex = 48;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(223, 512);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 42);
            btnUpdate.TabIndex = 47;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(387, 512);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 42);
            btnDelete.TabIndex = 46;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(567, 512);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 42);
            btnSearch.TabIndex = 45;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(741, 512);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 42);
            btnClear.TabIndex = 44;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // dgvReceptionists
            // 
            dgvReceptionists.AllowUserToAddRows = false;
            dgvReceptionists.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReceptionists.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReceptionists.Location = new Point(671, 85);
            dgvReceptionists.MultiSelect = false;
            dgvReceptionists.Name = "dgvReceptionists";
            dgvReceptionists.ReadOnly = true;
            dgvReceptionists.RowHeadersWidth = 62;
            dgvReceptionists.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReceptionists.Size = new Size(312, 401);
            dgvReceptionists.TabIndex = 49;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(413, 20);
            label1.Name = "label1";
            label1.Size = new Size(295, 30);
            label1.TabIndex = 50;
            label1.Text = "Receptionists Management";
            // 
            // ReceptionistsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1017, 603);
            Controls.Add(label1);
            Controls.Add(dgvReceptionists);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnClear);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(txtPhone);
            Controls.Add(Patient_Phone);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtFirstName);
            Controls.Add(txtLastName);
            Controls.Add(lblFirstName);
            Controls.Add(lblLastName);
            Name = "ReceptionistsForm";
            Text = "Receptionists Management";
            ((System.ComponentModel.ISupportInitialize)dgvReceptionists).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private Label lblFirstName;
        private Label lblLastName;
        private TextBox txtPhone;
        private Label Patient_Phone;
        private TextBox txtEmail;
        private Label lblEmail;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvReceptionists;
        private Label label1;
    }
}