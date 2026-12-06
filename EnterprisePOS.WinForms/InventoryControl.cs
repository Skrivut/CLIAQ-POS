using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EnterprisePOS.Domain;
using EnterprisePOS.Services;

namespace EnterprisePOS.WinForms
{
    public sealed class InventoryControl : UserControl
    {
        private readonly User currentUser;
        private readonly InventoryService service = new InventoryService();

        private readonly TextBox txtSearch = new TextBox { Width = 220 };
        private readonly CheckBox chkLowStock = new CheckBox { Text = "Low stock only", AutoSize = true, Padding = new Padding(6, 4, 0, 0) };
        private readonly DataGridView productGrid;
        private readonly DataGridView logGrid;

        private readonly Label lblSelectedProduct = new Label
        {
            Text = "Select a product",
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Padding = new Padding(0, 6, 12, 0)
        };
        private readonly NumericUpDown numAdjust = new NumericUpDown { Minimum = -10000, Maximum = 10000, Width = 80 };
        private readonly ComboBox cmbReason = new ComboBox { Width = 200, DropDownStyle = ComboBoxStyle.DropDown };

        private Product selectedProduct;

        public InventoryControl(User user)
        {
            currentUser = user;
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            Padding = new Padding(12);

            var topBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(0, 6, 0, 6) };
            var btnSearch = MakeButton("Search", Color.FromArgb(30, 58, 120));
            var btnAdd = MakeButton("+ Add Product", Color.FromArgb(0, 137, 123), 115);
            var btnEdit = MakeButton("Edit", Color.FromArgb(69, 90, 100), 80);
            var btnDelete = MakeButton("Delete", Color.FromArgb(198, 40, 40), 80);

            btnSearch.Click += (s, e) => LoadProducts();
            chkLowStock.CheckedChanged += (s, e) => LoadProducts();
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadProducts(); };
            btnAdd.Click += OnAdd;
            btnEdit.Click += OnEdit;
            btnDelete.Click += OnDelete;

            topBar.Controls.Add(new Label { Text = "Search:", AutoSize = true, Padding = new Padding(0, 5, 4, 0) });
            topBar.Controls.Add(txtSearch);
            topBar.Controls.Add(btnSearch);
            topBar.Controls.Add(chkLowStock);
            topBar.Controls.Add(btnAdd);
            topBar.Controls.Add(btnEdit);
            topBar.Controls.Add(btnDelete);

            productGrid = MainForm.CreateStyledGrid();
            productGrid.Dock = DockStyle.Fill;
            productGrid.CellFormatting += ProductGrid_CellFormatting;
            productGrid.SelectionChanged += (s, e) => OnProductSelected();

            logGrid = MainForm.CreateStyledGrid();
            logGrid.Dock = DockStyle.Bottom;
            logGrid.Height = 140;

            var adjustBar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(0, 8, 0, 0) };
            cmbReason.Items.AddRange(new object[] { "Restock", "Count correction", "Damaged", "Returned", "Expired" });
            cmbReason.SelectedIndex = 0;

            var btnApply = MakeButton("Apply adjustment", Color.FromArgb(0, 137, 123), 135);
            btnApply.Click += OnApplyAdjustment;

            adjustBar.Controls.Add(lblSelectedProduct);
            adjustBar.Controls.Add(numAdjust);
            adjustBar.Controls.Add(cmbReason);
            adjustBar.Controls.Add(btnApply);
            adjustBar.Controls.Add(new Label
            {
                Text = "Use positive numbers to add stock, negative to remove.",
                AutoSize = true,
                Padding = new Padding(10, 6, 0, 0),
                ForeColor = Color.DimGray
            });

            Controls.Add(productGrid);
            Controls.Add(topBar);
            Controls.Add(logGrid);
            Controls.Add(adjustBar);

            LoadProducts();
        }

        private static Button MakeButton(string text, Color bg, int width = 95)
        {
            var btn = new Button
            {
                Text = text,
                Width = width,
                Height = 28,
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(6, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadProducts()
        {
            try
            {
                List<Product> rows = service.Search(txtSearch.Text, chkLowStock.Checked);
                productGrid.DataSource = rows;

                HideColumn(productGrid, "ProductId");
                HideColumn(productGrid, "CategoryId");
                HideColumn(productGrid, "IsActive");
                HideColumn(productGrid, "Cost");
                HideColumn(productGrid, "Barcode");

                SetHeader(productGrid, "Sku", "SKU", 100);
                SetHeader(productGrid, "Name", "Product", 0, fill: true);
                SetHeader(productGrid, "CategoryName", "Category", 130);
                SetHeader(productGrid, "Price", "Price", 90);
                SetHeader(productGrid, "StockQty", "In stock", 90);
                SetHeader(productGrid, "ReorderLevel", "Reorder level", 110);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProductGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var item = productGrid.Rows[e.RowIndex].DataBoundItem as Product;
            if (item != null && item.StockQty <= item.ReorderLevel)
            {
                productGrid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(253, 236, 234);
            }
        }

        private void OnProductSelected()
        {
            if (productGrid.CurrentRow == null)
            {
                selectedProduct = null;
                lblSelectedProduct.Text = "Select a product";
                logGrid.DataSource = null;
                return;
            }

            selectedProduct = productGrid.CurrentRow.DataBoundItem as Product;
            if (selectedProduct == null) return;

            lblSelectedProduct.Text = selectedProduct.Name + "  (stock " + selectedProduct.StockQty + ")";
            logGrid.DataSource = service.GetLogs(selectedProduct.ProductId);
            HideColumn(logGrid, "LogId");
            SetHeader(logGrid, "CreatedAt", "When", 160);
            SetHeader(logGrid, "ChangeQty", "Change", 80);
            SetHeader(logGrid, "Reason", "Reason", 0, fill: true);
            SetHeader(logGrid, "Username", "By", 110);
        }

        private void OnAdd(object sender, EventArgs e)
        {
            using (var dlg = new ProductEditorForm(currentUser))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    LoadProducts();
            }
        }

        private void OnEdit(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Please select a product to edit.");
                return;
            }
            using (var dlg = new ProductEditorForm(currentUser, selectedProduct))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    LoadProducts();
            }
        }

        private void OnDelete(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }
            if (MessageBox.Show("Deactivate '" + selectedProduct.Name + "'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                service.Delete(selectedProduct.ProductId);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Delete failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnApplyAdjustment(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }
            try
            {
                service.AdjustStock(selectedProduct.ProductId, (int)numAdjust.Value, cmbReason.Text, currentUser.UserId);
                numAdjust.Value = 0;
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Stock Adjustment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static void HideColumn(DataGridView grid, string name)
        {
            if (grid.Columns[name] != null) grid.Columns[name].Visible = false;
        }

        private static void SetHeader(DataGridView grid, string col, string title, int width, bool fill = false)
        {
            if (grid.Columns[col] == null) return;
            grid.Columns[col].HeaderText = title;
            if (fill)
                grid.Columns[col].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            else if (width > 0)
                grid.Columns[col].Width = width;
        }
    }
}
