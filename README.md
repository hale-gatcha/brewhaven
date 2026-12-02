# Brew Haven Coffee Shop (Walk-In)

A multi-tenant coffee shop system: one SQL Server database per shop, a **MasterCRM** database that lists the shops,
a WinForms desktop app and a Web API, built as a layered (clean) solution.

## Solution structure

```
BrewHaven.sln
├── BrewHaven.Domain          Entities (one class per table) and models / business rules. No database or UI code.
│   ├── Entities/             AppUser, Branch, Customer, Feedback, MenuItem, Order, OrderItem, Payment, Promotion, Reward,
│   │                         RewardRedemption, InventoryItem, StockMovement, Subscription, CustomerPreference, Role, Tenant
│   ├── Models/               DTOs: UserAccount, OrderDraft, OrderInfo, PaymentRequest, ConcernFilter, ConcernDetails, ...
│   └── Rules/                Validation, OrderRules (points, promo discount, codes)
├── BrewHaven.Infrastructure  SQL Server access (ADO.NET, parameterized queries)
│   ├── Data/                 DbHelper (multi-tenant connections, schema upgrade), data exceptions
│   ├── Repositories/         One repository per module (Branch, Customer, Feedback, Inventory, Order, Promotion, Report,
│   │                         Reward, Subscription, Tenant, User, MenuItem). Role rules are enforced here.
│   └── Security/             PasswordHasher (PBKDF2), Session (signed-in user)
├── BrewHaven.WinForms        Desktop app (designer forms)
│   ├── Assets/               logo, Poppins fonts
│   ├── Controls/             RoundedButton, CardPanel, InputPanel, ThemedComboBox, ReadOnlyTextBox, NavButton, PillLabel, ...
│   ├── Forms/<Module>/       Auth, Main, Branches, Customers, Feedback, Inventory, ManageUsers, Orders, Promotions,
│   │                         Reports, Rewards, Subscriptions. Each form = X.cs + X.Designer.cs + X.resx
│   ├── Printing/             GridReport (CSV / print), ReceiptPrinter
│   ├── Services/             One service per module: what the forms call (forms never run SQL)
│   ├── Theme/                Palette (Ui), FontHelper, GridStyler, DialogHelper
│   ├── App.example.config    Copy to App.config (git-ignored) and fill in the MasterCRM login
│   └── Program.cs
├── BrewHaven.Api             ASP.NET Core Web API (read-only) over the same Domain + Infrastructure, with Swagger
└── Database/                 BrewHaven_Schema.sql, Migrations/*.sql (run in order), Migrations/MasterCRM/
```

Layers only depend inwards: **WinForms / Api → Infrastructure → Domain**.

## Running the desktop app

1. Install **Visual Studio 2022 (17.12+) or 2026** with the **.NET desktop development** workload (or the .NET 9 SDK).
2. Copy `BrewHaven.WinForms/App.example.config` to `BrewHaven.WinForms/App.config` and fill in the MasterCRM server, login and password.
3. Open `BrewHaven.sln`, set **BrewHaven.WinForms** as the startup project, press **F5**.
   From the command line: `dotnet run --project BrewHaven.WinForms`.
4. On the login screen pick a **Shop**, then sign in.

Sample accounts (Tenant A): `superadmin` / `SuperAdmin@2026`, `admin.garcia` / `Admin@2026`, `manager.lanang` / `Manager@2026`,
`staff.santos` / `Staff@2026`. Tenant B and C have `superadmin` only.

The forms open in the Visual Studio designer (drag and drop). Fonts in the designer show as Segoe UI; the app switches them to
Poppins at run time.

## Running the API

1. Copy `BrewHaven.Api/appsettings.Development.example.json` to `appsettings.Development.json` (git-ignored) and fill in the MasterCRM login.
2. `dotnet run --project BrewHaven.Api` and open http://localhost:5080/swagger.
3. Call `GET /api/tenants`, then send the shop code in the **X-Tenant** header (e.g. `TENANTA`) on every other request:
   branches, menu-items, customers, promotions, orders/{id}, reports/{type}, reports/sales-by-period.

## Multi-tenant databases

| Database | Contents |
|---|---|
| MasterCRM | `dbo.Tenants`: shop code, name, server, database name and login of each tenant database (`Database/Migrations/MasterCRM/001_CreateTenants.sql`) |
| Tenant databases | The Brew Haven schema (`Database/BrewHaven_Schema.sql` + `Database/Migrations/` in order), one copy per shop |

The app also adds any missing columns at login (`DbHelper.EnsureSchema`).

**Adding a shop:** create a database, restore a Brew Haven `.bak` (or run the schema scripts) into it, then add a row to
`dbo.Tenants` in MasterCRM.
