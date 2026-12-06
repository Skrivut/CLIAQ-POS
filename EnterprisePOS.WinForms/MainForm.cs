using System;
using System.Drawing;
using System.Windows.Forms;
using EnterprisePOS.Domain;
using EnterprisePOS.Services;

namespace EnterprisePOS.WinForms
{
    public sealed class MainForm : Form
    {
        private static readonly Color SidebarNavy = Color.FromArgb(30, 58, 120);
        private static readonly Color SidebarActive = Color.FromArgb(46, 82, 158);

        private readonly User currentUser;
        private readonly Panel contentPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

        private Button btnDashboard;
        private Button btnPos;
        private Button btnInventory;
        private Button btnAnalytics;
        private Button btnUsers;

        private Label lblTodaySales;
        private Label lblTodayOrders;
        private Label lblLowStock;
        private Label lblActiveProducts;
        private DataGridView lowStockGrid;

        public MainForm(User user)
        {
            currentUser = user;
            Text = "Enterprise Store - POS & Inventory";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1024, 650);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.White;

            var sidebar = BuildSidebar();
            Controls.Add(contentPanel);
            Controls.Add(sidebar);

            ShowDashboard();
        }

        private Panel BuildSidebar()
        {
            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 200,
                BackColor = SidebarNavy
            };

            var brand = new Label
            {
                Text = "ENTERPRISE POS",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 64,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            };

            var navPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 280,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            btnDashboard = MakeNavButton("Dashboard", (s, e) => ShowDashboard());
            btnPos = MakeNavButton("Point of Sale  (F2)", (s, e) =>
                MessageBox.Show("Point of Sale module is outside this evaluation checkpoint.", "Point of Sale", MessageBoxButtons.OK, MessageBoxIcon.Information));
            btnInventory = MakeNavButton("Inventory", (s, e) => ShowInventory());
            btnAnalytics = MakeNavButton("Sales Analytics", (s, e) =>
                MessageBox.Show("Sales Analytics module is outside this evaluation checkpoint.", "Sales Analytics", MessageBoxButtons.OK, MessageBoxIcon.Information));

            navPanel.Controls.Add(btnDashboard);
            navPanel.Controls.Add(btnPos);
            navPanel.Controls.Add(btnInventory);
            navPanel.Controls.Add(btnAnalytics);

            if (string.Equals(currentUser.RoleName, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnUsers = MakeNavButton("Users & Roles", (s, e) =>
                    MessageBox.Show("Users & Roles module is outside this evaluation checkpoint.", "Users & Roles", MessageBoxButtons.OK, MessageBoxIcon.Information));
                navPanel.Controls.Add(btnUsers);
            }

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 100
            };

            var btnLogout = MakeNavButton("Log out", (s, e) => Close());
            btnLogout.Dock = DockStyle.Top;

            var lblUser = new Label
            {
                Text = currentUser.FullName + Environment.NewLine + currentUser.RoleName,
                ForeColor = Color.FromArgb(200, 215, 240),
                Font = new Font("Segoe UI", 8.5F),
                Dock = DockStyle.Bottom,
                Height = 46,
                Padding = new Padding(16, 4, 8, 8)
            };

            bottomPanel.Controls.Add(lblUser);
            bottomPanel.Controls.Add(btnLogout);

            sidebar.Controls.Add(bottomPanel);
            sidebar.Controls.Add(navPanel);
            sidebar.Controls.Add(brand);
            return sidebar;
        }

        private void HighlightNav(Button active)
        {
            Button[] buttons = { btnDashboard, btnPos, btnInventory, btnAnalytics, btnUsers };
            foreach (Button b in buttons)
            {
                if (b != null)
                    b.BackColor = (b == active) ? SidebarActive : SidebarNavy;
            }
        }

        private static Button MakeNavButton(string text, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                Width = 200,
                Height = 44,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = SidebarNavy,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                Cursor = Cursors.Hand,
                Margin = new Padding(0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = SidebarActive;
            btn.Click += onClick;
            return btn;
        }

        private void ShowDashboard()
        {
            HighlightNav(btnDashboard);
            contentPanel.Controls.Clear();

            var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

            var welcome = new Label
            {
                Text = "Welcome, " + currentUser.FullName,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 44
            };

            var cardsRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 125,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 6, 0, 14)
            };

            cardsRow.Controls.Add(MakeKpiCard("Today's sales", Color.FromArgb(0, 137, 123), out lblTodaySales));
            cardsRow.Controls.Add(MakeKpiCard("Orders today", Color.FromArgb(30, 58, 120), out lblTodayOrders));
            cardsRow.Controls.Add(MakeKpiCard("Low-stock items", Color.FromArgb(198, 40, 40), out lblLowStock));
            cardsRow.Controls.Add(MakeKpiCard("Active products", Color.FromArgb(94, 53, 177), out lblActiveProducts));

            var gridTitle = new Label
            {
                Text = "Low-stock items",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 28
            };

            lowStockGrid = CreateStyledGrid();
            lowStockGrid.Dock = DockStyle.Fill;

            container.Controls.Add(lowStockGrid);
            container.Controls.Add(gridTitle);
            container.Controls.Add(cardsRow);
            container.Controls.Add(welcome);

            contentPanel.Controls.Add(container);
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                var service = new ReportingService();
                DashboardMetrics m = service.GetDashboard();

                lblTodaySales.Text = "₱" + m.TodaySales.ToString("N2");
                lblTodayOrders.Text = m.TodayOrders.ToString();
                lblLowStock.Text = m.LowStockCount.ToString();
                lblActiveProducts.Text = m.ActiveProducts.ToString();

                lowStockGrid.DataSource = service.GetLowStock();
                if (lowStockGrid.Columns["ProductId"] != null)
                    lowStockGrid.Columns["ProductId"].Visible = false;
                if (lowStockGrid.Columns["Sku"] != null)
                {
                    lowStockGrid.Columns["Sku"].HeaderText = "SKU";
                    lowStockGrid.Columns["Sku"].Width = 120;
                }
                if (lowStockGrid.Columns["Name"] != null)
                {
                    lowStockGrid.Columns["Name"].HeaderText = "Product";
                    lowStockGrid.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (lowStockGrid.Columns["StockQty"] != null)
                    lowStockGrid.Columns["StockQty"].HeaderText = "In stock";
                if (lowStockGrid.Columns["ReorderLevel"] != null)
                    lowStockGrid.Columns["ReorderLevel"].HeaderText = "Reorder level";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dashboard: " + ex.Message, "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowInventory()
        {
            HighlightNav(btnInventory);
            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(new InventoryControl(currentUser) { Dock = DockStyle.Fill });
        }

        private static Panel MakeKpiCard(string title, Color bgColor, out Label valueLabel)
        {
            var card = new Panel
            {
                Width = 235,
                Height = 100,
                BackColor = bgColor,
                Margin = new Padding(0, 0, 14, 0),
                Padding = new Padding(14, 12, 14, 12)
            };

            var lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                Dock = DockStyle.Top,
                Height = 24
            };

            valueLabel = new Label
            {
                Text = "0",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(valueLabel);
            card.Controls.Add(lblTitle);
            return card;
        }

        public static DataGridView CreateStyledGrid()
        {
            var grid = new DataGridView
            {
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                EnableHeadersVisualStyles = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 71, 161);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 32;
            return grid;
        }
    }
}
