-- Hotel Management System Database Setup Script
-- Run this script in SQL Server Management Studio to set up the database

-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'hoteldb')
BEGIN
    CREATE DATABASE hoteldb;
    PRINT 'Database hoteldb created successfully.';
END
ELSE
BEGIN
    PRINT 'Database hoteldb already exists.';
END
GO

USE hoteldb;
GO

-- Create Room Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Room]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Room] (
        [RNum] INT NOT NULL PRIMARY KEY,
        [RType] NVARCHAR(50) NOT NULL,
        [RStatus] NVARCHAR(50) NOT NULL,
        [RSize] NVARCHAR(50) NOT NULL,
        [Price] INT NOT NULL
    );
    PRINT 'Room table created successfully.';
END
ELSE
BEGIN
    PRINT 'Room table already exists.';
END
GO

-- Create Customer Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Customer]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Customer] (
        [id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [name] NVARCHAR(100) NOT NULL,
        [email] NVARCHAR(100) NOT NULL,
        [phone] NVARCHAR(20) NOT NULL,
        [gender] NVARCHAR(10) NOT NULL,
        [dob] DATE NOT NULL
    );
    PRINT 'Customer table created successfully.';
END
ELSE
BEGIN
    PRINT 'Customer table already exists.';
END
GO

-- Create Employee Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Emp]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Emp] (
        [id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [username] NVARCHAR(50) NOT NULL,
        [email] NVARCHAR(100) NOT NULL,
        [gender] NVARCHAR(10) NOT NULL,
        [password] NVARCHAR(100) NOT NULL,
        [phone] NVARCHAR(20) NOT NULL,
        [address] NVARCHAR(200) NOT NULL
    );
    PRINT 'Employee table created successfully.';
END
ELSE
BEGIN
    PRINT 'Employee table already exists.';
END
GO

-- Create Booking Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Booking]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Booking] (
        [ID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [RNum] INT NOT NULL,
        [Cid] INT NOT NULL,
        [BDate] DATE NOT NULL,
        [EDate] DATE NOT NULL,
        [Cost] DECIMAL(10,2) NOT NULL,
        CONSTRAINT [FK_Booking_Room] FOREIGN KEY ([RNum]) REFERENCES [dbo].[Room]([RNum]),
        CONSTRAINT [FK_Booking_Customer] FOREIGN KEY ([Cid]) REFERENCES [dbo].[Customer]([id])
    );
    PRINT 'Booking table created successfully.';
END
ELSE
BEGIN
    PRINT 'Booking table already exists.';
END
GO

-- Insert Sample Room Data
IF NOT EXISTS (SELECT * FROM [dbo].[Room] WHERE [RNum] = 101)
BEGIN
    INSERT INTO [dbo].[Room] ([RNum], [RType], [RStatus], [RSize], [Price]) VALUES
    (101, 'Standard', 'Available', 'Single', 50),
    (102, 'Standard', 'Available', 'Double', 70),
    (103, 'Deluxe', 'Available', 'King', 100),
    (104, 'Deluxe', 'Available', 'Queen', 90),
    (105, 'Suite', 'Available', 'King', 150),
    (106, 'Suite', 'Available', 'Queen', 140),
    (107, 'Executive', 'Available', 'King', 200),
    (108, 'Executive', 'Available', 'Queen', 180),
    (109, 'Presidential', 'Available', 'King', 300),
    (110, 'Presidential', 'Available', 'Queen', 280);
    PRINT 'Sample room data inserted successfully.';
END
ELSE
BEGIN
    PRINT 'Sample room data already exists.';
END
GO

-- Insert Sample Employee Data
IF NOT EXISTS (SELECT * FROM [dbo].[Emp] WHERE [username] = 'reception1')
BEGIN
    INSERT INTO [dbo].[Emp] ([username], [email], [gender], [password], [phone], [address]) VALUES
    ('reception1', 'reception1@hotel.com', 'Female', 'password123', '123-456-7890', '123 Main Street, City, State 12345'),
    ('reception2', 'reception2@hotel.com', 'Male', 'password456', '123-456-7891', '456 Oak Avenue, City, State 12345'),
    ('manager1', 'manager@hotel.com', 'Male', 'admin123', '123-456-7892', '789 Pine Road, City, State 12345');
    PRINT 'Sample employee data inserted successfully.';
END
ELSE
BEGIN
    PRINT 'Sample employee data already exists.';
END
GO

-- Insert Sample Customer Data
IF NOT EXISTS (SELECT * FROM [dbo].[Customer] WHERE [email] = 'john.doe@email.com')
BEGIN
    INSERT INTO [dbo].[Customer] ([name], [email], [phone], [gender], [dob]) VALUES
    ('John Doe', 'john.doe@email.com', '555-0101', 'Male', '1985-03-15'),
    ('Jane Smith', 'jane.smith@email.com', '555-0102', 'Female', '1990-07-22'),
    ('Mike Johnson', 'mike.johnson@email.com', '555-0103', 'Male', '1988-11-08'),
    ('Sarah Wilson', 'sarah.wilson@email.com', '555-0104', 'Female', '1992-05-30'),
    ('David Brown', 'david.brown@email.com', '555-0105', 'Male', '1987-09-12');
    PRINT 'Sample customer data inserted successfully.';
END
ELSE
BEGIN
    PRINT 'Sample customer data already exists.';
END
GO

-- Create Indexes for Better Performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Room_Status')
BEGIN
    CREATE INDEX IX_Room_Status ON [dbo].[Room] ([RStatus]);
    PRINT 'Index on Room.RStatus created successfully.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Booking_RNum')
BEGIN
    CREATE INDEX IX_Booking_RNum ON [dbo].[Booking] ([RNum]);
    PRINT 'Index on Booking.RNum created successfully.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Booking_Cid')
BEGIN
    CREATE INDEX IX_Booking_Cid ON [dbo].[Booking] ([Cid]);
    PRINT 'Index on Booking.Cid created successfully.';
END

-- Create Views for Common Queries
IF NOT EXISTS (SELECT * FROM sys.views WHERE name = 'vw_AvailableRooms')
BEGIN
    EXEC('CREATE VIEW vw_AvailableRooms AS
    SELECT RNum, RType, RSize, Price
    FROM [dbo].[Room]
    WHERE RStatus = ''Available''');
    PRINT 'View vw_AvailableRooms created successfully.';
END

IF NOT EXISTS (SELECT * FROM sys.views WHERE name = 'vw_BookingDetails')
BEGIN
    EXEC('CREATE VIEW vw_BookingDetails AS
    SELECT 
        b.ID,
        b.RNum,
        r.RType,
        r.RSize,
        c.name AS CustomerName,
        c.email AS CustomerEmail,
        b.BDate,
        b.EDate,
        b.Cost
    FROM [dbo].[Booking] b
    INNER JOIN [dbo].[Room] r ON b.RNum = r.RNum
    INNER JOIN [dbo].[Customer] c ON b.Cid = c.id');
    PRINT 'View vw_BookingDetails created successfully.';
END

-- Create Stored Procedures
IF NOT EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetRoomAvailability')
BEGIN
    EXEC('CREATE PROCEDURE sp_GetRoomAvailability
    @StartDate DATE,
    @EndDate DATE
    AS
    BEGIN
        SELECT r.RNum, r.RType, r.RSize, r.Price
        FROM [dbo].[Room] r
        WHERE r.RStatus = ''Available''
        AND r.RNum NOT IN (
            SELECT b.RNum
            FROM [dbo].[Booking] b
            WHERE (b.BDate <= @EndDate AND b.EDate >= @StartDate)
        );
    END');
    PRINT 'Stored procedure sp_GetRoomAvailability created successfully.';
END

-- Display Setup Summary
PRINT '';
PRINT '========================================';
PRINT 'Hotel Management System Database Setup';
PRINT '========================================';
PRINT 'Database: hoteldb';
PRINT 'Tables Created: Room, Customer, Emp, Booking';
PRINT 'Sample Data: Inserted';
PRINT 'Indexes: Created for performance';
PRINT 'Views: Created for common queries';
PRINT 'Stored Procedures: Created for room availability';
PRINT '';
PRINT 'Setup completed successfully!';
PRINT 'You can now run the Hotel Management System application.';
PRINT '';
PRINT 'Default Login Credentials:';
PRINT 'Admin: admin / admin';
PRINT 'Reception: reception1 / password123';
PRINT '========================================';
