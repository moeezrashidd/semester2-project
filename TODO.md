# TODO - MySQL schema updates

## Step 1: Dashboard.cs
- Replace `monthly_summary` usage with a SUM over `UsageLogs.UnitsConsumed` for the current month.
- Join `UsageLogs -> appliances -> Houses` and filter by `Houses.User_idUser = _userId`.
- Replace appliance count query with join `appliances -> Houses` filtered by logged-in user.
- Update chart query to use schema column names: `a.Name` and `SUM(ul.UnitsConsumed)`.

## Step 2: ApplianceForm.cs
- Update LoadAppliances() SELECT to use schema columns and join `appliances -> Houses` filtered by logged-in user.
- Default selected house by picking the first house for the user (`ORDER BY idHouses LIMIT 1`).
- Update CRUD:
  - INSERT into `appliances` using `Houses_idHouses`, `Name`, `Quantity` (default 1), `PowerWatts`, and resolve `applianceCategories_idapplianceCategories` from `txtType`.
  - UPDATE by `idappliances` + `Houses_idHouses` and update `Name`, `Quantity`, `PowerWatts`, and `applianceCategories_idapplianceCategories`.
  - DELETE by `idappliances` + `Houses_idHouses` (no `is_active` in provided schema).
- Update dgv column mappings to reflect aliases used in SELECT.

## Step 3: Build & Test
- Rebuild the solution.
- Run app: verify Dashboard cards, appliance count, chart, and ApplianceForm CRUD.

