# SmartMed Pharmacy — Project Plan & Build Guide

Coursework: CS6004ES Individual Coursework (30% of module mark) · Deadline: 11:59pm, Wednesday 30 June 2026

---

## 0. Read this first — using this guide responsibly

Two things from the brief are worth naming before we start, because they change how you should use everything below.

First, the cover sheet states that submitting a complete AI-generated assignment as your own work is treated as **contract cheating**, the same category as paying someone else to do it, with penalties up to expulsion. I don't know your university's specific stance on AI-assisted coding tools, and that's a question for your module leader, not me. What I *can* do is structure this guide so you're actually learning the system as it gets built rather than receiving a black box — that protects you twice over: it keeps you on the right side of the academic integrity policy, and it's the only way you'll be able to write an honest reflective essay or defend your work if asked.

Second — practically — the reflective essay explicitly requires you to: state which classes are your own work versus adapted from elsewhere, describe each class's properties and methods in detail, explain the search algorithms used, and reflect on *your own* experience and the *specific* problems *you* hit and solved. None of that is writable after the fact if you didn't engage with the build. So treat each phase below as a real working session: read what Claude Code produces, ask it "explain what this class does and why," ask "why did you structure it this way," and keep a running note of anything that confused you or any error you had to fix. That note becomes the backbone of your essay.

With that said — let's build this properly.

---

## 1. Delivery plan — you have 12 days

Today is Thursday 18 June 2026. The deadline is 11:59pm Tuesday 30 June 2026. That's tight but workable if you treat this like a sprint with a fixed scope and don't let polish creep into the early days. The schedule below assumes roughly 2–4 hours of focused work per day. If you fall behind, cut from the bottom of this list first (the "Additional Features" in Phase 10) — they're not in the formal marking table, the core 11 implementation tasks are.

| Day | Date | Focus |
|---|---|---|
| 1 | Thu 18 Jun | Install tools (Section 9), scaffold the project, confirm it builds and runs (Phase 1) |
| 2 | Fri 19 Jun | Domain models, enums, interfaces (Phase 2) |
| 3 | Sat 20 Jun | Data access layer + database (Phase 3) |
| 4 | Sun 21 Jun | Login, registration, role-based navigation shell (Phase 4) |
| 5 | Mon 22 Jun | Super Admin module (Phase 5) |
| 6 | Tue 23 Jun | Admin: Manage Medicine Details (Phase 6) — highest-weighted task, give it the most care |
| 7 | Wed 24 Jun | Admin: Manage Customers + Manage Orders (Phase 6 cont.) |
| 8 | Thu 25 Jun | Admin: Reports + Dashboard (Phase 7) |
| 9 | Fri 26 Jun | Customer: Search Medicines + Place Orders (Phase 8) |
| 10 | Sat 27 Jun | Customer: Track Orders + Profile, then Additional Features if time allows (Phases 9–10) |
| 11 | Sun 28 Jun | Validation/exception-handling pass, full manual test, bug fixing, UI polish (Phase 11) |
| 12 | Mon 29 Jun | Write the reflective essay, package the project, final proofread (Phase 12) |
| — | Tue 30 Jun | Buffer day. Submit early in the day — don't wait for 11:59pm. |

---

## 2. What we're building

SmartMed Pharmacy is a Windows desktop application (WinForms) for a pharmacy chain. The brief asks for two user types — Admin and Customer. You asked to add a third: **Super Admin**, sitting above Admin with the power to create and manage other Admin accounts. This is allowed under the brief's note that you may add extra features "if you wish" — just be explicit in your reflective essay that this third role is your own design extension beyond the base spec; documentation marks reward you for explaining decisions like this clearly.

Three roles, summarised:

**Super Admin** — everything an Admin can do, plus creating/deactivating Admin accounts and configuring system-wide settings (e.g. the expiry-warning threshold).

**Admin** — manage medicine inventory, manage customer records, manage orders and their status, generate reports, view a dashboard.

**Customer** — register and log in, search medicines, place orders, track order status, manage their own profile.

---

## 3. Requirements traceability

Mapping every line of the brief's marking table to the module that satisfies it, so you can see exactly where marks come from and prioritise accordingly. Weight is the brief's own weighting (higher weight = more marks riding on that task).

| Marking item | Weight | Where it's built |
|---|---|---|
| UI Design | 2 | Across all forms — Section 11 Phase 4 onward |
| Customer & Admin Login | 2 | Phase 4 |
| Customer Registration | 2 | Phase 4 |
| Admin: Manage Medicine Details | 3 | Phase 6 |
| Admin: Manage Customer Details | 2 | Phase 6 |
| Admin: Manage Orders | 3 | Phase 6 |
| Customer: Search Medicines | 3 | Phase 8 |
| Customer: Place Orders | 2 | Phase 8 |
| Customer: Track Orders | 2 | Phase 9 |
| Admin: Generate Reports | 2 | Phase 7 |
| Admin Dashboard | 2 | Phase 7 |

The three weight-3 items — Manage Medicine, Manage Orders, Search Medicines — carry the most marks per item. They get dedicated, unhurried days in the schedule above; don't rush them to get to the "additional features," which aren't in this table at all.

Documentation marks (50 points) map directly onto Sections 5–7 of this guide plus Section 13 (how to write the essay) — the architecture, class descriptions, and search algorithm explanation you need are already drafted here; you'll personalise them once you've actually built the thing.

---

## 4. Technology decisions and why

**Language & runtime: C# on .NET 10 (LTS), WinForms.** The brief says "Visual Studio 2015 or higher" — modern .NET is explicitly covered by "or higher," and current .NET (10, released Nov 2025) is what any up-to-date marker will have installed. It also matters for how we work: .NET's `dotnet` command-line tooling means Claude Code can build and run the project from the terminal without needing a GUI, which is exactly the workflow this guide uses.

**IDE: Visual Studio Community 2026** (free) for the times you want to visually drag-and-drop a form's layout using the WinForms Designer — something no terminal tool does well. Visual Studio 2022 works identically if you already have it. Claude Code itself runs in a terminal (or as a VS Code extension, if you'd rather work there) independent of which IDE you keep open for visual form editing.

**Important — Windows is required.** WinForms only runs on Windows. If you're not on a Windows PC, you'll need a Windows VM (Parallels/VMware on Mac, or a free-tier Windows VM on Azure) before continuing — the rest of this guide assumes Windows 10/11.

**Database: SQLite**, via the `Microsoft.Data.Sqlite` NuGet package. The brief allows "SQL Server or XML/JSON files for simplicity" — SQLite is the practical middle ground: a genuine relational local database (so your "data storage" and "software design" marks reflect real database work, not flat files), but it's a single embedded file with no server to install or configure, which matters a lot given your timeline.

**Password handling:** SHA-256 hashing of passwords before storage. This is not bank-grade security (a real product would use bcrypt/PBKDF2 with salting), and it's worth saying exactly that in your reflective essay as a deliberate, scoped-down decision — examiners like seeing that you know the limitation rather than assuming you didn't think about it.

**Architecture: one WinForms project, organised into folders** (`Models/`, `Data/`, `Services/`, `Forms/`, `Common/`) rather than splitting into multiple class library projects. A multi-project solution is "more enterprise," but for a 12-day solo build it adds project-reference management overhead for no marking benefit — the brief asks about classes and OOP design, not solution topology. The folder structure still cleanly separates concerns and reads well in the architecture diagram you'll put in your essay.

---

## 5. Object-oriented design

This is the heart of your "software architecture" and "classes' properties and methods" documentation marks, so it's worth understanding properly rather than skimming.

### Inheritance hierarchy

`Person` is an abstract base class holding what every user has in common — identity, contact details, credentials. Two branches come off it: `Customer` (a person who buys things) and `StaffMember` (a person who works at the pharmacy, also abstract, since "generic staff member" isn't a real login type). `Admin` extends `StaffMember`. `SuperAdmin` extends `Admin` — a super admin *is* an admin, with extra powers, so inheritance models that "is-a" relationship accurately and gives you a four-level chain (`Person → StaffMember → Admin → SuperAdmin`) that demonstrates real depth of OOP understanding.

| Class | Key properties | Key methods |
|---|---|---|
| `Person` (abstract) | Id, FullName, Email, Phone, PasswordHash, CreatedDate, IsActive | `VerifyPassword(password)`, abstract `GetRoleName()` |
| `Customer : Person` | Address | `PlaceOrder(order)`, `GetOrderHistory()`, `UpdateProfile(...)` |
| `StaffMember : Person` (abstract) | EmployeeId, HireDate | abstract `GetPermissions()` |
| `Admin : StaffMember` | — | `AddMedicine()`, `UpdateMedicine()`, `DeleteMedicine()`, `UpdateOrderStatus()`, `GenerateSalesReport()`, `GenerateStockReport()` |
| `SuperAdmin : Admin` | — | `CreateAdminAccount()`, `DeactivateAdminAccount()`, `ConfigureSystemSettings()` |

### Supporting entity classes

| Class | Key properties | Key methods |
|---|---|---|
| `Medicine` | Id, Name, CategoryId, Dosage, Price, StockQuantity, SupplierId, ExpiryDate, RequiresPrescription, ReorderLevel | `IsLowStock()`, `IsExpiringSoon(days)`, `GetDiscountedPrice(promotion)` |
| `Order` | Id, CustomerId, OrderDate, Status (enum), Items, TotalAmount, PrescriptionFilePath | `AddItem(item)`, `CalculateTotal()`, `UpdateStatus(newStatus)` |
| `OrderItem` | Id, OrderId, MedicineId, MedicineNameSnapshot, Quantity, UnitPrice, Subtotal | `CalculateSubtotal()` |
| `Promotion` | Id, MedicineId, CategoryId, DiscountPercent, StartDate, EndDate, IsActive | `IsValidNow()` |
| `Prescription` | Id, CustomerId, OrderItemId, FilePath, UploadedDate, Status (enum), VerifiedByAdminId | `Approve()`, `Reject()` |

`MedicineNameSnapshot` on `OrderItem` deliberately copies the medicine's name at the time of order — if a medicine is later renamed or deleted, historical orders still read correctly. That's a real-world data design point worth a sentence in your essay.

### Interfaces

Three interfaces give you the "interfaces where suitable" mark on top of the inheritance hierarchy, each backing a different kind of polymorphism:

`IAuthenticatable` — `bool Login(string email, string password)` — implemented by an `AuthService` that all three roles log in through.

`ISearchable<T>` — `LinearSearch(keyword)`, `BinarySearchSorted(...)` — implemented by `MedicineSearchService` (see Section 6).

`IReportGenerator` — `ReportResult Generate(DateTime from, DateTime to)` — implemented separately by `SalesReportGenerator` and `StockReportGenerator`, so the Reports form can hold a list of `IReportGenerator` and call `.Generate()` on whichever the user picked without caring which concrete class it is. This is a clean, small demonstration of polymorphism that's easy to explain in the essay.

---

## 6. Database schema

A single SQLite file, `smartmed.db`, created automatically the first time the app runs (no manual setup needed).

```sql
CREATE TABLE Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Role TEXT NOT NULL CHECK(Role IN ('SuperAdmin','Admin','Customer')),
    FullName TEXT NOT NULL,
    Email TEXT NOT NULL UNIQUE,
    Phone TEXT,
    PasswordHash TEXT NOT NULL,
    Address TEXT,
    EmployeeId TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1,
    CreatedDate TEXT NOT NULL
);

CREATE TABLE Categories (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE
);

CREATE TABLE Suppliers (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    ContactInfo TEXT
);

CREATE TABLE Medicines (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    CategoryId INTEGER REFERENCES Categories(Id),
    Dosage TEXT,
    Price REAL NOT NULL,
    StockQuantity INTEGER NOT NULL DEFAULT 0,
    SupplierId INTEGER REFERENCES Suppliers(Id),
    ExpiryDate TEXT,
    RequiresPrescription INTEGER NOT NULL DEFAULT 0,
    ReorderLevel INTEGER NOT NULL DEFAULT 10
);

CREATE TABLE Promotions (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    MedicineId INTEGER REFERENCES Medicines(Id),
    CategoryId INTEGER REFERENCES Categories(Id),
    DiscountPercent REAL NOT NULL,
    StartDate TEXT NOT NULL,
    EndDate TEXT NOT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE Orders (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CustomerId INTEGER NOT NULL REFERENCES Users(Id),
    OrderDate TEXT NOT NULL,
    Status TEXT NOT NULL DEFAULT 'Pending',
    TotalAmount REAL NOT NULL DEFAULT 0,
    PrescriptionFilePath TEXT
);

CREATE TABLE OrderItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId INTEGER NOT NULL REFERENCES Orders(Id),
    MedicineId INTEGER NOT NULL REFERENCES Medicines(Id),
    MedicineNameSnapshot TEXT NOT NULL,
    Quantity INTEGER NOT NULL,
    UnitPrice REAL NOT NULL,
    Subtotal REAL NOT NULL
);

CREATE TABLE Prescriptions (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CustomerId INTEGER NOT NULL REFERENCES Users(Id),
    OrderItemId INTEGER REFERENCES OrderItems(Id),
    FilePath TEXT NOT NULL,
    UploadedDate TEXT NOT NULL,
    Status TEXT NOT NULL DEFAULT 'Pending',
    VerifiedByAdminId INTEGER REFERENCES Users(Id)
);
```

`Users` holds all three roles in one table with a `Role` discriminator column — simpler than three separate tables, and the nullable `Address`/`EmployeeId` columns just go unused depending on role. On first run, the app seeds one Super Admin account (`superadmin@smartmed.com` / `Admin@123` — change this after your first login), a few categories and suppliers, and some sample medicines so you have data to test against immediately.

---

## 7. Search algorithm design

The brief specifically wants you to implement and explain real search algorithms, not just call a database query — this lives in a dedicated `MedicineSearchService` class implementing `ISearchable<Medicine>`.

**Linear search** for searching medicines by name or category — a plain loop comparing each medicine's name (case-insensitive, partial match) against the search term. This is the baseline: O(n), works on unsorted data, easy to explain.

**Range filtering** for price-range search — another linear pass, keeping items where `MinPrice <= Price <= MaxPrice`.

**Binary search** as the brief's suggested "more efficient" option — sort the medicine list by name first (a prerequisite binary search needs), then search by repeatedly halving the search space:

```csharp
public int BinarySearchByName(List<Medicine> sortedMedicines, string targetName)
{
    int low = 0, high = sortedMedicines.Count - 1;
    while (low <= high)
    {
        int mid = (low + high) / 2;
        int comparison = string.Compare(sortedMedicines[mid].Name, targetName, StringComparison.OrdinalIgnoreCase);
        if (comparison == 0) return mid;
        if (comparison < 0) low = mid + 1;
        else high = mid - 1;
    }
    return -1; // not found
}
```

Worth a paragraph in your essay: linear search is O(n) but works on any unsorted list and handles partial/substring matches (useful for "type to search" boxes); binary search is O(log n) but requires the data to be sorted first and only finds exact matches. That's exactly why the search form uses linear search for the live "type to filter" box, and offers binary search as a separate "exact lookup" option once the list is sorted by name.

---

## 8. Project folder structure

```
SmartMedPharmacy/
├── SmartMedPharmacy.sln
├── CLAUDE.md
└── SmartMedPharmacy/
    ├── SmartMedPharmacy.csproj
    ├── Program.cs
    ├── Models/          (Person, Customer, Admin, SuperAdmin, Medicine, Order, OrderItem, Promotion, Prescription, enums)
    ├── Data/             (SqliteConnectionFactory, DbInitializer, UserRepository, MedicineRepository, OrderRepository, ...)
    ├── Services/         (AuthService, MedicineService, OrderService, MedicineSearchService, SalesReportGenerator, StockReportGenerator, NotificationService, PromotionService)
    ├── Forms/            (LoginForm, RegisterForm, MainShellForm, SuperAdmin/, Admin/, Customer/)
    ├── Common/           (validation helpers, custom exceptions)
    └── smartmed.db        (created automatically on first run)
```

---

## 9. Install everything you need (starting from zero)

Run these in order. Each has a way to check it worked before moving on.

**1. Confirm you're on Windows 10 or 11.** Open Settings → System → About and check. (If you're on Mac/Linux, set up a Windows VM first — e.g. Parallels or VMware on Mac, or a free-tier Windows VM on Azure — then continue inside that VM.)

**2. Install the .NET 10 SDK.** Go to `dotnet.microsoft.com/download/dotnet/10.0` and download the SDK (not just the runtime) for Windows x64. Run the installer, accept the defaults. Verify by opening PowerShell and running:
```
dotnet --version
```
You should see a version starting with `10.`.

**3. Install Visual Studio Community 2026** (or 2022 if you already have it) from `visualstudio.microsoft.com/downloads`. During setup, tick the **.NET desktop development** workload — that's what gives you the WinForms designer. This step is free for individual/academic use.

**4. Install Git** from `git-scm.com/downloads/win`. Accept the defaults during install. This isn't strictly required, but it lets Claude Code use proper version control as you go (and gives you a safety net to undo a bad change). Verify with:
```
git --version
```

**5. Install Claude Code.** Open PowerShell and run:
```powershell
irm https://claude.ai/install.ps1 | iex
```
If you see an error about `irm` not being recognized, you're in Command Prompt rather than PowerShell — open PowerShell instead (search "PowerShell" in the Start menu). Once installed, start it once to log in:
```
claude
```
Follow the prompt to log in via your browser with your Claude account, then type `/exit` to close that first session — we'll start the real one inside your project folder in Section 10.

**6. (Optional) Install DB Browser for SQLite** from `sqlitebrowser.org` — a free GUI for peeking inside `smartmed.db` while you're testing, so you can see the actual rows your app is reading and writing without writing extra code to display them.

---

## 10. First Claude Code session — project setup

Create your project folder and open it:
```powershell
mkdir SmartMedPharmacy
cd SmartMedPharmacy
claude
```

Before your first build prompt, give Claude Code a standing context file so it stays consistent across every session — paste this into a new file called `CLAUDE.md` in this folder (you can ask Claude Code itself to create it with this content, or create it yourself in Notepad):

```markdown
# SmartMed Pharmacy — project context

C# WinForms desktop app on .NET 10, targeting net10.0-windows.
Single project, organised into folders: Models/, Data/, Services/, Forms/, Common/.
Local database: SQLite via Microsoft.Data.Sqlite, file smartmed.db, created by Data/DbInitializer.cs on first run.
Three user roles: SuperAdmin, Admin, Customer — modelled via inheritance (Person -> StaffMember -> Admin -> SuperAdmin, Person -> Customer).
Passwords are hashed with SHA-256 before storage — never store plain text passwords.
Use parameterized SQL everywhere (no string-concatenated queries) to avoid SQL injection.
Add clear comments to every new class explaining its purpose — I'm learning C# as this gets built and need to understand the code, not just have it work.
Validate all user input (especially numeric fields and empty required fields) and wrap database/file operations in try/catch with a friendly error message — never let an unhandled exception crash the app.
After finishing a piece of work, give me a short plain-English summary of what you built and why, so I can explain it later.
```

---

## 11. The build, phase by phase

Each phase below is a prompt you paste into the running `claude` session. Do them in order — each one assumes the previous ones are done. After each phase, actually run the app (`dotnet run` from inside the `SmartMedPharmacy/SmartMedPharmacy/` folder, or F5 in Visual Studio) and try the feature before moving to the next phase — catching a problem early is far easier than catching it on day 11.

### Phase 1 — Project scaffold and database

```
Set up a new C# WinForms project for a desktop app called SmartMed Pharmacy, targeting net10.0-windows.

1. Run `dotnet new winforms` to create the project named SmartMedPharmacy inside the current folder, then create a SmartMedPharmacy.sln solution file referencing it.
2. Add the Microsoft.Data.Sqlite NuGet package.
3. Create this folder structure inside the project: Models/, Data/, Services/, Forms/, Common/.
4. Create Data/DbInitializer.cs: on first run it should create a SQLite file called smartmed.db in the app's working directory, with these exact tables (use this schema verbatim):

[paste the full CREATE TABLE block from Section 6 of this guide here]

5. Seed the database with: one SuperAdmin user (email superadmin@smartmed.com, password Admin@123, hashed with SHA-256), 3 sample medicine categories (e.g. Pain Relief, Antibiotics, Vitamins), 2 sample suppliers, and 5 sample medicines with varied stock levels and expiry dates (make at least one low-stock and one expiring within 30 days, so I have test data for later features).
6. Wire DbInitializer to run automatically in Program.cs before the main form loads.
7. Rename the default Form1 to MainShellForm and have it just show a label "SmartMed Pharmacy — setup OK" for now, so I can confirm everything builds and runs.
8. Add clear comments to each new file.

Run dotnet build to confirm there are no errors, then tell me the exact command to run the app and see the test window.
```

### Phase 2 — Domain models, enums, interfaces

```
Now create the domain model classes for SmartMed Pharmacy in the Models/ folder, following this design exactly:

Abstract class Person: Id, FullName, Email, Phone, PasswordHash, CreatedDate, IsActive properties; a VerifyPassword(string password) method that hashes the input and compares it to PasswordHash; an abstract GetRoleName() method.

Class Customer : Person — adds Address; methods PlaceOrder, GetOrderHistory, UpdateProfile (signatures only for now, logic comes later).

Abstract class StaffMember : Person — adds EmployeeId, HireDate; abstract GetPermissions() method.

Class Admin : StaffMember — overrides GetPermissions; method signatures for AddMedicine, UpdateMedicine, DeleteMedicine, UpdateOrderStatus, GenerateSalesReport, GenerateStockReport.

Class SuperAdmin : Admin — overrides GetPermissions to include admin management; method signatures for CreateAdminAccount, DeactivateAdminAccount, ConfigureSystemSettings.

Class Medicine: Id, Name, CategoryId, Dosage, Price, StockQuantity, SupplierId, ExpiryDate, RequiresPrescription, ReorderLevel; methods IsLowStock(), IsExpiringSoon(int days), GetDiscountedPrice(Promotion promo).

Enum OrderStatus: Pending, ReadyForPickup, Delivered, Cancelled.
Class Order: Id, CustomerId, OrderDate, Status (OrderStatus), Items (List<OrderItem>), TotalAmount, PrescriptionFilePath; methods AddItem, CalculateTotal, UpdateStatus.
Class OrderItem: Id, OrderId, MedicineId, MedicineNameSnapshot, Quantity, UnitPrice, Subtotal; method CalculateSubtotal.
Class Promotion: Id, MedicineId, CategoryId, DiscountPercent, StartDate, EndDate, IsActive; method IsValidNow().
Enum PrescriptionStatus: Pending, Approved, Rejected.
Class Prescription: Id, CustomerId, OrderItemId, FilePath, UploadedDate, Status, VerifiedByAdminId; methods Approve, Reject.

Then create three interfaces:
IAuthenticatable: bool Login(string email, string password).
ISearchable<T>: List<T> LinearSearch(string keyword); List<T> BinarySearchSorted(string sortedField, string target).
IReportGenerator: a ReportResult Generate(DateTime from, DateTime to) method — define a simple ReportResult class with a Title string and a List<string> Rows for now.

Add XML doc comments explaining the purpose of each class, and explain to me afterwards in plain English how the inheritance chain works.
```

### Phase 3 — Data access layer

```
Build the data access layer in Data/. Use Microsoft.Data.Sqlite directly with parameterized queries (no string concatenation, to avoid SQL injection) — no ORM.

Create a SqliteConnectionFactory that opens a connection to smartmed.db.

Create repository classes, each with Add, Update, Delete, GetById, and GetAll methods that map database rows to the model classes from Phase 2: UserRepository (handles all three roles via the Role column), MedicineRepository, CategoryRepository, SupplierRepository, OrderRepository (including its OrderItems), PromotionRepository, PrescriptionRepository.

Wrap every database call in try/catch, log or surface a clear error if something fails, and never let a database error crash the app.

After this, write a small temporary test in MainShellForm's load event that fetches all medicines via MedicineRepository.GetAll() and shows the count in a label, so I can confirm the data layer actually talks to the database before we build any real UI.
```

### Phase 4 — Authentication and navigation shell

```
Build the login and registration flow.

Create Services/AuthService implementing IAuthenticatable: Login(email, password) checks the Users table via UserRepository, verifies the password hash, and returns the logged-in user object (as the correct type — SuperAdmin, Admin, or Customer) or null/an error if it fails.

Create Forms/LoginForm: email + password fields, a Login button, a "Register" link/button for new customers. On successful login, open MainShellForm passing the logged-in user, and close LoginForm. On failure, show a clear error message without crashing.

Create Forms/RegisterForm for new customers only (not admins — admin accounts are created by a Super Admin in Phase 5): full name, email, phone, address, password, confirm password. Validate that required fields aren't empty, email looks like an email, password and confirm match, and the email isn't already registered — show specific, friendly validation messages for each case. On success, hash the password, save via UserRepository as a Customer, and return to LoginForm.

Rebuild MainShellForm as the main navigation shell: it should receive the logged-in user and show a different menu depending on whether they're a SuperAdmin, Admin, or Customer (we'll fill in what each menu item opens in later phases — for now just show placeholder menu items with the right labels per role, and a Logout button that returns to LoginForm).

Make LoginForm the startup form in Program.cs instead of MainShellForm.

Test this by registering a new customer, logging in as that customer, then logging out and logging in as the seeded superadmin@smartmed.com / Admin@123 account, confirming each sees a different menu.
```

### Phase 5 — Super Admin module

```
Build out the Super Admin module under Forms/SuperAdmin/.

Create a ManageAdminsForm: a grid listing all Admin and SuperAdmin accounts (FullName, Email, EmployeeId, IsActive), with buttons to Create a new Admin account (a small form: full name, email, phone, employee ID, password — validate all fields, hash the password, save via UserRepository as an Admin), and to Activate/Deactivate a selected admin account (toggle IsActive — don't hard-delete admin accounts, just deactivate them, and prevent deactivating your own currently-logged-in account).

Create a SystemSettingsForm with one setting for now: "Expiry warning threshold (days)" — a number input that controls how many days before expiry a medicine counts as "expiring soon" for the dashboard and notifications we'll build later. Store this in a simple Settings table (create it in DbInitializer if it doesn't exist yet) and default it to 30.

Wire both forms into the Super Admin menu items in MainShellForm from Phase 4.

Test by logging in as superadmin@smartmed.com, creating a new admin account, logging out, and logging in as that new admin to confirm it works and only shows the Admin menu (not the Super Admin items).
```

### Phase 6 — Admin: medicines, customers, orders

```
Build the three core Admin management screens under Forms/Admin/. This is the highest-weighted part of the marking scheme, so take care with validation and a clean UI on each.

ManageMedicinesForm: a grid of all medicines (Name, Category, Dosage, Price, Stock, Supplier, Expiry, RequiresPrescription), with Add/Edit/Delete. The add/edit form should validate: name not empty, price is a positive number, stock is a non-negative whole number, expiry date is a valid future-or-present date — show specific error messages, don't just reject silently. Highlight rows where IsLowStock() or IsExpiringSoon() is true (e.g. a different row color) so low stock and near-expiry items are visible at a glance.

ManageCustomersForm: a grid of all customers (FullName, Email, Phone, Address, registration date), with the ability to view a customer's full profile and edit their details (not their password). Include a search/filter box by name or email.

ManageOrdersForm: a grid of all orders (Order Id, Customer name, Date, Status, Total), with a dropdown or buttons to change Status between Pending, ReadyForPickup, Delivered, Cancelled, and a way to view the full order (its line items). Validate that you can't, for example, move a Cancelled order back to Pending without an explicit confirmation.

Wire all three into the Admin menu in MainShellForm.

Test each: add/edit/delete a medicine and confirm the grid updates; edit a customer's phone number and confirm it saved; change an order's status (you can manually insert a test order via DB Browser for SQLite if none exist yet) and confirm it persists.
```

### Phase 7 — Admin: reports and dashboard

```
Build the reporting and dashboard screens under Forms/Admin/.

Create Services/SalesReportGenerator and Services/StockReportGenerator, both implementing IReportGenerator. SalesReportGenerator.Generate(from, to) should return total revenue and a list of orders in that date range. StockReportGenerator.Generate(from, to) should return current stock levels and flag low-stock and expiring-soon medicines (ignore the date range parameters for this one, or use them to show medicines added/updated in that period if you prefer).

Create ReportsForm: a dropdown to choose Sales Report, Stock Report, or Customer Order History; a date range picker; a "Generate" button that calls the matching IReportGenerator and displays the results in a grid or text area.

Create DashboardForm (or make it the landing page after Admin/SuperAdmin login): show total sales (e.g. this month), total medicines in stock, count of active (non-Delivered, non-Cancelled) orders, and a short list of medicines that are low-stock or expiring soon.

Wire both into the Admin and Super Admin menus.

Test by generating each report type and confirming the numbers match what's actually in the database (cross-check a couple of values in DB Browser for SQLite).
```

### Phase 8 — Customer: search and place orders

```
Build the customer-facing search and ordering screens under Forms/Customer/. This is another high-weighted task — make the search responsive and the cart flow clear.

Create Services/MedicineSearchService implementing ISearchable<Medicine>:
- LinearSearch(keyword): case-insensitive substring match against medicine name and category, looping through the list manually (not just a LINQ .Where — I want to be able to explain the actual algorithm in my coursework essay).
- A separate FilterByPriceRange(min, max) method using the same linear-scan approach.
- BinarySearchSorted: sorts the medicine list by name, then implements a classic binary search (low/mid/high, halving the search space each iteration) for an exact name match.
Add a code comment above each explaining its time complexity and when it's the right tool.

Create SearchMedicinesForm: a text box that filters the grid live as you type (using LinearSearch), a price range filter, and a category dropdown filter. Each result row has an "Add to cart" button. Don't show medicines with zero stock as orderable.

Create a simple in-memory Cart (a list of OrderItem held on the form or a small CartService) and a PlaceOrderForm/panel: shows cart contents, quantities (editable, can't exceed available stock), running total, and a "Place Order" button that creates the Order + OrderItems via OrderRepository, decrements stock accordingly, and clears the cart. If any item in the cart requires a prescription (RequiresPrescription), prompt for a file upload (just store the file path string in the order for now — full prescription verification comes in Phase 10) before allowing the order to be placed.

Wire into the Customer menu.

Test by searching for a medicine by partial name, adding two different medicines to the cart, adjusting quantity, and placing the order — then confirm in ManageOrdersForm (Phase 6) that it appears with the right total and that stock decreased.
```

### Phase 9 — Customer: track orders and profile

```
Build the remaining customer screens under Forms/Customer/.

TrackOrdersForm: a grid of the logged-in customer's own orders only (Order Id, Date, Status, Total), with a way to expand/view line items for a selected order. No editing — customers can view status, not change it.

CustomerProfileForm: shows and lets the customer edit their own FullName, Phone, Address (not Email, which should be locked, and not password here — add a separate "Change password" action that requires entering the current password before allowing a new one, with the same validation as registration).

Wire both into the Customer menu.

Test by placing another order as a customer, confirming it shows correctly in Track Orders, then updating the profile address and confirming the change persists after logging out and back in.
```

### Phase 10 — Additional features (build these only if Phases 1–9 are solid and tested)

```
Add the brief's "additional features," in this priority order, stopping at any point if I tell you we're out of time:

1. Promotions: Services/PromotionService with a method to get the active discount (if any) for a given medicine, checking the Promotions table and IsValidNow(). Show discounted prices in SearchMedicinesForm when a promotion applies, and use the discounted price when calculating order totals. Add a simple PromotionsForm under Admin for creating/editing promotions.

2. Expiry notifications: Services/NotificationService with a method that returns all medicines expiring within the threshold set in SystemSettingsForm (Phase 5). Show this as a non-blocking notice (e.g. a banner or message box) when an Admin or Super Admin logs in, listing the medicines that need attention.

3. Prescription verification: extend the Prescriptions table usage from Phase 8 — add a PrescriptionsForm under Admin listing pending prescription uploads with Approve/Reject buttons, and block an order's status from moving to ReadyForPickup if it contains an unapproved prescription item.

4. Export order history: add an "Export to CSV" button on ReportsForm and TrackOrdersForm that writes the visible grid data to a .csv file the user picks a save location for (CSV opens directly in Excel, so this satisfies the "export to Excel" requirement without needing an extra library). If there's time left after that, ask me whether I want a true PDF export added using the QuestPDF library (free for individual/educational use under its current Community license — worth double-checking questpdf.com if this project is ever used commercially).

Implement and test each numbered item fully before moving to the next.
```

### Phase 11 — Validation, exception handling, and polish

```
Do a full pass over the whole application:

1. Check every form that takes user input validates: required fields aren't empty, numeric fields reject non-numeric input with a clear message, dates are sensible, and nothing can be submitted that would corrupt data (e.g. negative stock, negative price, ordering more than available stock).
2. Check every database call and file operation (prescription uploads, CSV export) is wrapped in try/catch with a friendly message on failure — confirm the app cannot crash from a bad file path, a locked database file, or a malformed input.
3. Make the navigation consistent across all forms (same menu structure, a clear way back/logout from every screen).
4. Do a quick visual pass — consistent fonts, spacing, and button placement across forms so it doesn't look like ten different people built it.
5. Add or improve code comments anywhere the logic isn't self-explanatory, and give variables and methods clear, consistent names if any got rushed earlier.

Walk me through anything you changed so I can note it for my reflective essay.
```

### Phase 12 — Package for submission

```
Prepare the project for submission:

1. Run `dotnet build -c Release` and confirm there are no errors or warnings.
2. Run `dotnet publish -c Release` and tell me where the resulting executable and smartmed.db end up.
3. Confirm the .sln file opens correctly and the project runs via F5 in Visual Studio, not just from the command line.
4. List every NuGet package the project depends on, so I can mention them accurately in my reflective essay's "sources of code" section.
5. Give me a final plain-English walkthrough of the whole project — every class, what it's for, and how the pieces connect — so I have a complete, accurate reference while I write my essay.
```

---

## 12. Manual test checklist

Run through this in full before submitting — it's the difference between "looks done" and "is done."

- [ ] Register a new customer; confirm validation rejects empty fields, mismatched passwords, and duplicate emails
- [ ] Log in as that customer, as the seeded Super Admin, and as an Admin created via Super Admin — confirm each sees the correct menu
- [ ] Add, edit, and delete a medicine as Admin; confirm low-stock and expiring-soon items are visibly flagged
- [ ] Edit a customer's details as Admin
- [ ] Change an order's status through every stage (Pending → ReadyForPickup → Delivered) and confirm a Cancelled order behaves correctly
- [ ] Generate a Sales Report and a Stock Report and check the numbers against the database
- [ ] Confirm the Dashboard's totals match reality
- [ ] Search medicines by partial name, by category, and by price range
- [ ] Place an order as a customer with multiple items and confirm stock decreases correctly
- [ ] Track that order as the customer and confirm status updates made by Admin are reflected
- [ ] Update a customer profile and change a password
- [ ] Create and deactivate an Admin account as Super Admin
- [ ] Trigger every validation error on purpose (empty fields, negative numbers, text in a number field) and confirm the app shows a message rather than crashing
- [ ] Close and reopen the app — confirm all data persisted correctly in smartmed.db

---

## 13. Preparing the reflective essay (1000+ words)

This guide gives you the structure and the technical facts — the essay itself has to be written by you, in your own words, based on what you actually built and experienced, since that's literally what's being assessed. Use this as your outline:

**Instructions to run the program** — step-by-step, written for someone who's never seen the project (you can lift the structure from Section 9 and 10 of this guide, in your own words).

**Software architecture** — the inheritance hierarchy and interfaces from Section 5, with a class diagram (the one in this conversation, or your own version) and an honest note on which parts were entirely your design decisions (e.g. the Super Admin extension) versus patterns you learned from documentation or examples.

**Classes' properties and methods** — expand the tables in Section 5 into prose, in your own words, once the classes actually exist and you've seen them work.

**Search algorithms** — explain linear search vs binary search using Section 7, but describe it as you implemented and tested it, including any bug you hit (e.g. an off-by-one error in the binary search bounds is a very common, very honest thing to mention).

**Personal reflection** — this is the part no guide can write for you. What genuinely surprised you about C# or Visual Studio? Where did you get stuck, and what specifically did you try before it worked? If you used Claude Code, this is also the place to describe how you used it (as a pair-programmer you reviewed and questioned, not a black box) — that's a more honest and more interesting story than pretending it doesn't exist.

---

## 14. Submission checklist

- [ ] Visual Studio project: source code, the SmartMedPharmacy folder structure, the compiled output from `dotnet publish`, and smartmed.db, zipped or submitted per your module's instructions
- [ ] Reflective essay, 1000+ words, in PDF format, covering all five points in Section 13
- [ ] Confirm the project opens and runs in Visual Studio (not just from your own machine's command line) before submitting
- [ ] Submit before the deadline — ideally during your Day-12-plus-buffer window, not at 11:58pm
