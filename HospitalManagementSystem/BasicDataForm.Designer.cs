namespace HospitalManagementSystem
{
    partial class BasicDataForm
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
            Basic_Data_Management = new Label();
            Patients = new Button();
            Doctors = new Button();
            Receptionists = new Button();
            Suppliers = new Button();
            Pharmacies = new Button();
            Medicines = new Button();
            SuspendLayout();
            // 
            // Basic_Data_Management
            // 
            Basic_Data_Management.AutoSize = true;
            Basic_Data_Management.BackColor = SystemColors.ActiveCaption;
            Basic_Data_Management.Location = new Point(290, 45);
            Basic_Data_Management.Name = "Basic_Data_Management";
            Basic_Data_Management.Size = new Size(201, 30);
            Basic_Data_Management.TabIndex = 0;
            Basic_Data_Management.Text = "Basic Data Management";
            // 
            // Patients
            // 
            Patients.BackColor = SystemColors.GradientInactiveCaption;
            Patients.Location = new Point(73, 225);
            Patients.Name = "Patients";
            Patients.Size = new Size(163, 64);
            Patients.TabIndex = 1;
            Patients.Text = "Patients";
            Patients.UseVisualStyleBackColor = false;
            // 
            // Doctors
            // 
            Doctors.BackColor = SystemColors.GradientInactiveCaption;
            Doctors.Location = new Point(302, 225);
            Doctors.Name = "Doctors";
            Doctors.Size = new Size(163, 64);
            Doctors.TabIndex = 2;
            Doctors.Text = "Doctors";
            Doctors.UseVisualStyleBackColor = false;
            // 
            // Receptionists
            // 
            Receptionists.BackColor = SystemColors.GradientInactiveCaption;
            Receptionists.Location = new Point(554, 225);
            Receptionists.Name = "Receptionists";
            Receptionists.Size = new Size(163, 64);
            Receptionists.TabIndex = 3;
            Receptionists.Text = "Receptionists\n";
            Receptionists.UseVisualStyleBackColor = false;
            // 
            // Suppliers
            // 
            Suppliers.BackColor = SystemColors.GradientInactiveCaption;
            Suppliers.Location = new Point(554, 408);
            Suppliers.Name = "Suppliers";
            Suppliers.Size = new Size(163, 64);
            Suppliers.TabIndex = 4;
            Suppliers.Text = "Suppliers";
            Suppliers.UseVisualStyleBackColor = false;
            // 
            // Pharmacies
            // 
            Pharmacies.BackColor = SystemColors.GradientInactiveCaption;
            Pharmacies.Location = new Point(302, 408);
            Pharmacies.Name = "Pharmacies";
            Pharmacies.Size = new Size(163, 64);
            Pharmacies.TabIndex = 5;
            Pharmacies.Text = "Pharmacies";
            Pharmacies.UseVisualStyleBackColor = false;
            // 
            // Medicines
            // 
            Medicines.BackColor = SystemColors.GradientInactiveCaption;
            Medicines.Location = new Point(73, 408);
            Medicines.Name = "Medicines";
            Medicines.Size = new Size(163, 64);
            Medicines.TabIndex = 6;
            Medicines.Text = "Medicines";
            Medicines.UseVisualStyleBackColor = false;
            // 
            // BasicDataForm
            // 
            AutoScaleDimensions = new SizeF(10F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(828, 593);
            Controls.Add(Medicines);
            Controls.Add(Pharmacies);
            Controls.Add(Suppliers);
            Controls.Add(Receptionists);
            Controls.Add(Doctors);
            Controls.Add(Patients);
            Controls.Add(Basic_Data_Management);
            Font = new Font("Dubai", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "BasicDataForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Basic Data";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Basic_Data_Management;
        private Button Patients;
        private Button Doctors;
        private Button Receptionists;
        private Button Suppliers;
        private Button Pharmacies;
        private Button Medicines;
    }
}