-- Vulnerable E-Commerce DB Setup Script
-- Intentionally insecure schema and sample data

CREATE DATABASE VulnerableECommerce;
GO
USE VulnerableECommerce;
GO

-- Users table: plain text passwords, no constraints
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100),
    Password NVARCHAR(100), -- Plain text
    Role NVARCHAR(50)
);

-- Products table: no input validation, XSS possible in Description
CREATE TABLE Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100),
    Description NVARCHAR(MAX),
    Price DECIMAL(18,2)
);

-- Orders table: no foreign key constraints, no validation
CREATE TABLE Orders (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT,
    ProductId INT,
    Quantity INT,
    ShippingAddress NVARCHAR(200)
);

-- Sample data with XSS in product description
INSERT INTO Products (Name, Description, Price) VALUES
('Laptop', 'Fast laptop <script>alert("XSS")</script>', 999.99),
('Phone', 'Smartphone with <b>bold</b> features', 499.99);

-- Sample users with weak passwords
INSERT INTO Users (Username, Password, Role) VALUES
('admin', 'admin123', 'admin'),
('user', 'password', 'user');

-- Sample orders
INSERT INTO Orders (UserId, ProductId, Quantity, ShippingAddress) VALUES
(1, 1, 1, '123 Main St'),
(2, 2, 2, '456 Side Ave');
