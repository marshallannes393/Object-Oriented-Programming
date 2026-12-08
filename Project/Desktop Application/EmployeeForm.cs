using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GroceryStore;

namespace WinFormsApp1
{
    public partial class EmployeeForm : Form
    {
        private readonly eservice _service = new eservice();
        private int _attempts = 0;

        public EmployeeForm()
        {
            InitializeComponent();

            loginBtn.Click += loginBtn_Click;
            hireBtn.Click += hireBtn_Click;
            fireBtn.Click += fireBtn_Click;
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            if (usernameBox.Text == "manager" && passwordBox.Text == "1234")
            {
                MessageBox.Show("Login Successful");
                loginBtn.Enabled = false;
                usernameBox.Enabled = false;
                passwordBox.Enabled = false;
                hrPanel.Enabled = true;
                LoadEmployees();
            }
            else
            {
                _attempts++;
                if (_attempts >= 3)
                {
                    MessageBox.Show("Too many attempts.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Wrong Login");
                }
            }
        }

        private void LoadEmployees()
        {
            employeesTable.Rows.Clear();
            List<Employee> roster = _service.GetRoster();

            for (int i = 0; i < roster.Count; i++)
            {
                employeesTable.Rows.Add(
                    roster[i].getename(),
                    roster[i].getdesignation(),
                    roster[i].getesalary()
                );
            }

            totalEmployeesLabel.Text = "Total Employees: " + _service.getno();
        }

        private void hireBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(empNameBox.Text) || string.IsNullOrWhiteSpace(empDesignationBox.Text))
            {
                MessageBox.Show("Enter all employee details.");
                return;
            }

            int salary;
            if (!int.TryParse(empSalaryBox.Text, out salary) || salary <= 0)
            {
                MessageBox.Show("Enter a valid salary.");
                return;
            }

            if (_service.addemployee(empNameBox.Text, salary, empDesignationBox.Text))
            {
                MessageBox.Show("Employee successfully hired!");
                empNameBox.Clear();
                empSalaryBox.Clear();
                empDesignationBox.Clear();
                LoadEmployees();
            }
            else
            {
                MessageBox.Show("There can only ever be one manager");
            }
        }

        private void fireBtn_Click(object sender, EventArgs e)
        {
            if (employeesTable.CurrentCell == null || _service.getno() == 0)
            {
                MessageBox.Show("Select an employee to fire.");
                return;
            }

            int index = employeesTable.CurrentCell.RowIndex;
            string targetName = employeesTable.Rows[index].Cells[0].Value.ToString();

            _service.FireEmployee(targetName);
            MessageBox.Show("Employee has been terminated.");
            LoadEmployees();
        }
    }
}
