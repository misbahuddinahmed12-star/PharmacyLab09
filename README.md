# Pharmacy Management System — Lab 09: Login, Registration, Roles and Security

C# Windows Forms project (.NET 8) for OOP2 Lab 09, built on the
**PharmacyDB** database. Three roles: **Admin**, **Owner** and
**Customer**. Passwords are stored only as SHA-256 hashes, every query
uses parameters, and each role opens its own dashboard through
inheritance and polymorphism.

**Student:** Misbah Uddin Ahmed (25-61769-1)
**Course:** CSC 2210 Object Oriented Programming 2 - Lab 09
(Role with Session), OOP2 Lab Manual Part 03 (Revised Fall 2026-27)

## Features and functionalities

- **Role-based login with session** - one common Login form for
  Admin, Owner and Customer; `Session.CurrentUser` keeps the
  logged-in user until Logout.
- **Registration with validation** - ErrorProvider messages,
  duplicate username / email / phone checks; Customers become
  Active at once, Owners stay Pending until the Admin approves.
- **Password security** - passwords are saved only as SHA-256
  hashes (`Utils/PasswordHasher.cs`).
- **SQL injection protection** - every query in
  `Data/UserRepository.cs` uses parameters, plus a demo form that
  shows the unsafe query being bypassed and the safe query refusing.
- **Login protection** - 3 failed attempts disable the Login button;
  Pending and Suspended accounts get a clear message.
- **Admin dashboard** - user list with search and role/status
  filters, approve / suspend with confirmation.
- **Polymorphism** - abstract `User` class; each role subclass
  returns its own dashboard from `CreateDashboard()`.

## Screenshots

Design preview images of the main screens:

![Login screen](screenshots/01_login.png)

![Registration screen](screenshots/02_register.png)

![Admin dashboard](screenshots/03_admin_dashboard.png)

## Database schema

Two tables, `Users` and `Customers`, in a 1-to-1 relationship.
Full schema with keys and constraints:
[Database/Database_Schema.md](Database/Database_Schema.md).
The runnable script is
[Database/PharmacyDB_Lab09.sql](Database/PharmacyDB_Lab09.sql).

## How to run (A–Z)

1. Open **SQL Server Management Studio (SSMS)**, open
   `Database/PharmacyDB_Lab09.sql`, and press **F5**.
   It creates the `PharmacyDB` database (if needed) with the
   `Users` and `Customers` tables and sample accounts.
   The script is safe to run again — it rebuilds the two tables fresh.
2. Download or clone this repository and open the folder.
3. Open `PharmacyLab09.csproj` in **Visual Studio**.
   NuGet restore needs internet the first time
   (`Microsoft.Data.SqlClient` package).
4. If your SQL Server instance is not `localhost\SQLEXPRESS`, change the
   server name in `Data/DbHelper.cs`.
5. Press **F5** (Start). The Login form opens.

## Test accounts (password for all: `1234`)

| Username   | Role     | Status    | What happens at login              |
|------------|----------|-----------|------------------------------------|
| `admin`    | Admin    | Active    | Admin Dashboard opens              |
| `owner`    | Owner    | Active    | Owner Dashboard opens              |
| `customer` | Customer | Active    | Customer Dashboard opens           |
| `newowner` | Owner    | Pending   | Blocked: waiting for Admin approval |
| `banned`   | Customer | Suspended | Blocked: account suspended         |

## What to show the Lab Instructor (graded tasks)

1. **Users table** — UNIQUE username/email, Role and Status CHECK
   constraints, `PasswordHash` column shows only hashes, one seeded
   user per role. (SSMS → PharmacyDB → Users → View Data)
2. **Registration** — ErrorProvider validation, duplicate
   username/email checks; a new Customer is Active immediately, a new
   Owner is Pending and cannot log in until approved.
3. **Login** — parameterized query in `Data/UserRepository.cs`;
   3 failed attempts disable the Login button; Pending/Suspended
   users get a clear message.
4. **Polymorphism** — abstract `User` class with `Admin`, `Owner`,
   `Customer` subclasses; the login form calls
   `user.CreateDashboard()` (no if-else chain); `Session.CurrentUser`
   remembers the login; Logout returns to a cleared login form.
5. **Admin screen + injection demo** — user list with search box,
   role/status filters, approve/suspend with confirmation (Pending
   rows yellow). Then open **SQL Injection Demo** from the login form:
   username `admin' --` bypasses the unsafe concatenated query but is
   refused by the safe parameterized query — the same safe query the
   real login uses.

## Project structure

```
PharmacyLab09_GitHub/
├── PharmacyLab09.csproj
├── Program.cs                  App start (opens LoginForm)
├── Database/
│   ├── PharmacyDB_Lab09.sql
│   └── Database_Schema.md
├── Models/
│   └── User.cs                 Abstract User + Admin / Owner / Customer
├── Utils/
│   ├── PasswordHasher.cs       SHA-256 hashing
│   ├── Session.cs              Current logged-in user
│   └── Validator.cs            Email / phone / empty checks
├── Data/
│   ├── DbHelper.cs             Connection string + SQL helpers
│   └── UserRepository.cs       Login, Register, user list, status change
└── Forms/
    ├── Ui.cs                   Colours and design helpers
    ├── LoginForm.cs            Login + 3-attempt lock
    ├── RegisterForm.cs         Registration with ErrorProvider
    ├── AdminForm.cs            User list, search, approve / suspend
    ├── OwnerForm.cs            Owner dashboard
    ├── CustomerForm.cs         Customer dashboard
    └── InjectionDemoForm.cs    Unsafe vs safe login demo
screenshots/                    Screen preview images
```

## Viva quick answers

1. **Why store a hash?** If the table leaks, real passwords stay
   secret; a hash cannot be turned back into the password. At login we
   hash what the user typed and compare the two hashes.
2. **How does `admin' --` bypass the unsafe login?** The quote closes
   the username string early and `--` comments out the rest of the
   query, including the password check. Parameters prevent this
   because the input is never treated as SQL code.
3. **Why LEFT JOIN in the login query?** Admin and Owner have no row
   in `Customers`; a plain JOIN would hide them and they could never
   log in. LEFT JOIN returns them with NULL phone/city.
4. **Why is `CreateDashboard()` polymorphism?** The same call on a
   `User` reference runs a different method depending on the real
   object type — `Admin` returns `AdminForm`, `Owner` returns
   `OwnerForm`, `Customer` returns `CustomerForm`.

Note: All forms are built in code. Open the .csproj and press F5; use View Code, not the Visual Studio designer, for the form files.
