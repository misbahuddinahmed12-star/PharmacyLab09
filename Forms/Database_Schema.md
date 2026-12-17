# Database Schema - PharmacyDB

Database: **PharmacyDB** (SQL Server, `localhost\SQLEXPRESS`)
Script: `PharmacyDB_Lab09.sql` in this folder. Running the whole script
again rebuilds the two tables fresh (existing rows in these two tables
are removed).

## Table 1: Users

One login account for every role.

| Column       | Type          | Constraints |
|--------------|---------------|-------------|
| UserId       | INT           | PRIMARY KEY, IDENTITY(1,1) |
| FullName     | NVARCHAR(100) | NOT NULL |
| Username     | NVARCHAR(50)  | NOT NULL, UNIQUE |
| PasswordHash | CHAR(64)      | NOT NULL (SHA-256 hash, never the plain password) |
| Email        | NVARCHAR(100) | NOT NULL, UNIQUE |
| Role         | NVARCHAR(20)  | NOT NULL, CHECK: Admin / Owner / Customer |
| Status       | NVARCHAR(20)  | NOT NULL, DEFAULT 'Active', CHECK: Active / Pending / Suspended |

## Table 2: Customers

Personal information of a customer, one row per customer.

| Column      | Type          | Constraints |
|-------------|---------------|-------------|
| CustomerId  | INT           | PRIMARY KEY, IDENTITY(1,1) |
| UserId      | INT           | NOT NULL, UNIQUE, FOREIGN KEY -> Users(UserId), ON DELETE CASCADE |
| PhoneNumber | NVARCHAR(20)  | NOT NULL, UNIQUE |
| City        | NVARCHAR(100) | NOT NULL |

## Relationship

```
Users (1) -------- (1) Customers
  UserId  PK             UserId  FK, UNIQUE
```

- One user can have at most one Customers row (1-to-1).
- Only Customer-role users have a Customers row; Admin and Owner do
  not, which is why the login query uses LEFT JOIN.
