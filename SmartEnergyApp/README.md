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

---

## ⏰ Scheduler Logging System Settings

The application features a fully automated background scheduling service (`UsageSchedulerService`) that handles periodic logging and billing recalculations. This removes the need for manual logging and allows real-time tariff updates.

### How it Works:
1. **Per-Appliance Scheduling (Custom Time Intervals):**
   - Each appliance can be configured individually via the **Appliances** management screen.
   - When creating or editing an appliance, check **"Use Scheduler Log"** and input the desired interval in **Interval (min)**.
   - Every minute, the background scheduler loops through all active, scheduler-enabled appliances.
   - If the configured number of minutes has passed since its last run, the app:
     - Calculates energy consumed: `(PowerRatingWatts * (IntervalMinutes / 60)) / 1000 = kWh`.
     - Logs the consumption into `daily_logs` automatically.
     - Automatically updates the monthly estimated consumption and bill totals on the Dashboard.

2. **Daily Reports Logging (23:59 PM):**
   - A daily timer is scheduled to trigger at 23:59 PM local time.
   - It aggregates all the logged energy from that day, processes house tariff slabs, and posts final daily statistics so users have historical reports.

3. **Dashboard Real-Time Integration:**
   - The **Dashboard** aggregates usage from both **Manual Usage Logs** (logged using "Log Usage" form) and **Scheduler Logs** (logged using automatic timers).
   - If there is no data on a fresh login/re-login, the dashboard shows a clean "No usage data available" message. As soon as a scheduler ticks or manual entry is saved, it updates instantly.
