namespace HospitalManagementSystem
{
    partial class MedicinesForm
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
            label1 = new Label();
            lblDescription = new Label();
            lblForm = new Label();
            lblMedName = new Label();
            txtDescription = new TextBox();
            txtForm = new TextBox();
            txtMedName = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            dgvMedicines = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(351, 9);
            label1.Name = "label1";
            label1.Size = new Size(262, 30);
            label1.TabIndex = 0;
            label1.Text = "Medicines Management";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(48, 277);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(102, 25);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Description";
            // 
            // lblForm
            // 
            lblForm.AutoSize = true;
            lblForm.Location = new Point(48, 198);
            lblForm.Name = "lblForm";
            lblForm.Size = new Size(54, 25);
            lblForm.TabIndex = 2;
            lblForm.Text = "Form";
            // 
            // lblMedName
            // 
            lblMedName.AutoSize = true;
            lblMedName.Location = new Point(48, 117);
            lblMedName.Name = "lblMedName";
            lblMedName.Size = new Size(135, 25);
            lblMedName.TabIndex = 3;
            lblMedName.Text = "\tMedicine Name";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(189, 271);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(301, 136);
            txtDescription.TabIndex = 4;
            // 
            // txtForm
            // 
            txtForm.Location = new Point(189, 192);
            txtForm.Name = "txtForm";
            txtForm.Size = new Size(218, 31);
            txtForm.TabIndex = 5;
            // 
            // txtMedName
            // 
            txtMedName.Location = new Point(189, 117);
            txtMedName.Name = "txtMedName";
            txtMedName.Size = new Size(218, 31);
            txtMedName.TabIndex = 6;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(48, 486);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 42);
            btnAdd.TabIndex = 53;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(214, 486);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 42);
            btnUpdate.TabIndex = 52;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(378, 486);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 42);
            btnDelete.TabIndex = 51;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(558, 486);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 42);
            btnSearch.TabIndex = 50;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(732, 486);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 42);
            btnClear.TabIndex = 49;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // dgvMedicines
            // 
            dgvMedicines.AllowUserToAddRows = false;
            dgvMedicines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedicines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicines.Location = new Point(630, 50);
            dgvMedicines.MultiSelect = false;
            dgvMedicines.Name = "dgvMedicines";
            dgvMedicines.ReadOnly = true;
            dgvMedicines.RowHeadersWidth = 62;
            dgvMedicines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicines.Size = new Size(312, 401);
            dgvMedicines.TabIndex = 54;
            // 
            // MedicinesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(967, 577);
            Controls.Add(dgvMedicines);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnClear);
            Controls.Add(txtMedName);
            Controls.Add(txtForm);
            Controls.Add(txtDescription);
            Controls.Add(lblMedName);
            Controls.Add(lblForm);
            Controls.Add(lblDescription);
            Controls.Add(label1);
            Name = "MedicinesForm";
            Text = "Medicines Management";
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblDescription;
        private Label lblForm;
        private Label lblMedName;
        private TextBox txtDescription;
        private TextBox txtForm;
        private TextBox txtMedName;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvMedicines;
    }
}