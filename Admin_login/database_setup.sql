-- Database Setup Script for Admin_login (ProductCatalogDB)
IF DB_ID('ProductCatalogDB') IS NULL
BEGIN
    CREATE DATABASE ProductCatalogDB;
END
GO

USE ProductCatalogDB;
GO

-- 1. Admins Table
IF OBJECT_ID('dbo.Admins', 'U') IS NULL
BEGIN
    CREATE TABLE Admins (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(255) NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM Admins WHERE Username = 'admin')
BEGIN
    INSERT INTO Admins (Username, PasswordHash)
    VALUES ('admin', 'password123');
END
GO

-- 2. Products Table
IF OBJECT_ID('dbo.Products', 'U') IS NULL
BEGIN
    CREATE TABLE Products (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500),
        Price DECIMAL(18,2) NOT NULL,
        ImageUrl NVARCHAR(500)
    );
END
GO

-- 3. ProductImages Table (One-to-Many relationship for multiple images per product)
IF OBJECT_ID('dbo.ProductImages', 'U') IS NULL
BEGIN
    CREATE TABLE ProductImages (
        Id INT PRIMARY KEY IDENTITY(1,1),
        ProductId INT NOT NULL,
        ImageUrl NVARCHAR(500) NOT NULL,
        FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE
    );
END
GO

-- Seed Sample Products & Multiple Real Product Images
IF NOT EXISTS (SELECT 1 FROM Products)
BEGIN
    INSERT INTO Products (Name, Description, Price, ImageUrl)
    VALUES ('Wireless Headphones', 'Noise-cancelling over-ear headphones', 4999.00, '/images/products/headphones-front.jpg');
    DECLARE @HeadphonesId INT = SCOPE_IDENTITY();
    INSERT INTO ProductImages (ProductId, ImageUrl) VALUES
    (@HeadphonesId, '/images/products/headphones-front.jpg'),
    (@HeadphonesId, '/images/products/headphones-side.jpg'),
    (@HeadphonesId, '/images/products/headphones-case.jpg');

    INSERT INTO Products (Name, Description, Price, ImageUrl)
    VALUES ('Smart Watch Pro', 'AMOLED titanium fitness smartwatch with rotating crown', 8999.00, '/images/products/watch-front.jpg');
    DECLARE @WatchId INT = SCOPE_IDENTITY();
    INSERT INTO ProductImages (ProductId, ImageUrl) VALUES
    (@WatchId, '/images/products/watch-front.jpg'),
    (@WatchId, '/images/products/watch-side.jpg');

    INSERT INTO Products (Name, Description, Price, ImageUrl)
    VALUES ('Mechanical Keyboard 75%', 'Wireless aluminum keyboard with PBT keycaps and rotary knob', 5499.00, '/images/products/keyboard-top.jpg');
    DECLARE @KbId INT = SCOPE_IDENTITY();
    INSERT INTO ProductImages (ProductId, ImageUrl) VALUES
    (@KbId, '/images/products/keyboard-top.jpg'),
    (@KbId, '/images/products/keyboard-detail.jpg');
END
GO
