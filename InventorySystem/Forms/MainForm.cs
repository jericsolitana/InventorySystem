using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventorySystem.Forms
{
    public partial class MainForm : Form
    {

        private System.Collections.Generic.List<InventorySystem.Models.SaleItem> cartItems =
       new System.Collections.Generic.List<InventorySystem.Models.SaleItem>();

        public MainForm()
        {
            InitializeComponent();
        }

        private void lblUser_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUser.Text = $"Logged in as: {LoginForm.CurrentUser.Username} ({LoginForm.CurrentUser.Role})";
            LoadDashboard();
            LoadCategories();
            LoadCategoryCombo();
            LoadProducts();
            LoadSalesProducts();
            LoadReportTypes();

            if (LoginForm.CurrentUser.Role != "Admin")
                tabReports.Enabled = false;
        }

        private void LoadDashboard()
        {
            var totalProducts = Database.DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Products");
            lblTotalProducts.Text = "Total Products: " + totalProducts.ToString();

            var lowStock = Database.DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Products WHERE Stock <= Reorder");
            lblLowStock.Text = "Low Stock: " + lowStock.ToString();

            var todaySales = Database.DatabaseHelper.ExecuteScalar(
                "SELECT IFNULL(SUM(TotalAmount),0) FROM Sales WHERE date(SaleDate)=date('now')");
            lblTodaySales.Text = "Today: ₱" + Convert.ToDouble(todaySales).ToString("N2");

            var dt = Database.DatabaseHelper.ExecuteQuery(
                "SELECT Name, Stock, Reorder FROM Products WHERE Stock <= Reorder ORDER BY Stock ASC");
            dgvLowStock.DataSource = dt;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new LoginForm().Show();
                this.Close();
            }
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCategoryName.Text))
            {
                MessageBox.Show("Category name is required.");
                return;
            }

            Database.DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO Categories (Name, Description) VALUES (@name, @desc)",
                new[]
                {
            new System.Data.SQLite.SQLiteParameter("@name", txtCategoryName.Text.Trim()),
            new System.Data.SQLite.SQLiteParameter("@desc", txtDescription.Text.Trim())
                });

            ClearCategoryFields();
            LoadCategories();
            MessageBox.Show("Category added!");
        }

        private void btnUpdateCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category to update.");
                return;
            }

            int id = Convert.ToInt32(dgvCategories.SelectedRows[0].Cells["Id"].Value);

            Database.DatabaseHelper.ExecuteNonQuery(
                "UPDATE Categories SET Name=@name, Description=@desc WHERE Id=@id",
                new[]
                {
            new System.Data.SQLite.SQLiteParameter("@name", txtCategoryName.Text.Trim()),
            new System.Data.SQLite.SQLiteParameter("@desc", txtDescription.Text.Trim()),
            new System.Data.SQLite.SQLiteParameter("@id", id)
                });

            ClearCategoryFields();
            LoadCategories();
            MessageBox.Show("Category updated!");
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category to delete.");
                return;
            }

            if (MessageBox.Show("Delete this category?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvCategories.SelectedRows[0].Cells["Id"].Value);
                Database.DatabaseHelper.ExecuteNonQuery(
                    "DELETE FROM Categories WHERE Id=@id",
                    new[] { new System.Data.SQLite.SQLiteParameter("@id", id) });

                ClearCategoryFields();
                LoadCategories();
            }
        }

        private void LoadCategories()
        {
            dgvCategories.DataSource = Database.DatabaseHelper.ExecuteQuery(
                "SELECT Id, Name, Description FROM Categories ORDER BY Name");

            if (dgvCategories.Columns.Contains("Id"))
                dgvCategories.Columns["Id"].Visible = false;
        }

        private void ClearCategoryFields()
        {
            txtCategoryName.Clear();
            txtDescription.Clear();
        }

        private void dgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count > 0)
            {
                var row = dgvCategories.SelectedRows[0];
                txtCategoryName.Text = row.Cells["Name"].Value?.ToString();
                txtDescription.Text = row.Cells["Description"].Value?.ToString();
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProductName.Text) ||
       string.IsNullOrEmpty(txtPrice.Text) ||
       string.IsNullOrEmpty(txtStock.Text))
            {
                MessageBox.Show("Product name, price and stock are required.");
                return;
            }

            Database.DatabaseHelper.ExecuteNonQuery(@"
        INSERT INTO Products (Name, CategoryId, Price, Stock, Reorder, Barcode)
        VALUES (@name, @cat, @price, @stock, @reorder, @barcode)",
                new[]
                {
            new System.Data.SQLite.SQLiteParameter("@name", txtProductName.Text.Trim()),
            new System.Data.SQLite.SQLiteParameter("@cat", cmbCategory.SelectedValue),
            new System.Data.SQLite.SQLiteParameter("@price", double.Parse(txtPrice.Text)),
            new System.Data.SQLite.SQLiteParameter("@stock", int.Parse(txtStock.Text)),
            new System.Data.SQLite.SQLiteParameter("@reorder", string.IsNullOrEmpty(txtReorder.Text) ? 5 : int.Parse(txtReorder.Text)),
            new System.Data.SQLite.SQLiteParameter("@barcode", txtBarcode.Text.Trim())
                });

            ClearProductFields();
            LoadProducts();
            MessageBox.Show("Product added!");
        }

        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to update.");
                return;
            }

            int id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["Id"].Value);

            Database.DatabaseHelper.ExecuteNonQuery(@"
        UPDATE Products 
        SET Name=@name, CategoryId=@cat, Price=@price, 
            Stock=@stock, Reorder=@reorder, Barcode=@barcode
        WHERE Id=@id",
                new[]
                {
            new System.Data.SQLite.SQLiteParameter("@name", txtProductName.Text.Trim()),
            new System.Data.SQLite.SQLiteParameter("@cat", cmbCategory.SelectedValue),
            new System.Data.SQLite.SQLiteParameter("@price", double.Parse(txtPrice.Text)),
            new System.Data.SQLite.SQLiteParameter("@stock", int.Parse(txtStock.Text)),
            new System.Data.SQLite.SQLiteParameter("@reorder", string.IsNullOrEmpty(txtReorder.Text) ? 5 : int.Parse(txtReorder.Text)),
            new System.Data.SQLite.SQLiteParameter("@barcode", txtBarcode.Text.Trim()),
            new System.Data.SQLite.SQLiteParameter("@id", id)
                });

            ClearProductFields();
            LoadProducts();
            MessageBox.Show("Product updated!");
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }

            if (MessageBox.Show("Delete this product?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["Id"].Value);
                Database.DatabaseHelper.ExecuteNonQuery(
                    "DELETE FROM Products WHERE Id=@id",
                    new[] { new System.Data.SQLite.SQLiteParameter("@id", id) });

                ClearProductFields();
                LoadProducts();
            }
        }

        private void LoadProducts(string search = "")
        {
            dgvProducts.DataSource = Database.DatabaseHelper.ExecuteQuery(@"
        SELECT p.Id, p.Name, c.Name AS Category, p.Price, p.Stock, p.Reorder, p.Barcode
        FROM Products p
        JOIN Categories c ON p.CategoryId = c.Id
        WHERE p.Name LIKE @search OR p.Barcode LIKE @search
        ORDER BY p.Name",
                new[] { new System.Data.SQLite.SQLiteParameter("@search", $"%{search}%") });

            if (dgvProducts.Columns.Contains("Id"))
                dgvProducts.Columns["Id"].Visible = false;

            // Highlight low stock in red
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.Cells["Stock"].Value != null && row.Cells["Reorder"].Value != null)
                {
                    int stock = Convert.ToInt32(row.Cells["Stock"].Value);
                    int reorder = Convert.ToInt32(row.Cells["Reorder"].Value);
                    if (stock <= reorder)
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                }
            }
        }

        private void LoadCategoryCombo()
        {
            var dt = Database.DatabaseHelper.ExecuteQuery(
                "SELECT Id, Name FROM Categories ORDER BY Name");
            cmbCategory.DataSource = dt;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
        }

        private void ClearProductFields()
        {
            txtProductName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtReorder.Clear();
            txtBarcode.Clear();
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var row = dgvProducts.SelectedRows[0];
                txtProductName.Text = row.Cells["Name"].Value?.ToString();
                txtPrice.Text = row.Cells["Price"].Value?.ToString();
                txtStock.Text = row.Cells["Stock"].Value?.ToString();
                txtReorder.Text = row.Cells["Reorder"].Value?.ToString();
                txtBarcode.Text = row.Cells["Barcode"].Value?.ToString();
            }

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts(txtSearch.Text.Trim());
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Enter a valid quantity.");
                return;
            }

            int productId = Convert.ToInt32(cmbProduct.SelectedValue);
            var dt = Database.DatabaseHelper.ExecuteQuery(
                "SELECT Name, Price, Stock FROM Products WHERE Id=@id",
                new[] { new System.Data.SQLite.SQLiteParameter("@id", productId) });

            if (dt.Rows.Count == 0) return;

            int availableStock = Convert.ToInt32(dt.Rows[0]["Stock"]);
            if (qty > availableStock)
            {
                MessageBox.Show($"Only {availableStock} units available in stock.");
                return;
            }

            var existing = cartItems.Find(x => x.ProductId == productId);
            if (existing != null)
            {
                if (existing.Quantity + qty > availableStock)
                {
                    MessageBox.Show($"Total quantity exceeds available stock ({availableStock}).");
                    return;
                }
                existing.Quantity += qty;
            }
            else
            {
                cartItems.Add(new InventorySystem.Models.SaleItem
                {
                    ProductId = productId,
                    ProductName = dt.Rows[0]["Name"].ToString(),
                    Quantity = qty,
                    UnitPrice = Convert.ToDouble(dt.Rows[0]["Price"])
                });
            }

            RefreshCart();
            txtQuantity.Text = "1";
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                int index = dgvCart.SelectedRows[0].Index;
                if (index < cartItems.Count)
                {
                    cartItems.RemoveAt(index);
                    RefreshCart();
                }
            }
        }

        private void btnProcessSale_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Cart is empty.");
                return;
            }

            double discount = double.TryParse(txtDiscount.Text, out double d) ? d : 0;
            double total = GetCartTotal() - discount;
            if (total < 0) total = 0;

            if (MessageBox.Show($"Process sale for ₱{total:N2}?", "Confirm Sale",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string saleSql = @"
            INSERT INTO Sales (UserId, TotalAmount, Discount)
            VALUES (@uid, @total, @disc);
            SELECT last_insert_rowid();";

                int saleId = Convert.ToInt32(Database.DatabaseHelper.ExecuteScalar(saleSql, new[]
                {
            new System.Data.SQLite.SQLiteParameter("@uid", LoginForm.CurrentUser.Id),
            new System.Data.SQLite.SQLiteParameter("@total", total),
            new System.Data.SQLite.SQLiteParameter("@disc", discount)
        }));

                foreach (var item in cartItems)
                {
                    Database.DatabaseHelper.ExecuteNonQuery(@"
                INSERT INTO SaleItems (SaleId, ProductId, Quantity, UnitPrice)
                VALUES (@sid, @pid, @qty, @price)",
                        new[]
                        {
                    new System.Data.SQLite.SQLiteParameter("@sid", saleId),
                    new System.Data.SQLite.SQLiteParameter("@pid", item.ProductId),
                    new System.Data.SQLite.SQLiteParameter("@qty", item.Quantity),
                    new System.Data.SQLite.SQLiteParameter("@price", item.UnitPrice)
                        });

                    Database.DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Products SET Stock = Stock - @qty WHERE Id=@pid",
                        new[]
                        {
                    new System.Data.SQLite.SQLiteParameter("@qty", item.Quantity),
                    new System.Data.SQLite.SQLiteParameter("@pid", item.ProductId)
                        });
                }

                // Show receipt
                string receipt = GenerateReceipt(saleId, total, discount);
                MessageBox.Show(receipt, "Receipt", MessageBoxButtons.OK);

                cartItems.Clear();
                txtDiscount.Text = "0";
                RefreshCart();
                LoadProducts();
                LoadSalesProducts();
                LoadDashboard();
            }
        }

        private void btnCancelSale_Click(object sender, EventArgs e)
        {
            if (cartItems.Count > 0 &&
       MessageBox.Show("Cancel current transaction?", "Confirm",
           MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                cartItems.Clear();
                txtDiscount.Text = "0";
                RefreshCart();
            }
        }

        private void LoadSalesProducts()
        {
            var dt = Database.DatabaseHelper.ExecuteQuery(
                "SELECT Id, Name, Price, Stock FROM Products WHERE Stock > 0 ORDER BY Name");
            cmbProduct.DataSource = dt;
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add("Product", "Product");
            dgvCart.Columns.Add("Qty", "Qty");
            dgvCart.Columns.Add("Unit Price", "Unit Price");
            dgvCart.Columns.Add("Subtotal", "Subtotal");

            foreach (var item in cartItems)
            {
                dgvCart.Rows.Add(
                    item.ProductName,
                    item.Quantity,
                    $"₱{item.UnitPrice:N2}",
                    $"₱{item.Subtotal:N2}"
                );
            }

            lblTotal.Text = $"Total: ₱{GetCartTotal():N2}";
        }

        private double GetCartTotal()
        {
            double total = 0;
            foreach (var item in cartItems)
                total += item.Subtotal;
            return total;
        }

        private string GenerateReceipt(int saleId, double total, double discount)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("============================");
            sb.AppendLine("       STORE RECEIPT        ");
            sb.AppendLine("============================");
            sb.AppendLine($"Receipt #: {saleId:D6}");
            sb.AppendLine($"Date: {DateTime.Now:MM/dd/yyyy hh:mm tt}");
            sb.AppendLine($"Cashier: {LoginForm.CurrentUser.Username}");
            sb.AppendLine("----------------------------");

            foreach (var item in cartItems)
                sb.AppendLine($"{item.ProductName} x{item.Quantity} = ₱{item.Subtotal:N2}");

            sb.AppendLine("----------------------------");
            if (discount > 0)
            {
                sb.AppendLine($"Subtotal: ₱{(total + discount):N2}");
                sb.AppendLine($"Discount: -₱{discount:N2}");
            }
            sb.AppendLine($"TOTAL: ₱{total:N2}");
            sb.AppendLine("============================");
            sb.AppendLine("  Thank you for shopping!   ");
            sb.AppendLine("============================");
            return sb.ToString();
        }

        private void LoadReportTypes()
        {
            cmbReportType.Items.Clear();
            cmbReportType.Items.Add("Daily Sales");
            cmbReportType.Items.Add("Monthly Sales");
            cmbReportType.Items.Add("Top Products");
            cmbReportType.SelectedIndex = 0;
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            string report = cmbReportType.SelectedItem?.ToString();

            switch (report)
            {
                case "Daily Sales":
                    GenerateDailyReport();
                    break;
                case "Monthly Sales":
                    GenerateMonthlyReport();
                    break;
                case "Top Products":
                    GenerateTopProductsReport();
                    break;
            }
        }

        private void GenerateDailyReport()
        {
            string sql = @"
        SELECT
            date(s.SaleDate) AS Date,
            COUNT(s.Id) AS Transactions,
            SUM(s.TotalAmount) AS TotalSales,
            AVG(s.TotalAmount) AS AverageSale
        FROM Sales s
        WHERE date(s.SaleDate) BETWEEN date(@from) AND date(@to)
        GROUP BY date(s.SaleDate)
        ORDER BY date(s.SaleDate) DESC";

            var dt = Database.DatabaseHelper.ExecuteQuery(sql, new[]
            {
        new System.Data.SQLite.SQLiteParameter("@from", dtpFrom.Value.ToString("yyyy-MM-dd")),
        new System.Data.SQLite.SQLiteParameter("@to", dtpTo.Value.ToString("yyyy-MM-dd"))
    });

            dgvReport.DataSource = dt;

            double total = 0;
            foreach (System.Data.DataRow row in dt.Rows)
                total += Convert.ToDouble(row["TotalSales"]);

            lblReportTotal.Text = $"Grand Total: ₱{total:N2}";
        }

        private void GenerateMonthlyReport()
        {
            string sql = @"
        SELECT
            strftime('%Y-%m', s.SaleDate) AS Month,
            COUNT(s.Id) AS Transactions,
            SUM(s.TotalAmount) AS TotalSales
        FROM Sales s
        GROUP BY strftime('%Y-%m', s.SaleDate)
        ORDER BY Month DESC";

            dgvReport.DataSource = Database.DatabaseHelper.ExecuteQuery(sql);

            var total = Database.DatabaseHelper.ExecuteScalar(
                "SELECT IFNULL(SUM(TotalAmount),0) FROM Sales");
            lblReportTotal.Text = $"All-Time Total: ₱{Convert.ToDouble(total):N2}";
        }

        private void GenerateTopProductsReport()
        {
            string sql = @"
        SELECT
            p.Name AS Product,
            SUM(si.Quantity) AS TotalSold,
            SUM(si.Quantity * si.UnitPrice) AS Revenue
        FROM SaleItems si
        JOIN Products p ON si.ProductId = p.Id
        JOIN Sales s ON si.SaleId = s.Id
        WHERE date(s.SaleDate) BETWEEN date(@from) AND date(@to)
        GROUP BY p.Id
        ORDER BY TotalSold DESC
        LIMIT 20";

            dgvReport.DataSource = Database.DatabaseHelper.ExecuteQuery(sql, new[]
            {
        new System.Data.SQLite.SQLiteParameter("@from", dtpFrom.Value.ToString("yyyy-MM-dd")),
        new System.Data.SQLite.SQLiteParameter("@to", dtpTo.Value.ToString("yyyy-MM-dd"))
    });

            lblReportTotal.Text = "Top 20 best-selling products";
        }
    }
}
