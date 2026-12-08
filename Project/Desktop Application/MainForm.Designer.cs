namespace WinFormsApp1
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            titleLabel = new Label();
            invoiceBtn = new Button();
            inventoryBtn = new Button();
            employeeBtn = new Button();
            exitBtn = new Button();
            SuspendLayout();

            titleLabel.AutoSize = true;
            titleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            titleLabel.Location = new Point(55, 25);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(340, 28);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "GROCERY STORE MANAGEMENT";

            invoiceBtn.Location = new Point(100, 75);
            invoiceBtn.Name = "invoiceBtn";
            invoiceBtn.Size = new Size(250, 42);
            invoiceBtn.TabIndex = 1;
            invoiceBtn.Text = "POS / Invoice Screen";
            invoiceBtn.UseVisualStyleBackColor = true;

            inventoryBtn.Location = new Point(100, 130);
            inventoryBtn.Name = "inventoryBtn";
            inventoryBtn.Size = new Size(250, 42);
            inventoryBtn.TabIndex = 2;
            inventoryBtn.Text = "Inventory Management (Add Stock)";
            inventoryBtn.UseVisualStyleBackColor = true;

            employeeBtn.Location = new Point(100, 185);
            employeeBtn.Name = "employeeBtn";
            employeeBtn.Size = new Size(250, 42);
            employeeBtn.TabIndex = 3;
            employeeBtn.Text = "HR & Employee Management";
            employeeBtn.UseVisualStyleBackColor = true;

            exitBtn.Location = new Point(100, 240);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(250, 42);
            exitBtn.TabIndex = 4;
            exitBtn.Text = "Exit Application";
            exitBtn.UseVisualStyleBackColor = true;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 315);
            Controls.Add(exitBtn);
            Controls.Add(employeeBtn);
            Controls.Add(inventoryBtn);
            Controls.Add(invoiceBtn);
            Controls.Add(titleLabel);
            Name = "MainForm";
            Text = "Main Menu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Button invoiceBtn;
        private Button inventoryBtn;
        private Button employeeBtn;
        private Button exitBtn;
    }
}