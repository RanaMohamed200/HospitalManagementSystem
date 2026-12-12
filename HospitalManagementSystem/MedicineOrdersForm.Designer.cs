namespace HospitalManagementSystem
{
    partial class MedicineOrdersForm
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
            dgvOrders = new DataGridView();
            btnAdd = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblSupplier = new Label();
            lblInventory = new Label();
            cmbSupplier = new ComboBox();
            cmbInventory = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            // 
            // dgvOrders
            // 
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(584, 33);
            dgvOrders.MultiSelect = false;
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersWidth = 62;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(312, 401);
            dgvOrders.TabIndex = 103;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(-6, 456);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 42);
            btnAdd.TabIndex = 102;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(324, 456);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 42);
            btnDelete.TabIndex = 100;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(678, 456);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 42);
            btnClear.TabIndex = 98;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.Location = new Point(41, 182);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(77, 25);
            lblSupplier.TabIndex = 107;
            lblSupplier.Text = "Supplier";
            // 
            // lblInventory
            // 
            lblInventory.AutoSize = true;
            lblInventory.Location = new Point(41, 124);
            lblInventory.Name = "lblInventory";
            lblInventory.Size = new Size(87, 25);
            lblInventory.TabIndex = 106;
            lblInventory.Text = "Inventory";
            // 
            // cmbSupplier
            // 
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(192, 174);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(294, 33);
            cmbSupplier.TabIndex = 105;
            // 
            // cmbInventory
            // 
            cmbInventory.FormattingEnabled = true;
            cmbInventory.Location = new Point(192, 116);
            cmbInventory.Name = "cmbInventory";
            cmbInventory.Size = new Size(294, 33);
            cmbInventory.TabIndex = 104;
            // 
            // MedicineOrdersForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(891, 531);
            Controls.Add(lblSupplier);
            Controls.Add(lblInventory);
            Controls.Add(cmbSupplier);
            Controls.Add(cmbInventory);
            Controls.Add(dgvOrders);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Name = "MedicineOrdersForm";
            Text = "MedicineOrdersForm";
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrders;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnClear;
        private Label lblSupplier;
        private Label lblInventory;
        private ComboBox cmbSupplier;
        private ComboBox cmbInventory;
    }
}