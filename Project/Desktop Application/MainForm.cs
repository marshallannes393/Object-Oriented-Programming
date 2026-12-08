using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            invoiceBtn.Click += invoiceBtn_Click;
            inventoryBtn.Click += inventoryBtn_Click;
            employeeBtn.Click += employeeBtn_Click;
            exitBtn.Click += exitBtn_Click;
        }

        private void invoiceBtn_Click(object sender, EventArgs e)
        {
            Form1 invoiceForm = new Form1();
            invoiceForm.ShowDialog();
        }

        private void inventoryBtn_Click(object sender, EventArgs e)
        {
            InventoryForm invForm = new InventoryForm();
            invForm.ShowDialog();
        }

        private void employeeBtn_Click(object sender, EventArgs e)
        {
            EmployeeForm empForm = new EmployeeForm();
            empForm.ShowDialog();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}