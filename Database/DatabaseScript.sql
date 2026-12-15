-- ShopEase: Login, Registration, Roles and Security Database Script
-- Run this script in Visual Studio SQL Server Object Explorer or SSMS.

IF DB_ID('ShopEase') IS NULL
BEGIN
    CREATE DATABASE ShopEase;
END
GO

USE ShopEase;
GO

IF OBJECT_ID('dbo.Shops', 'U') IS NOT NULL DROP TABLE dbo.Shops;
IF OBJECT_ID('dbo.Categories', 'U') IS NOT NULL DROP TABLE dbo.Categories;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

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
GO

CREATE TABLE dbo.Shops (
    ShopId    INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId   INT           NOT NULL CONSTRAINT FK_Shops_Users FOREIGN KEY REFERENCES dbo.Users(UserId),
    ShopName  NVARCHAR(100) NOT NULL,
    Location  NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME      NOT NULL CONSTRAINT DF_Shops_CreatedAt DEFAULT GETDATE()
);
GO

CREATE TABLE dbo.Categories (
    CategoryId   INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE
);
GO

-- Password for all seeded users is "1234"
-- SHA-256("1234") = 03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4
DECLARE @hash CHAR(64) = '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4';

INSERT INTO dbo.Users (FullName, Username, PasswordHash, Email, Phone, Role, Status)
VALUES
    ('Platform Owner', 'admin',  @hash, 'admin@shopease.com',  '01700000000', 'SuperAdmin', 'Active'),
    ('Karim Uddin',    'karim',  @hash, 'karim@techzone.com',  '01711111111', 'ShopOwner',  'Active'),
    ('Nasrin Akter',   'nasrin', @hash, 'nasrin@fashionbd.com','01733333333', 'ShopOwner',  'Pending'),
    ('Rafi Ahmed',     'rafi',   @hash, 'rafi@gmail.com',      '01811111111', 'Customer',   'Active'),
    ('Tanvir Miaji',   'tanvir', @hash, 'tanvir@gmail.com',    '01822222222', 'Customer',   'Active');

INSERT INTO dbo.Shops (OwnerId, ShopName, Location)
SELECT UserId, 'TechZone',   'Dhaka'  FROM dbo.Users WHERE Username = 'karim'
UNION ALL
SELECT UserId, 'Fashion BD', 'Sylhet' FROM dbo.Users WHERE Username = 'nasrin';

INSERT INTO dbo.Categories (CategoryName)
VALUES ('Electronics'), ('Books'), ('Fashion'), ('Home & Living'), ('Groceries');
GO

SELECT u.UserId, u.FullName, u.Username, u.Role, u.Status, s.ShopName, u.PasswordHash
FROM dbo.Users u
LEFT JOIN dbo.Shops s ON s.OwnerId = u.UserId;
GO
