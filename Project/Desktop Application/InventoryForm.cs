using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GroceryStore;

namespace WinFormsApp1
{
    public partial class InventoryForm : Form
    {
        private readonly InventoryService _service = new InventoryService();
        private int _attempts = 0;

        public InventoryForm()
        {
            InitializeComponent();

            loginBtn.Click += loginBtn_Click;
            addStockBtn.Click += addStockBtn_Click;
            topCatBtn.Click += topCatBtn_Click;
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            if (usernameBox.Text == "customer" && passwordBox.Text == "1234")
            {
                MessageBox.Show("Login Successful");
                loginBtn.Enabled = false;
                usernameBox.Enabled = false;
                passwordBox.Enabled = false;
                inventoryPanel.Enabled = true;
                LoadStock();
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

        private void LoadStock()
        {
            stockTable.Rows.Clear();
            List<Item> items = _service.GetInventory();

            for (int i = 0; i < items.Count; i++)
            {
                stockTable.Rows.Add(
                    items[i].GetId(),
                    items[i].GetCategory(),
                    items[i].GetName(),
                    items[i].GetPrice()
                );
            }

            totalStockLabel.Text = "Total Items: " + items.Count;
        }

        private void addStockBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(categoryBox.Text) || string.IsNullOrWhiteSpace(itemNameBox.Text))
            {
                MessageBox.Show("Enter category and item name.");
                return;
            }

            int price;
            if (!int.TryParse(itemPriceBox.Text, out price) || price <= 0)
            {
                MessageBox.Show("Enter a valid price.");
                return;
            }

            _service.AddItemToInventory(categoryBox.Text, itemNameBox.Text, price);
            MessageBox.Show("Item added to inventory!");

            categoryBox.Clear();
            itemNameBox.Clear();
            itemPriceBox.Clear();
            LoadStock();
        }

        private void topCatBtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show(_service.GetTopPerformingCategory());
        }
    }
}
