using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly InventoryService _service = new InventoryService();

        public Form1()
        {
            InitializeComponent();

            productsTable.CellClick += productsTable_CellClick;
            productsTable.SelectionChanged += productsTable_SelectionChanged;
            productsTable.KeyDown += productsTable_KeyDown;
            productsTable.KeyUp += productsTable_KeyUp;

            itemBox.TextChanged += inputBox_TextChanged;
            discountBox.TextChanged += inputBox_TextChanged;
            discountBox.KeyUp += discountBox_KeyUp;

            addItemBtn.Click += addItemBtn_Click;
            printBillBtn.Click += printBillBtn_Click;

            LoadProducts();
        }

        private void LoadProducts()
        {
            productsTable.Rows.Clear();
            List<Item> products = _service.GetInventory();

            for (int i = 0; i < products.Count; i++)
            {
                productsTable.Rows.Add(
                    products[i].GetId(),
                    products[i].GetName(),
                    products[i].GetPrice()
                );
            }
        }

        private void TableToFields()
        {
            if (productsTable.CurrentCell == null)
                return;

            int index = productsTable.CurrentCell.RowIndex;
            if (index >= 0 && index < productsTable.Rows.Count)
            {
                if (productsTable.Rows[index].Cells[0].Value == null)
                    return;

                string id = productsTable.Rows[index].Cells[0].Value.ToString();
                string name = productsTable.Rows[index].Cells[1].Value.ToString();
                string price = productsTable.Rows[index].Cells[2].Value.ToString();

                productIdLabel.Text = id;
                productLabel.Text = name;
                salePriceLabel.Text = price;

                CalculateSingleTotal();
            }
        }

        private void CalculateSingleTotal()
        {
            if (string.IsNullOrWhiteSpace(salePriceLabel.Text))
                return;

            try
            {
                float fPrice = float.Parse(salePriceLabel.Text);
                int iItems = string.IsNullOrWhiteSpace(itemBox.Text) ? 0 : int.Parse(itemBox.Text);
                itemBox.ForeColor = Color.Black;

                float fDiscount = 0;
                if (!string.IsNullOrWhiteSpace(discountBox.Text))
                {
                    fDiscount = float.Parse(discountBox.Text);
                    discountBox.ForeColor = Color.Black;
                }

                float total = (fPrice * iItems) - fDiscount;
                totalPriceLabel.Text = total.ToString();
            }
            catch
            {
                itemBox.ForeColor = Color.Red;
                totalPriceLabel.Text = "0";
            }
        }

        private void AddBillItemToTable()
        {
            if (string.IsNullOrWhiteSpace(productIdLabel.Text) || string.IsNullOrWhiteSpace(itemBox.Text))
                return;

            int qty;
            if (!int.TryParse(itemBox.Text, out qty) || qty <= 0)
                return;

            string id = productIdLabel.Text;
            string product = productLabel.Text;
            string price = salePriceLabel.Text;
            string items = itemBox.Text;
            string discount = string.IsNullOrWhiteSpace(discountBox.Text) ? "0" : discountBox.Text;
            string total = totalPriceLabel.Text;

            billTable.Rows.Add(id, product, price, items, discount, total);

            CalculateGrandTotal();

            itemBox.Text = "0";
            discountBox.Text = "0";
            totalPriceLabel.Text = "0";
            productsTable.Focus();
        }

        private void CalculateGrandTotal()
        {
            float grandTotal = 0;
            for (int i = 0; i < billTable.Rows.Count; i++)
            {
                if (billTable.Rows[i].Cells[5].Value != null)
                {
                    grandTotal += float.Parse(billTable.Rows[i].Cells[5].Value.ToString());
                }
            }
            grandTotalLabel.Text = grandTotal.ToString();
        }

        private void productsTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TableToFields();
        }

        private void productsTable_SelectionChanged(object sender, EventArgs e)
        {
            TableToFields();
        }

        private void productsTable_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
        }

        private void productsTable_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                itemBox.Focus();
                itemBox.SelectAll();
            }
        }

        private void inputBox_TextChanged(object sender, EventArgs e)
        {
            CalculateSingleTotal();
        }

        private void discountBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AddBillItemToTable();
            }
        }

        private void addItemBtn_Click(object sender, EventArgs e)
        {
            AddBillItemToTable();
        }

        private void printBillBtn_Click(object sender, EventArgs e)
        {
            if (billTable.Rows.Count == 0)
                return;

            for (int i = 0; i < billTable.Rows.Count; i++)
            {
                string productName = billTable.Rows[i].Cells[1].Value.ToString();
                int qty = Convert.ToInt32(billTable.Rows[i].Cells[3].Value);
                _service.ProcessSale(productName, qty);
            }

            MessageBox.Show("Bill Completed! Grand Total: Rs. " + grandTotalLabel.Text);

            billTable.Rows.Clear();
            grandTotalLabel.Text = "0";
            LoadProducts();
        }
    }
}