# 🛒 ShopEase — Role-Based Mini Marketplace System

[![C#](https://img.shields.io/badge/Language-C%23-239120?logo=csharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Framework](https://img.shields.io/badge/Framework-.NET%20Framework%204.7.2-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Database](https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/en-us/sql-server)
[![Architecture](https://img.shields.io/badge/Architecture-OOP%20%26%20Layered-0A66C2)](#object-oriented-programming-oop-architecture)
[![Security](https://img.shields.io/badge/Security-SHA--256%20%26%20Parameterized%20SQL-2E7D32)](#-key-features--functionalities)

A multi-role desktop Mini Marketplace application built with **C# Windows Forms** and **Microsoft SQL Server (`ShopEase`)**. ShopEase implements secure authentication, SHA-256 password hashing, role-based registration and approval workflows, runtime session management, polymorphic dashboard routing, category management, and parameterized SQL security.

---

## 📸 Application Screenshots

### 1. Login Screen
Validates credentials using parameterized SQL queries and SHA-256 hashing, tracks failed login attempts (locking the Login button after 3 failures), toggles password visibility, and provides a database connection check:

![Login Screen](docs/screenshots/login.png)

### 2. User Registration (Customer & ShopOwner)
Validates user inputs with `ErrorProvider`, checks for duplicate usernames and emails before insertion, and dynamically enables the **Shop details** section when registering as a `ShopOwner`. New customers become `Active` immediately, while new shop owners start as `Pending`:

![Registration Screen](docs/screenshots/register.png)

### 3. Super Admin Dashboard
Displays platform metrics (total users, pending approvals, platform sales), live search with Role and Status filters, yellow highlighting for `Pending` accounts, **Approve / Activate** and **Suspend** actions with confirmation dialogs, and category management:

![Super Admin Dashboard](docs/screenshots/superadmin.png)

### 4. Manage Categories Popup
Opened as a modal dialog (`CategoriesForm`) from the Super Admin dashboard to view, add (with duplicate checks), and delete marketplace categories:

![Manage Categories](docs/screenshots/categories.png)

### 5. Shop Owner Dashboard
Opened polymorphically for approved `ShopOwner` accounts, showing active session and shop details along with shop management capabilities:

![Shop Owner Dashboard](docs/screenshots/shopowner.png)

### 6. Customer Dashboard
Opened polymorphically for `Customer` accounts, displaying the active session profile, cart item count, and customer marketplace capabilities:

![Customer Dashboard](docs/screenshots/customer.png)

---

## 🌟 Key Features & Functionalities

| Feature | Description |
|---|---|
| **SHA-256 Password Hashing** | Passwords are never stored or compared in plain text; `PasswordHasher.Hash()` generates a 64-character hexadecimal SHA-256 digest stored in `Users.PasswordHash`. |
| **Role-Based Access & Status Flow** | Supports three distinct roles (`SuperAdmin`, `ShopOwner`, `Customer`) with `Active`, `Pending`, and `Suspended` statuses enforced by SQL `CHECK` constraints. |
| **3-Attempt Login Lockout** | Tracks consecutive failed login attempts and disables the Login button after 3 failures, while showing clear status messages for `Pending` and `Suspended` accounts. |
| **Registration & Duplicate Prevention** | Validates name, username, email, phone, password confirmation, and shop details via `ErrorProvider`, verifying username and email uniqueness before insertion. |
| **Polymorphic Dashboard Routing** | Each `User` subclass overrides `CreateDashboard()` to return its own form (`SuperAdminForm`, `ShopOwnerForm`, `CustomerForm`) without conditional branching on role strings. |
| **Centralized Session Management** | Static `Session` class maintains `CurrentUser` and `Cart` across forms and clears them cleanly on `Logout()` when any dashboard closes. |
| **Super Admin Controls** | Live search, Role/Status filtering, pending-row highlighting, approval/suspension controls (protecting the `SuperAdmin` account), and a `CategoriesForm` popup dialog. |
| **Parameterized SQL Security** | All queries in `UserRepository` and `DbHelper` use `@parameters` to prevent SQL injection. |

---

## 🧬 Object-Oriented Programming (OOP) Architecture

```text
+-----------------------------------------+
|           <<Abstract>> User             |
+-----------------------------------------+
| + UserId: int                           |
| + FullName: string                      |
| + Username: string                      |
| + Email: string                         |
| + abstract Role: string                 |
+-----------------------------------------+
| + abstract CreateDashboard(): Form      |
| + ToString(): string                    |
+-----------------------------------------+
                    ^
      +-------------+-------------+
      |             |             |
+------------+ +------------+ +------------+
| SuperAdmin | | ShopOwner  | |  Customer  |
+------------+ +------------+ +------------+
| + Role     | | + ShopId   | | + Role     |
| + Create   | | + ShopName | | + Create   |
|  Dashboard | | + Role     | |  Dashboard |
+------------+ | + Create   | +------------+
               |  Dashboard |
               +------------+
```

- **Abstraction**: `User` is an abstract class representing the common contract for all authenticated users.
- **Inheritance**: `SuperAdmin`, `ShopOwner`, and `Customer` extend `User`, while `ShopOwner` adds shop-specific properties (`ShopId`, `ShopName`).
- **Polymorphism**: `LoginForm` calls `user.CreateDashboard()` on the base `User` reference, and runtime dispatch opens `SuperAdminForm`, `ShopOwnerForm`, or `CustomerForm`.
- **Encapsulation & Separation of Concerns**: Database SQL is isolated in `UserRepository` and `DbHelper`, hashing in `PasswordHasher`, validation in `Validator`, and runtime state in `Session`.

---

## 🗄️ Database Schema (`Database/schema.sql`)

The relational schema is defined in [`Database/schema.sql`](Database/schema.sql) (and seeded via [`Database/DatabaseScript.sql`](Database/DatabaseScript.sql)) with 3 tables in **`ShopEase`**:

- **`Users`** — Stores `UserId` (PK), `FullName`, `Username` (`UNIQUE`), `PasswordHash` (`CHAR(64)`), `Email` (`UNIQUE`), `Phone`, `Role` (`CHECK` in `'SuperAdmin'`, `'ShopOwner'`, `'Customer'`), `Status` (`CHECK` in `'Active'`, `'Pending'`, `'Suspended'`), and `CreatedAt`.
- **`Shops`** — Stores `ShopId` (PK), `OwnerId` (FK referencing `Users.UserId`), `ShopName`, `Location`, and `CreatedAt`. Queried via `LEFT JOIN` during login so `SuperAdmin` and `Customer` accounts without shops still authenticate.
- **`Categories`** — Stores `CategoryId` (PK) and `CategoryName` (`UNIQUE`).

<details>
<summary>View core SQL table definitions from <code>Database/schema.sql</code></summary>

```sql
CREATE TABLE dbo.Users (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Username     NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
    PasswordHash CHAR(64)      NOT NULL,
    Email        NVARCHAR(100) NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
    Phone        NVARCHAR(20)  NOT NULL,
    Role         NVARCHAR(20)  NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN ('SuperAdmin', 'ShopOwner', 'Customer')),
    Status       NVARCHAR(20)  NOT NULL CONSTRAINT DF_Users_Status DEFAULT 'Active'
                                        CONSTRAINT CK_Users_Status CHECK (Status IN ('Active', 'Pending', 'Suspended')),
    CreatedAt    DATETIME      NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT GETDATE()
);

CREATE TABLE dbo.Shops (
    ShopId    INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId   INT           NOT NULL CONSTRAINT FK_Shops_Users FOREIGN KEY REFERENCES dbo.Users(UserId),
    ShopName  NVARCHAR(100) NOT NULL,
    Location  NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME      NOT NULL CONSTRAINT DF_Shops_CreatedAt DEFAULT GETDATE()
);

CREATE TABLE dbo.Categories (
    CategoryId   INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE
);
```

</details>

---

## 📁 Project Structure

```text
ShopEase/
├── ShopEase.sln
├── ShopEase.csproj
├── App.config
├── Program.cs
├── README.md
├── Database/
│   ├── schema.sql
│   └── DatabaseScript.sql
├── docs/
│   └── screenshots/
│       ├── login.png
│       ├── register.png
│       ├── superadmin.png
│       ├── categories.png
│       ├── shopowner.png
│       └── customer.png
├── Data/
│   ├── DbHelper.cs
│   └── UserRepository.cs
├── Models/
│   ├── Cart.cs
│   └── User.cs
├── Utils/
│   ├── PasswordHasher.cs
│   ├── Session.cs
│   └── Validator.cs
└── Forms/
    ├── LoginForm.cs
    ├── RegisterForm.cs
    ├── SuperAdminForm.cs
    ├── CategoriesForm.cs
    ├── ShopOwnerForm.cs
    └── CustomerForm.cs
```

---

## ⚙️ Setup & Running in Visual Studio

1. **Create & Seed the Database**: Execute [`Database/DatabaseScript.sql`](Database/DatabaseScript.sql) in SQL Server Management Studio (SSMS) or via `sqlcmd`:
   ```powershell
   sqlcmd -S ".\MSSQL" -C -i "Database\DatabaseScript.sql"
   ```
2. **Configure Connection String (if needed)**: Update `App.config` if your SQL Server instance differs from `.\MSSQL`.
3. **Open & Run**:
   - Open `ShopEase.sln` in **Visual Studio**.
   - Press **F5** (or click **Start**) to build and launch the application.
