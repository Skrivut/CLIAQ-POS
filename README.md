# CLIAQ-POS

Enterprise POS & Inventory Management System built with C#, Windows Forms (.NET Framework 4.8), and SQL Server.

## Project Structure

- `Database/01_CreateDatabase.sql` — SQL Server schema (`aquino`), stored procedures, and seed data
- `EnterprisePOS.Domain` — Domain entities and enums (`User`, `Product`, `Category`, `DashboardMetrics`, `InventoryLogEntry`)
- `EnterprisePOS.Data` — SQL Server connection helper, SHA-256 password verification, and repositories
- `EnterprisePOS.Services` — Authentication, inventory, and reporting business services
- `EnterprisePOS.WinForms` — Windows Forms desktop UI (`LoginForm`, `MainForm`, `InventoryControl`, `ProductEditorForm`)

## Setup & Run

### 1. Database Setup (SSMS)
1. Open SQL Server Management Studio and connect to `.\SQLEXPRESS`.
2. Open `Database/01_CreateDatabase.sql` and execute the script to create the `aquino` database.

### 2. Connection String
Check `EnterprisePOS.WinForms/App.config` and verify `Data Source` matches your SQL Server instance (`.\SQLEXPRESS`) and `Initial Catalog=aquino`.

### 3. Build & Run (Visual Studio)
1. Open `CLIAQ-POS.sln` in Visual Studio.
2. Set `EnterprisePOS.WinForms` as the Startup Project.
3. Press **F5** to build and run.

### Default Accounts
- **Admin:** `admin` / `Admin@123`
- **Manager:** `manager` / `Manager@123`
- **Cashier:** `cashier` / `Cashier@123`
