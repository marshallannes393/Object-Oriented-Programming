using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace WinFormsApp1
{
    partial class InventoryForm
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
            inventoryPanel = new Panel();
            stockTable = new DataGridView();
            StockId = new DataGridViewTextBoxColumn();
            StockCategory = new DataGridViewTextBoxColumn();
            StockName = new DataGridViewTextBoxColumn();
            StockPrice = new DataGridViewTextBoxColumn();
            labelCat = new Label();
            categoryBox = new TextBox();
            labelItemName = new Label();
            itemNameBox = new TextBox();
            labelItemPrice = new Label();
            itemPriceBox = new TextBox();
            addStockBtn = new Button();
            topCatBtn = new Button();
            totalStockLabel = new Label();
            inventoryPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)stockTable).BeginInit();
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

            inventoryPanel.BorderStyle = BorderStyle.FixedSingle;
            inventoryPanel.Controls.Add(totalStockLabel);
            inventoryPanel.Controls.Add(topCatBtn);
            inventoryPanel.Controls.Add(addStockBtn);
            inventoryPanel.Controls.Add(itemPriceBox);
            inventoryPanel.Controls.Add(labelItemPrice);
            inventoryPanel.Controls.Add(itemNameBox);
            inventoryPanel.Controls.Add(labelItemName);
            inventoryPanel.Controls.Add(categoryBox);
            inventoryPanel.Controls.Add(labelCat);
            inventoryPanel.Controls.Add(stockTable);
            inventoryPanel.Enabled = false;
            inventoryPanel.Location = new Point(25, 70);
            inventoryPanel.Name = "inventoryPanel";
            inventoryPanel.Size = new Size(800, 420);
            inventoryPanel.TabIndex = 5;

            stockTable.AllowUserToAddRows = false;
            stockTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            stockTable.Columns.AddRange(new DataGridViewColumn[] { StockId, StockCategory, StockName, StockPrice });
            stockTable.Location = new Point(20, 20);
            stockTable.MultiSelect = false;
            stockTable.Name = "stockTable";
            stockTable.ReadOnly = true;
            stockTable.RowHeadersVisible = false;
            stockTable.RowHeadersWidth = 51;
            stockTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            stockTable.Size = new Size(450, 330);
            stockTable.TabIndex = 0;

            StockId.HeaderText = "ID";
            StockId.Name = "StockId";
            StockId.ReadOnly = true;
            StockId.Width = 70;

            StockCategory.HeaderText = "Category";
            StockCategory.Name = "StockCategory";
            StockCategory.ReadOnly = true;
            StockCategory.Width = 130;

            StockName.HeaderText = "Name";
            StockName.Name = "StockName";
            StockName.ReadOnly = true;
            StockName.Width = 130;

            StockPrice.HeaderText = "Price";
            StockPrice.Name = "StockPrice";
            StockPrice.ReadOnly = true;
            StockPrice.Width = 110;

            labelCat.AutoSize = true;
            labelCat.Location = new Point(495, 30);
            labelCat.Name = "labelCat";
            labelCat.Size = new Size(70, 20);
            labelCat.TabIndex = 1;
            labelCat.Text = "Category:";

            categoryBox.Location = new Point(595, 27);
            categoryBox.Name = "categoryBox";
            categoryBox.Size = new Size(175, 27);
            categoryBox.TabIndex = 2;

            labelItemName.AutoSize = true;
            labelItemName.Location = new Point(495, 75);
            labelItemName.Name = "labelItemName";
            labelItemName.Size = new Size(86, 20);
            labelItemName.TabIndex = 3;
            labelItemName.Text = "Item Name:";

            itemNameBox.Location = new Point(595, 72);
            itemNameBox.Name = "itemNameBox";
            itemNameBox.Size = new Size(175, 27);
            itemNameBox.TabIndex = 4;

            labelItemPrice.AutoSize = true;
            labelItemPrice.Location = new Point(495, 120);
            labelItemPrice.Name = "labelItemPrice";
            labelItemPrice.Size = new Size(44, 20);
            labelItemPrice.TabIndex = 5;
            labelItemPrice.Text = "Price:";

            itemPriceBox.Location = new Point(595, 117);
            itemPriceBox.Name = "itemPriceBox";
            itemPriceBox.Size = new Size(175, 27);
            itemPriceBox.TabIndex = 6;

            addStockBtn.Location = new Point(595, 165);
            addStockBtn.Name = "addStockBtn";
            addStockBtn.Size = new Size(175, 35);
            addStockBtn.TabIndex = 7;
            addStockBtn.Text = "Add Item to Stock";
            addStockBtn.UseVisualStyleBackColor = true;

            topCatBtn.Location = new Point(595, 220);
            topCatBtn.Name = "topCatBtn";
            topCatBtn.Size = new Size(175, 35);
            topCatBtn.TabIndex = 8;
            topCatBtn.Text = "Top Category";
            topCatBtn.UseVisualStyleBackColor = true;

            totalStockLabel.AutoSize = true;
            totalStockLabel.Location = new Point(20, 370);
            totalStockLabel.Name = "totalStockLabel";
            totalStockLabel.Size = new Size(110, 20);
            totalStockLabel.TabIndex = 9;
            totalStockLabel.Text = "Total Items: 0";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(855, 520);
            Controls.Add(inventoryPanel);
            Controls.Add(loginBtn);
            Controls.Add(passwordBox);
            Controls.Add(labelPass);
            Controls.Add(usernameBox);
            Controls.Add(labelUser);
            Name = "InventoryForm";
            Text = "Inventory Management";
            inventoryPanel.ResumeLayout(false);
            inventoryPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)stockTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelUser;
        private TextBox usernameBox;
        private Label labelPass;
        private TextBox passwordBox;
        private Button loginBtn;
        private Panel inventoryPanel;
        private DataGridView stockTable;
        private DataGridViewTextBoxColumn StockId;
        private DataGridViewTextBoxColumn StockCategory;
        private DataGridViewTextBoxColumn StockName;
        private DataGridViewTextBoxColumn StockPrice;
        private Label labelCat;
        private TextBox categoryBox;
        private Label labelItemName;
        private TextBox itemNameBox;
        private Label labelItemPrice;
        private TextBox itemPriceBox;
        private Button addStockBtn;
        private Button topCatBtn;
        private Label totalStockLabel;
    }
}