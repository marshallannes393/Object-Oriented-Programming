namespace WinFormsApp1
{
    partial class Form1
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
            productsTable = new DataGridView();
            ProductId = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            ProductPrice = new DataGridViewTextBoxColumn();
            billTable = new DataGridView();
            BillProductId = new DataGridViewTextBoxColumn();
            BillProductName = new DataGridViewTextBoxColumn();
            BillSalePrice = new DataGridViewTextBoxColumn();
            BillItems = new DataGridViewTextBoxColumn();
            BillDiscount = new DataGridViewTextBoxColumn();
            BillTotalPrice = new DataGridViewTextBoxColumn();
            productIdLabel = new Label();
            productLabel = new Label();
            salePriceLabel = new Label();
            itemBox = new TextBox();
            discountBox = new TextBox();
            totalPriceLabel = new Label();
            addItemBtn = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            grandTotalLabel = new Label();
            label7 = new Label();
            printBillBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)productsTable).BeginInit();
            ((System.ComponentModel.ISupportInitialize)billTable).BeginInit();
            SuspendLayout();
            
            productsTable.AllowUserToAddRows = false;
            productsTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            productsTable.Columns.AddRange(new DataGridViewColumn[] { ProductId, ProductName, ProductPrice });
            productsTable.Location = new Point(12, 108);
            productsTable.MultiSelect = false;
            productsTable.Name = "productsTable";
            productsTable.ReadOnly = true;
            productsTable.RowHeadersVisible = false;
            productsTable.RowHeadersWidth = 51;
            productsTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            productsTable.Size = new Size(360, 350);
            productsTable.TabIndex = 0;
           
            ProductId.HeaderText = "Id";
            ProductId.MinimumWidth = 6;
            ProductId.Name = "ProductId";
            ProductId.ReadOnly = true;
            ProductId.Width = 115;
            
            ProductName.HeaderText = "Name";
            ProductName.MinimumWidth = 6;
            ProductName.Name = "ProductName";
            ProductName.ReadOnly = true;
            ProductName.Width = 120;
            
            ProductPrice.HeaderText = "Price";
            ProductPrice.MinimumWidth = 6;
            ProductPrice.Name = "ProductPrice";
            ProductPrice.ReadOnly = true;
            ProductPrice.Width = 120;
            
            billTable.AllowUserToAddRows = false;
            billTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            billTable.Columns.AddRange(new DataGridViewColumn[] { BillProductId, BillProductName, BillSalePrice, BillItems, BillDiscount, BillTotalPrice });
            billTable.Location = new Point(585, 108);
            billTable.MultiSelect = false;
            billTable.Name = "billTable";
            billTable.ReadOnly = true;
            billTable.RowHeadersVisible = false;
            billTable.RowHeadersWidth = 51;
            billTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            billTable.Size = new Size(720, 195);
            billTable.TabIndex = 1;
            
            BillProductId.HeaderText = "Id";
            BillProductId.MinimumWidth = 6;
            BillProductId.Name = "BillProductId";
            BillProductId.ReadOnly = true;
            BillProductId.Width = 115;
            
            BillProductName.HeaderText = "Product Name";
            BillProductName.MinimumWidth = 6;
            BillProductName.Name = "BillProductName";
            BillProductName.ReadOnly = true;
            BillProductName.Width = 120;
           
            BillSalePrice.HeaderText = "Sale Price";
            BillSalePrice.MinimumWidth = 6;
            BillSalePrice.Name = "BillSalePrice";
            BillSalePrice.ReadOnly = true;
            BillSalePrice.Width = 120;
           
            BillItems.HeaderText = "Items";
            BillItems.MinimumWidth = 6;
            BillItems.Name = "BillItems";
            BillItems.ReadOnly = true;
            BillItems.Width = 120;
            
            BillDiscount.HeaderText = "Discount";
            BillDiscount.MinimumWidth = 6;
            BillDiscount.Name = "BillDiscount";
            BillDiscount.ReadOnly = true;
            BillDiscount.Width = 120;
            
            BillTotalPrice.HeaderText = "Total Price";
            BillTotalPrice.MinimumWidth = 6;
            BillTotalPrice.Name = "BillTotalPrice";
            BillTotalPrice.ReadOnly = true;
            BillTotalPrice.Width = 120;
            
            productIdLabel.AutoSize = true;
            productIdLabel.Location = new Point(448, 108);
            productIdLabel.Name = "productIdLabel";
            productIdLabel.Size = new Size(17, 20);
            productIdLabel.TabIndex = 2;
            productIdLabel.Text = "0";
            
            productLabel.AutoSize = true;
            productLabel.Location = new Point(450, 128);
            productLabel.Name = "productLabel";
            productLabel.Size = new Size(15, 20);
            productLabel.TabIndex = 3;
            productLabel.Text = "-";
            
            salePriceLabel.AutoSize = true;
            salePriceLabel.Location = new Point(448, 148);
            salePriceLabel.Name = "salePriceLabel";
            salePriceLabel.Size = new Size(17, 20);
            salePriceLabel.TabIndex = 4;
            salePriceLabel.Text = "0";
            
            itemBox.Location = new Point(448, 171);
            itemBox.Name = "itemBox";
            itemBox.Size = new Size(125, 27);
            itemBox.TabIndex = 6;
            itemBox.Text = "0";
            
            discountBox.Location = new Point(448, 204);
            discountBox.Name = "discountBox";
            discountBox.Size = new Size(125, 27);
            discountBox.TabIndex = 7;
            discountBox.Text = "0";
            
            totalPriceLabel.AutoSize = true;
            totalPriceLabel.Location = new Point(450, 238);
            totalPriceLabel.Name = "totalPriceLabel";
            totalPriceLabel.Size = new Size(17, 20);
            totalPriceLabel.TabIndex = 8;
            totalPriceLabel.Text = "0";
            
            addItemBtn.Location = new Point(448, 268);
            addItemBtn.Name = "addItemBtn";
            addItemBtn.Size = new Size(110, 32);
            addItemBtn.TabIndex = 9;
            addItemBtn.Text = "Add Item";
            addItemBtn.UseVisualStyleBackColor = true;
            
            label1.AutoSize = true;
            label1.Location = new Point(378, 108);
            label1.Name = "label1";
            label1.Size = new Size(22, 20);
            label1.TabIndex = 10;
            label1.Text = "Id:";
            
            label2.AutoSize = true;
            label2.Location = new Point(378, 128);
            label2.Name = "label2";
            label2.Size = new Size(63, 20);
            label2.TabIndex = 11;
            label2.Text = "Product:";
            
            label3.AutoSize = true;
            label3.Location = new Point(378, 148);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 12;
            label3.Text = "Price:";
            
            label4.AutoSize = true;
            label4.Location = new Point(378, 174);
            label4.Name = "label4";
            label4.Size = new Size(48, 20);
            label4.TabIndex = 13;
            label4.Text = "Items:";
            
            label5.AutoSize = true;
            label5.Location = new Point(378, 207);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 14;
            label5.Text = "Discount:";
            
            label6.AutoSize = true;
            label6.Location = new Point(378, 238);
            label6.Name = "label6";
            label6.Size = new Size(45, 20);
            label6.TabIndex = 15;
            label6.Text = "Total:";
            
            grandTotalLabel.AutoSize = true;
            grandTotalLabel.Location = new Point(1196, 317);
            grandTotalLabel.Name = "grandTotalLabel";
            grandTotalLabel.Size = new Size(17, 20);
            grandTotalLabel.TabIndex = 16;
            grandTotalLabel.Text = "0";
            
            label7.AutoSize = true;
            label7.Location = new Point(1101, 317);
            label7.Name = "label7";
            label7.Size = new Size(89, 20);
            label7.TabIndex = 17;
            label7.Text = "Grand Total:";
            
            printBillBtn.Location = new Point(1101, 350);
            printBillBtn.Name = "printBillBtn";
            printBillBtn.Size = new Size(120, 35);
            printBillBtn.TabIndex = 18;
            printBillBtn.Text = "Print Bill";
            printBillBtn.UseVisualStyleBackColor = true;
            
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1321, 670);
            Controls.Add(printBillBtn);
            Controls.Add(label7);
            Controls.Add(grandTotalLabel);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(addItemBtn);
            Controls.Add(totalPriceLabel);
            Controls.Add(discountBox);
            Controls.Add(itemBox);
            Controls.Add(salePriceLabel);
            Controls.Add(productLabel);
            Controls.Add(productIdLabel);
            Controls.Add(billTable);
            Controls.Add(productsTable);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)productsTable).EndInit();
            ((System.ComponentModel.ISupportInitialize)billTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView productsTable;
        private DataGridViewTextBoxColumn ProductId;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn ProductPrice;
        private DataGridView billTable;
        private DataGridViewTextBoxColumn BillProductId;
        private DataGridViewTextBoxColumn BillProductName;
        private DataGridViewTextBoxColumn BillSalePrice;
        private DataGridViewTextBoxColumn BillItems;
        private DataGridViewTextBoxColumn BillDiscount;
        private DataGridViewTextBoxColumn BillTotalPrice;
        private Label productIdLabel;
        private Label productLabel;
        private Label salePriceLabel;
        private TextBox itemBox;
        private TextBox discountBox;
        private Label totalPriceLabel;
        private Button addItemBtn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label grandTotalLabel;
        private Label label7;
        private Button printBillBtn;
    }
}