-- Script tạo bảng CustomerAccounts để lưu mật khẩu khách hàng
-- Chạy script này trong SQL Server Management Studio (SSMS)

USE LiteCommerceDB;
GO

-- Tạo bảng CustomerAccounts nếu chưa tồn tại
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CustomerAccounts')
BEGIN
    CREATE TABLE CustomerAccounts
    (
        CustomerID INT PRIMARY KEY,
        PasswordHash NVARCHAR(256) NOT NULL,
        LastChanged DATETIME NULL DEFAULT GETDATE(),
        FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
    );
    
    PRINT 'Bảng CustomerAccounts đã được tạo thành công.';
END
ELSE
BEGIN
    PRINT 'Bảng CustomerAccounts đã tồn tại.';
END
GO
