# SmartEnergyApp ⚡

SmartEnergyApp is a robust, desktop-based energy management application built with **C# WinForms** (.NET Framework 4.7.2) and backed by **MySQL 8.0**. It empowers users to monitor their power consumption across various appliances, log their daily usage dynamically, and accurately estimate their monthly utility bills using progressive tariff calculations.

## 🚀 Key Features
- **Secure Authentication:** Complete Login and Registration modules with input validation and database duplicate handling.
- **Dynamic Dashboard:** Real-time metrics including Total Units Consumed, Estimated Bills, and Appliance Counts.
- **Visual Analytics:** Integrated WinForms `Chart` control displaying real-time pie charts of appliance-wise energy usage.
- **Appliance Management (CRUD):** Add, Update, and Soft-Delete appliances securely using parameterized SQL queries.
- **Usage Logging:** Log specific appliance active hours with mathematical conversions `(Wattage * Hours) / 1000 = kWh`.
- **Progressive Tariff System:** A built-in C# algorithmic calculator that dynamically determines the user's estimated bill based on predefined, tiered consumption brackets.
- **Monthly Reporting Engine:** Generate granular monthly summaries and natively export the data directly to `.csv` format.

## 💻 Technology Stack
- **Frontend Framework:** C# Windows Forms (.NET Framework 4.7.2)
- **Backend Database:** MySQL Server (v8.0+)
- **Data Access Layer:** ADO.NET (`MySql.Data` v8.0.33 via NuGet)
- **IDE:** Visual Studio 2022
- **Data Visualization:** `System.Windows.Forms.DataVisualization.Charting`

## ⚙️ Installation & Setup

### 1. Database Configuration (MySQL)
1. Ensure **MySQL Server 8.0** is installed and running on your local machine (`localhost`).
2. Open MySQL Workbench or your preferred database client.
3. Locate the `smart_energy_db.sql` file in the project directory.
4. Execute the SQL script. This will:
   - Create the `smart_energy_db` database.
   - Generate all 6 tables (`users`, `appliances`, `usage_logs`, `monthly_summary`, `tariff_slabs`, `deleted_logs_history`).
   - Scaffold the 3 complex triggers (`before_usage_insert`, `after_usage_insert`, `after_usage_delete`).
   - Insert necessary seed data.

### 2. Application Setup (Visual Studio 2022)
1. Clone the repository or download the source code:
   ```bash
   git clone <YOUR_GITHUB_REPO_URL>
   ```
2. Open `SmartEnergyApp.sln` using Visual Studio 2022.
3. In the Solution Explorer, verify that the `MySql.Data` NuGet package is successfully restored. If not, right-click the project -> **Manage NuGet Packages** -> Install `MySql.Data` version `8.0.33`.
4. Open `DataAccess/DBHelper.cs` and verify your MySQL connection string. Update the `Uid` and `Pwd` if your local MySQL credentials differ from `root` / `root`:
   ```csharp
   "Server=localhost;Database=smart_energy_db;Uid=root;Pwd=root;"
   ```
5. Press `F5` to build and run the application.

## 🔗 GitHub Repository
This project is version-controlled and hosted on GitHub. You can view the full source code and commit history at:
**[GitHub Repository Link](<YOUR_GITHUB_REPO_URL>)**

*(Replace `<YOUR_GITHUB_REPO_URL>` with your actual repository URL)*
