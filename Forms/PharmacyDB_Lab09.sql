/* ============================================================
   Lab 09 database script  -  safe to run again and again in SSMS
   WARNING: it DROPS the old Users and Customers tables
   (and everything in them) and builds two new tables:

     Users      = every login account (Admin, Owner, Customer)
     Customers  = the personal info of a customer (phone, city)
                  one row per customer, linked to Users by UserId

   Every sample account below has the password:  1234
   (the table stores its SHA-256 hash, never the real password)
   ============================================================ */

/* Create the database first if it does not exist yet */
IF DB_ID('PharmacyDB') IS NULL
    CREATE DATABASE PharmacyDB;
GO

USE PharmacyDB;
GO

/* Remove every Foreign Key that points to Users or Customers,
   otherwise SQL Server refuses to drop those tables (Msg 3726) */
DECLARE @sql NVARCHAR(MAX) = N'';
SELECT @sql += N'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(parent_object_id))
             + N'.' + QUOTENAME(OBJECT_NAME(parent_object_id))
             + N' DROP CONSTRAINT ' + QUOTENAME(name) + N';'
FROM sys.foreign_keys
WHERE referenced_object_id IN (OBJECT_ID('dbo.Users'), OBJECT_ID('dbo.Customers'));
EXEC sp_executesql @sql;
GO

DROP TABLE IF EXISTS dbo.Customers;
DROP TABLE IF EXISTS dbo.Users;
GO

CREATE TABLE dbo.Users
(
    UserId       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    FullName     NVARCHAR(100)     NOT NULL,
    Username     NVARCHAR(50)      NOT NULL UNIQUE,
    PasswordHash CHAR(64)          NOT NULL,
    Email        NVARCHAR(100)     NOT NULL UNIQUE,
    Role         NVARCHAR(20)      NOT NULL
                 CONSTRAINT CK_Users_Role   CHECK (Role   IN ('Admin', 'Owner', 'Customer')),
    Status       NVARCHAR(20)      NOT NULL
                 CONSTRAINT DF_Users_Status DEFAULT 'Active'
                 CONSTRAINT CK_Users_Status CHECK (Status IN ('Active', 'Pending', 'Suspended'))
);
GO

CREATE TABLE dbo.Customers
(
    CustomerId  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UserId      INT               NOT NULL UNIQUE
                CONSTRAINT FK_Customers_Users REFERENCES dbo.Users(UserId) ON DELETE CASCADE,
    PhoneNumber NVARCHAR(20)      NOT NULL UNIQUE,
    City NVARCHAR(100)     NOT NULL
);
GO

-- Sample users: one per role (+ a Pending owner and a Suspended customer for testing)
-- Hash below = SHA-256 of the text 1234
DECLARE @hash CHAR(64) = '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4';

INSERT INTO dbo.Users (FullName, Username, PasswordHash, Email, Role, Status) VALUES
('System Admin',    'admin',    @hash, 'admin@misbah.com',    'Admin',    'Active'),
('Test Owner',      'owner',    @hash, 'owner@misbah.com',    'Owner',    'Active'),
('New Owner',       'newowner', @hash, 'newowner@misbah.com', 'Owner',    'Pending'),
('Test Customer',   'customer', @hash, 'customer@misbah.com', 'Customer', 'Active'),
('Banned Customer', 'banned',   @hash, 'banned@misbah.com',   'Customer', 'Suspended');

-- Personal info for two of the customers
INSERT INTO dbo.Customers (UserId, PhoneNumber, City)
SELECT UserId, '01711111111', N'Cox''s Bazar' FROM dbo.Users WHERE Username = 'customer';

INSERT INTO dbo.Customers (UserId, PhoneNumber, City)
SELECT UserId, '01822222222', N'Sylhet' FROM dbo.Users WHERE Username = 'banned';
GO

-- Check: the PasswordHash column shows only hashes, no real password
SELECT * FROM dbo.Users;
SELECT * FROM dbo.Customers;
