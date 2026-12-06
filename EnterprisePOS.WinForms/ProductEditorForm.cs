using System;
using System.Globalization;
using System.Windows.Forms;
using EnterprisePOS.Domain;
using EnterprisePOS.Services;

namespace EnterprisePOS.WinForms
{
    public sealed class ProductEditorForm : Form
    {
        private readonly InventoryService service = new InventoryService();
        private readonly User currentUser;
        private readonly Product editingProduct;

        private readonly TextBox txtSku = new TextBox();
        private readonly TextBox txtBarcode = new TextBox();
        private readonly TextBox txtName = new TextBox();
        private readonly ComboBox cmbCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox txtPrice = new TextBox();
        private readonly TextBox txtCost = new TextBox();
        private readonly TextBox txtStock = new TextBox();
        private readonly TextBox txtReorder = new TextBox();

        public ProductEditorForm(User user, Product productToEdit = null)
        {
            currentUser = user;
            editingProduct = productToEdit;

            Text = productToEdit == null ? "Add Product" : "Edit Product";
            Width = 460;
            Height = 400;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Font;

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18),
                ColumnCount = 2,
                RowCount = 9
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            cmbCategory.DataSource = service.GetCategories();
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "CategoryId";

            AddRow(table, "SKU *", txtSku, 0);
            AddRow(table, "Barcode", txtBarcode, 1);
            AddRow(table, "Product Name *", txtName, 2);
            AddRow(table, "Category *", cmbCategory, 3);
            AddRow(table, "Selling Price *", txtPrice, 4);
            AddRow(table, "Cost Price *", txtCost, 5);
            AddRow(table, "Initial Stock *", txtStock, 6);
            AddRow(table, "Reorder Level *", txtReorder, 7);

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            var btnSave = new Button { Text = "Save", Width = 90, Height = 30 };
            var btnCancel = new Button { Text = "Cancel", Width = 90, Height = 30, DialogResult = DialogResult.Cancel };
            btnSave.Click += OnSave;
            btnPanel.Controls.Add(btnSave);
            btnPanel.Controls.Add(btnCancel);
            table.Controls.Add(btnPanel, 1, 8);

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            Controls.Add(table);

            if (editingProduct != null)
            {
                txtSku.Text = editingProduct.Sku;
                txtBarcode.Text = editingProduct.Barcode ?? "";
                txtName.Text = editingProduct.Name;
                cmbCategory.SelectedValue = editingProduct.CategoryId;
                txtPrice.Text = editingProduct.Price.ToString("0.00", CultureInfo.InvariantCulture);
                txtCost.Text = editingProduct.Cost.ToString("0.00", CultureInfo.InvariantCulture);
                txtStock.Text = editingProduct.StockQty.ToString(CultureInfo.InvariantCulture);
                txtStock.Enabled = false;
                txtReorder.Text = editingProduct.ReorderLevel.ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                txtStock.Text = "0";
                txtReorder.Text = "5";
            }
        }

        private static void AddRow(TableLayoutPanel table, string label, Control control, int row)
        {
            table.Controls.Add(new Label { Text = label, AutoSize = true, Padding = new Padding(0, 5, 0, 5) }, 0, row);
            control.Dock = DockStyle.Top;
            table.Controls.Add(control, 1, row);
        }

        private void OnSave(object sender, EventArgs e)
        {
            try
            {
                decimal price, cost;
                int stock, reorder;

                if (!decimal.TryParse(txtPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out price))
                    throw new InvalidOperationException("Enter a valid Selling Price.");
                if (!decimal.TryParse(txtCost.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out cost))
                    throw new InvalidOperationException("Enter a valid Cost Price.");
                if (!int.TryParse(txtStock.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out stock))
                    throw new InvalidOperationException("Enter a valid Stock quantity.");
                if (!int.TryParse(txtReorder.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out reorder))
                    throw new InvalidOperationException("Enter a valid Reorder Level.");

                var product = new Product
                {
                    ProductId = editingProduct == null ? 0 : editingProduct.ProductId,
                    Sku = txtSku.Text.Trim(),
                    Barcode = txtBarcode.Text.Trim(),
                    Name = txtName.Text.Trim(),
                    CategoryId = (int)cmbCategory.SelectedValue,
                    Price = price,
                    Cost = cost,
                    StockQty = stock,
                    ReorderLevel = reorder,
                    IsActive = true
                };

                service.Save(product, currentUser.UserId);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Product Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
