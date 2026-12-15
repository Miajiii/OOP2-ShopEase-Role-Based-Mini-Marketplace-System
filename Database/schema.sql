-- ShopEase Database Schema
-- Target Server: SQL Server (.\MSSQL)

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
