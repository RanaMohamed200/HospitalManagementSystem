namespace HospitalManagementSystem
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            Basic_Data = new Button();
            Appointments = new Button();
            Inventory = new Button();
            Reports = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = false;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Location = new Point(257, 52);
            label1.Name = "label1";
            label1.Size = new Size(246, 30);
            label1.TabIndex = 0;
            label1.Text = "Hospital Management System";
            // 
            // Basic_Data
            // 
            Basic_Data.BackColor = SystemColors.GradientInactiveCaption;
            Basic_Data.Location = new Point(204, 160);
            Basic_Data.Margin = new Padding(3, 4, 3, 4);
            Basic_Data.Name = "Basic_Data";
            Basic_Data.Size = new Size(364, 41);
            Basic_Data.TabIndex = 1;
            Basic_Data.Text = "Basic Data";
            Basic_Data.UseVisualStyleBackColor = false;
            
            // 
            // Appointments
            // 
            Appointments.BackColor = SystemColors.GradientInactiveCaption;
            Appointments.Location = new Point(205, 247);
            Appointments.Margin = new Padding(3, 4, 3, 4);
            Appointments.Name = "Appointments";
            Appointments.Size = new Size(364, 41);
            Appointments.TabIndex = 2;
            Appointments.Text = "Appointments";
            Appointments.UseVisualStyleBackColor = false;
            //Appointments.Click += this.button2_Click;
            // 
            // Inventory
            // 
            Inventory.BackColor = SystemColors.GradientInactiveCaption;
            Inventory.Location = new Point(205, 332);
            Inventory.Margin = new Padding(3, 4, 3, 4);
            Inventory.Name = "Inventory";
            Inventory.Size = new Size(364, 41);
            Inventory.TabIndex = 3;
            Inventory.Text = "Inventory";
            Inventory.UseVisualStyleBackColor = false;
            // 
            // Reports
            // 
            Reports.BackColor = SystemColors.GradientInactiveCaption;
            Reports.Location = new Point(205, 423);
            Reports.Margin = new Padding(3, 4, 3, 4);
            Reports.Name = "Reports";
            Reports.Size = new Size(364, 41);
            Reports.TabIndex = 4;
            Reports.Text = "Reports";
            Reports.UseVisualStyleBackColor = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 620);
            Controls.Add(Reports);
            Controls.Add(Inventory);
            Controls.Add(Appointments);
            Controls.Add(Basic_Data);
            Controls.Add(label1);
            Font = new Font("Dubai", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button Basic_Data;
        private Button Appointments;
        private Button Inventory;
        private Button Reports;
    }
}
