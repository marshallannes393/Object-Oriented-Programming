using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using GroceryStore;

namespace WinFormsApp1
{
    partial class EmployeeForm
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
            labelUser = new Label();
            usernameBox = new TextBox();
            labelPass = new Label();
            passwordBox = new TextBox();
            loginBtn = new Button();
            hrPanel = new Panel();
            employeesTable = new DataGridView();
            EmpName = new DataGridViewTextBoxColumn();
            EmpDesignation = new DataGridViewTextBoxColumn();
            EmpSalary = new DataGridViewTextBoxColumn();
            labelEmpName = new Label();
            empNameBox = new TextBox();
            labelEmpSalary = new Label();
            empSalaryBox = new TextBox();
            labelEmpDes = new Label();
            empDesignationBox = new TextBox();
            hireBtn = new Button();
            fireBtn = new Button();
            totalEmployeesLabel = new Label();
            hrPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)employeesTable).BeginInit();
            SuspendLayout();
            
            labelUser.AutoSize = true;
            labelUser.Location = new Point(25, 25);
            labelUser.Name = "labelUser";
            labelUser.Size = new Size(78, 20);
            labelUser.TabIndex = 0;
            labelUser.Text = "Username:";
           
            usernameBox.Location = new Point(110, 22);
            usernameBox.Name = "usernameBox";
            usernameBox.Size = new Size(150, 27);
            usernameBox.TabIndex = 1;
            
            labelPass.AutoSize = true;
            labelPass.Location = new Point(280, 25);
            labelPass.Name = "labelPass";
            labelPass.Size = new Size(73, 20);
            labelPass.TabIndex = 2;
            labelPass.Text = "Password:";
           
            passwordBox.Location = new Point(360, 22);
            passwordBox.Name = "passwordBox";
            passwordBox.Size = new Size(150, 27);
            passwordBox.TabIndex = 3;
            passwordBox.UseSystemPasswordChar = true;
            
            loginBtn.Location = new Point(530, 20);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(100, 30);
            loginBtn.TabIndex = 4;
            loginBtn.Text = "Login";
            loginBtn.UseVisualStyleBackColor = true;
            
            hrPanel.BorderStyle = BorderStyle.FixedSingle;
            hrPanel.Controls.Add(totalEmployeesLabel);
            hrPanel.Controls.Add(fireBtn);
            hrPanel.Controls.Add(hireBtn);
            hrPanel.Controls.Add(empDesignationBox);
            hrPanel.Controls.Add(labelEmpDes);
            hrPanel.Controls.Add(empSalaryBox);
            hrPanel.Controls.Add(labelEmpSalary);
            hrPanel.Controls.Add(empNameBox);
            hrPanel.Controls.Add(labelEmpName);
            hrPanel.Controls.Add(employeesTable);
            hrPanel.Enabled = false;
            hrPanel.Location = new Point(25, 70);
            hrPanel.Name = "hrPanel";
            hrPanel.Size = new Size(780, 420);
            hrPanel.TabIndex = 5;
          
            employeesTable.AllowUserToAddRows = false;
            employeesTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            employeesTable.Columns.AddRange(new DataGridViewColumn[] { EmpName, EmpDesignation, EmpSalary });
            employeesTable.Location = new Point(20, 20);
            employeesTable.MultiSelect = false;
            employeesTable.Name = "employeesTable";
            employeesTable.ReadOnly = true;
            employeesTable.RowHeadersVisible = false;
            employeesTable.RowHeadersWidth = 51;
            employeesTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            employeesTable.Size = new Size(430, 330);
            employeesTable.TabIndex = 0;
          
            EmpName.HeaderText = "Name";
            EmpName.Name = "EmpName";
            EmpName.ReadOnly = true;
            EmpName.Width = 140;
            
            EmpDesignation.HeaderText = "Designation";
            EmpDesignation.Name = "EmpDesignation";
            EmpDesignation.ReadOnly = true;
            EmpDesignation.Width = 140;
            
            EmpSalary.HeaderText = "Salary";
            EmpSalary.Name = "EmpSalary";
            EmpSalary.ReadOnly = true;
            EmpSalary.Width = 140;
           
            labelEmpName.AutoSize = true;
            labelEmpName.Location = new Point(480, 30);
            labelEmpName.Name = "labelEmpName";
            labelEmpName.Size = new Size(51, 20);
            labelEmpName.TabIndex = 1;
            labelEmpName.Text = "Name:";
            
            empNameBox.Location = new Point(580, 27);
            empNameBox.Name = "empNameBox";
            empNameBox.Size = new Size(170, 27);
            empNameBox.TabIndex = 2;
            
            labelEmpSalary.AutoSize = true;
            labelEmpSalary.Location = new Point(480, 75);
            labelEmpSalary.Name = "labelEmpSalary";
            labelEmpSalary.Size = new Size(52, 20);
            labelEmpSalary.TabIndex = 3;
            labelEmpSalary.Text = "Salary:";
           
            empSalaryBox.Location = new Point(580, 72);
            empSalaryBox.Name = "empSalaryBox";
            empSalaryBox.Size = new Size(170, 27);
            empSalaryBox.TabIndex = 4;
           
            labelEmpDes.AutoSize = true;
            labelEmpDes.Location = new Point(480, 120);
            labelEmpDes.Name = "labelEmpDes";
            labelEmpDes.Size = new Size(91, 20);
            labelEmpDes.TabIndex = 5;
            labelEmpDes.Text = "Designation:";
             
        
            empDesignationBox.Location = new Point(580, 117);
            empDesignationBox.Name = "empDesignationBox";
            empDesignationBox.Size = new Size(170, 27);
            empDesignationBox.TabIndex = 6;
            
            hireBtn.Location = new Point(580, 165);
            hireBtn.Name = "hireBtn";
            hireBtn.Size = new Size(170, 35);
            hireBtn.TabIndex = 7;
            hireBtn.Text = "Hire Employee";
            hireBtn.UseVisualStyleBackColor = true;
            
            fireBtn.Location = new Point(580, 220);
            fireBtn.Name = "fireBtn";
            fireBtn.Size = new Size(170, 35);
            fireBtn.TabIndex = 8;
            fireBtn.Text = "Fire Employee";
            fireBtn.UseVisualStyleBackColor = true;
           
            totalEmployeesLabel.AutoSize = true;
            totalEmployeesLabel.Location = new Point(20, 370);
            totalEmployeesLabel.Name = "totalEmployeesLabel";
            totalEmployeesLabel.Size = new Size(140, 20);
            totalEmployeesLabel.TabIndex = 9;
            totalEmployeesLabel.Text = "Total Employees: 0";
            
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(835, 520);
            Controls.Add(hrPanel);
            Controls.Add(loginBtn);
            Controls.Add(passwordBox);
            Controls.Add(labelPass);
            Controls.Add(usernameBox);
            Controls.Add(labelUser);
            Name = "EmployeeForm";
            Text = "HR & Employee Management";
            hrPanel.ResumeLayout(false);
            hrPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)employeesTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelUser;
        private TextBox usernameBox;
        private Label labelPass;
        private TextBox passwordBox;
        private Button loginBtn;
        private Panel hrPanel;
        private DataGridView employeesTable;
        private DataGridViewTextBoxColumn EmpName;
        private DataGridViewTextBoxColumn EmpDesignation;
        private DataGridViewTextBoxColumn EmpSalary;
        private Label labelEmpName;
        private TextBox empNameBox;
        private Label labelEmpSalary;
        private TextBox empSalaryBox;
        private Label labelEmpDes;
        private TextBox empDesignationBox;
        private Button hireBtn;
        private Button fireBtn;
        private Label totalEmployeesLabel;
    }
}