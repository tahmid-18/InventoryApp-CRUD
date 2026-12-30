-- Run this whole script in SSMS (F5). Re-running it resets the data.
IF DB_ID('InventoryDB') IS NULL
    CREATE DATABASE InventoryDB;
GO
USE InventoryDB;
GO
DROP TABLE IF EXISTS Products;
DROP TABLE IF EXISTS Users;
GO
CREATE TABLE Users (
    UserID       INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash VARBINARY(32) NOT NULL,
    PasswordSalt VARBINARY(16) NOT NULL,
    CreatedAt    DATETIME      NOT NULL DEFAULT GETDATE()
);
CREATE TABLE Products (
    ProductID   INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    Category    NVARCHAR(50)  NOT NULL,
    Price       DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    Quantity    INT           NOT NULL CHECK (Quantity >= 0),
    Supplier    NVARCHAR(100) NOT NULL,
    DateAdded   DATETIME      NOT NULL DEFAULT GETDATE()
);
GO
INSERT INTO Products (ProductName, Category, Price, Quantity, Supplier) VALUES
(N'Wireless Mouse',      N'Electronics', 750.00,  40, N'Tech Source'),
(N'Mechanical Keyboard', N'Electronics', 3200.00, 15, N'Tech Source'),
(N'A4 Paper Ream',       N'Stationery',  480.00, 120, N'Paper House'),
(N'Office Chair',        N'Furniture',   6500.00,  8, N'Comfort Ltd'),
(N'Whiteboard Marker',   N'Stationery',  35.00,  300, N'Paper House');
GO
SELECT * FROM Products;
SELECT * FROM Users;
