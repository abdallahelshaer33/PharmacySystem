-- إنشاء قاعدة البيانات
CREATE DATABASE PharmacyDB;
GO

USE PharmacyDB;
GO

-- جدول المستخدمين
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100),
    Role NVARCHAR(50) -- Admin, Pharmacist, Cashier
);
GO

-- جدول الأدوية
CREATE TABLE Medicines (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(150) NOT NULL,
    GenericName NVARCHAR(150),
    Category NVARCHAR(100),
    Description NVARCHAR(500),
    ExpiryDate DATE,
    Price DECIMAL(10,2),
    Quantity INT DEFAULT 0,
    SupplierId INT,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- جدول الموردين
CREATE TABLE Suppliers (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(150) NOT NULL,
    Phone NVARCHAR(50),
    Email NVARCHAR(100),
    Address NVARCHAR(255)
);
GO

-- علاقة المورد مع الدواء
ALTER TABLE Medicines
ADD CONSTRAINT FK_Medicines_Suppliers FOREIGN KEY (SupplierId)
REFERENCES Suppliers(Id);
GO

-- جدول الفواتير (مبيعات)
CREATE TABLE Sales (
    Id INT PRIMARY KEY IDENTITY,
    SaleDate DATETIME DEFAULT GETDATE(),
    CustomerName NVARCHAR(100),
    TotalAmount DECIMAL(10,2),
    UserId INT
);
GO

-- تفاصيل كل صنف داخل الفاتورة
CREATE TABLE SaleItems (
    Id INT PRIMARY KEY IDENTITY,
    SaleId INT,
    MedicineId INT,
    Quantity INT,
    UnitPrice DECIMAL(10,2),
    FOREIGN KEY (SaleId) REFERENCES Sales(Id),
    FOREIGN KEY (MedicineId) REFERENCES Medicines(Id)
);
GO

-- جدول الشراء (المخزون الداخل)
CREATE TABLE Purchases (
    Id INT PRIMARY KEY IDENTITY,
    PurchaseDate DATETIME DEFAULT GETDATE(),
    SupplierId INT,
    TotalAmount DECIMAL(10,2),
    UserId INT,
    FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);
GO

-- تفاصيل الشراء (كل صنف تم إدخاله)
CREATE TABLE PurchaseItems (
    Id INT PRIMARY KEY IDENTITY,
    PurchaseId INT,
    MedicineId INT,
    Quantity INT,
    UnitCost DECIMAL(10,2),
    FOREIGN KEY (PurchaseId) REFERENCES Purchases(Id),
    FOREIGN KEY (MedicineId) REFERENCES Medicines(Id)
);
GO

-- جدول التنبيهات (اختياري للصلاحية أو نقص المخزون)
CREATE TABLE Alerts (
    Id INT PRIMARY KEY IDENTITY,
    Message NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE(),
    IsRead BIT DEFAULT 0
);
GO
