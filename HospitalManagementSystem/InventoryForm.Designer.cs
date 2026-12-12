namespace HospitalManagementSystem
{
    partial class InventoryForm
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
            dgvInventory = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            cmbMedicine = new ComboBox();
            dtpExpireDate = new DateTimePicker();
            lblExpireDate = new Label();
            cmbPharmacy = new ComboBox();
            lblMedicine = new Label();
            lblPharmacy = new Label();
            label1 = new Label();
            lblQuantity = new Label();
            lblMinimumStock = new Label();
            numQuantity = new NumericUpDown();
            numMinimumStock = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMinimumStock).BeginInit();
            SuspendLayout();
            // 
            // dgvInventory
            // 
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventory.Location = new Point(612, 54);
            dgvInventory.MultiSelect = false;
            dgvInventory.Name = "dgvInventory";
            dgvInventory.ReadOnly = true;
            dgvInventory.RowHeadersWidth = 62;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.Size = new Size(312, 401);
            dgvInventory.TabIndex = 103;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(22, 477);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 42);
            btnAdd.TabIndex = 102;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(188, 477);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 42);
            btnUpdate.TabIndex = 101;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(352, 477);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 42);
            btnDelete.TabIndex = 100;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(532, 477);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 42);
            btnSearch.TabIndex = 99;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(706, 477);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 42);
            btnClear.TabIndex = 98;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // cmbMedicine
            // 
            cmbMedicine.FormattingEnabled = true;
            cmbMedicine.Location = new Point(188, 86);
            cmbMedicine.Name = "cmbMedicine";
            cmbMedicine.Size = new Size(294, 33);
            cmbMedicine.TabIndex = 109;
            // 
            // dtpExpireDate
            // 
            dtpExpireDate.Location = new Point(188, 226);
            dtpExpireDate.Name = "dtpExpireDate";
            dtpExpireDate.Size = new Size(294, 31);
            dtpExpireDate.TabIndex = 108;
            // 
            // lblExpireDate
            // 
            lblExpireDate.AutoSize = true;
            lblExpireDate.Location = new Point(23, 229);
            lblExpireDate.Name = "lblExpireDate";
            lblExpireDate.Size = new Size(101, 25);
            lblExpireDate.TabIndex = 107;
            lblExpireDate.Text = "Expire Date";
            // 
            // cmbPharmacy
            // 
            cmbPharmacy.FormattingEnabled = true;
            cmbPharmacy.Location = new Point(188, 160);
            cmbPharmacy.Name = "cmbPharmacy";
            cmbPharmacy.Size = new Size(294, 33);
            cmbPharmacy.TabIndex = 106;
            // 
            // lblMedicine
            // 
            lblMedicine.AutoSize = true;
            lblMedicine.Location = new Point(22, 86);
            lblMedicine.Name = "lblMedicine";
            lblMedicine.Size = new Size(83, 25);
            lblMedicine.TabIndex = 105;
            lblMedicine.Text = "Medicine";
            // 
            // lblPharmacy
            // 
            lblPharmacy.AutoSize = true;
            lblPharmacy.Location = new Point(22, 165);
            lblPharmacy.Name = "lblPharmacy";
            lblPharmacy.Size = new Size(89, 25);
            lblPharmacy.TabIndex = 104;
            lblPharmacy.Text = "Pharmacy";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Dubai", 10.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(394, 14);
            label1.Name = "label1";
            label1.Size = new Size(225, 37);
            label1.TabIndex = 110;
            label1.Text = "Inventory Managment";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(23, 370);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(156, 25);
            lblQuantity.TabIndex = 111;
            lblQuantity.Text = "Quantity Available\n";
            // 
            // lblMinimumStock
            // 
            lblMinimumStock.AutoSize = true;
            lblMinimumStock.Location = new Point(2, 290);
            lblMinimumStock.Name = "lblMinimumStock";
            lblMinimumStock.Size = new Size(180, 25);
            lblMinimumStock.TabIndex = 112;
            lblMinimumStock.Text = "Minimum Stock Level";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(188, 371);
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(294, 31);
            numQuantity.TabIndex = 113;
            // 
            // numMinimumStock
            // 
            numMinimumStock.Location = new Point(188, 291);
            numMinimumStock.Name = "numMinimumStock";
            numMinimumStock.Size = new Size(294, 31);
            numMinimumStock.TabIndex = 114;
            // 
            // InventoryForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(947, 573);
            Controls.Add(numMinimumStock);
            Controls.Add(numQuantity);
            Controls.Add(lblMinimumStock);
            Controls.Add(lblQuantity);
            Controls.Add(label1);
            Controls.Add(cmbMedicine);
            Controls.Add(dtpExpireDate);
            Controls.Add(lblExpireDate);
            Controls.Add(cmbPharmacy);
            Controls.Add(lblMedicine);
            Controls.Add(lblPharmacy);
            Controls.Add(dgvInventory);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnClear);
            Name = "InventoryForm";
            Text = "Inventory Managment";
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMinimumStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvInventory;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private ComboBox cmbMedicine;
        private DateTimePicker dtpExpireDate;
        private Label lblExpireDate;
        private ComboBox cmbPharmacy;
        private Label lblMedicine;
        private Label lblPharmacy;
        private Label label1;
        private Label lblQuantity;
        private Label lblMinimumStock;
        private NumericUpDown numQuantity;
        private NumericUpDown numMinimumStock;
    }
}