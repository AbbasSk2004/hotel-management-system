# 🏨 Hotel Management System

A comprehensive Windows Forms-based Hotel Management System built with C# and .NET 8.0, designed to streamline hotel operations including room management, customer management, booking system, employee management, and business analytics.

## 📋 Table of Contents

- [Features](#-features)
- [Screenshots](#-screenshots)
- [Technology Stack](#-technology-stack)
- [Prerequisites](#-prerequisites)
- [Installation](#-installation)
- [Database Setup](#-database-setup)
- [Usage](#-usage)
- [Project Structure](#-project-structure)
- [API Documentation](#-api-documentation)
- [Contributing](#-contributing)
- [License](#-license)
- [Contact](#-contact)

## ✨ Features

### 🔐 Authentication System
- **Dual Login System**: Separate interfaces for Administrators and Reception staff
- **Admin Access**: Full system access with hardcoded credentials (admin/admin)
- **Reception Access**: Database-driven authentication for staff members
- **Secure Login**: SQL parameterized queries to prevent injection attacks

### 🏠 Room Management
- **Complete CRUD Operations**: Create, Read, Update, Delete room records
- **Room Categories**: Standard, Deluxe, Suite, Executive, Presidential
- **Room Status Tracking**: Available, Occupied, Under Maintenance, Reserved
- **Room Sizes**: Single, Double, Triple, Quad, King, Queen
- **Dynamic Pricing**: Configurable room pricing system
- **Real-time Updates**: Instant data refresh after operations

### 👥 Customer Management
- **Customer Registration**: Complete customer profile management
- **Age Validation**: Minimum 18 years age requirement
- **Contact Information**: Name, email, phone, gender, date of birth
- **Data Validation**: Comprehensive form validation
- **Search & Filter**: Easy customer lookup and management

### 📅 Booking System
- **Room Booking**: Select available rooms and customers
- **Date Management**: Booking and checkout date selection
- **Automatic Pricing**: Dynamic cost calculation ($20 base + room price per day)
- **Room Status Updates**: Automatic room status changes
- **Booking Cancellation**: Cancel bookings with room status restoration
- **Conflict Prevention**: Prevents double booking

### 👨‍💼 Employee Management
- **Staff Database**: Complete employee information management
- **Role-based Access**: Different access levels for different staff
- **Profile Management**: Username, email, gender, password, contact details
- **Secure Storage**: Employee credentials stored in database

### 📊 Statistics Dashboard
- **Revenue Tracking**: Total revenue from all bookings
- **Customer Analytics**: Total customer count
- **Room Occupancy**: Available vs occupied room statistics
- **Employee Metrics**: Total staff count
- **Real-time Data**: Live statistics from database

## 🖼️ Screenshots

### Main Login Screen
![Main Login](screenshots/main-login.png)
*Clean and professional login selection interface*

### Room Management
![Room Management](screenshots/room-management.png)
*Comprehensive room management with data grid view*

### Booking System
![Booking System](screenshots/booking-system.png)
*Intuitive booking interface with date selection*

### Statistics Dashboard
![Statistics](screenshots/statistics.png)
*Real-time business analytics and metrics*

## 🛠️ Technology Stack

- **Framework**: .NET 8.0 Windows Forms
- **Database**: Microsoft SQL Server
- **Data Access**: Microsoft.Data.SqlClient
- **UI Framework**: Windows Forms
- **Language**: C# 12.0
- **IDE**: Visual Studio 2022

## 📋 Prerequisites

Before running this application, ensure you have:

- **Windows 10/11** (64-bit recommended)
- **.NET 8.0 Runtime** or **.NET 8.0 SDK**
- **Microsoft SQL Server** (2019 or later)
- **Visual Studio 2022** (for development)
- **SQL Server Management Studio** (for database setup)

## 🚀 Installation

### 1. Clone the Repository
```bash
git clone https://github.com/yourusername/hotel-management-system.git
cd hotel-management-system
```

### 2. Restore Dependencies
```bash
dotnet restore
```

### 3. Build the Application
```bash
dotnet build
```

### 4. Run the Application
```bash
dotnet run
```

## 🗄️ Database Setup

### 1. Create Database
```sql
CREATE DATABASE hoteldb;
```

### 2. Create Tables
```sql
-- Room Table
CREATE TABLE dbo.Room (
    RNum INT PRIMARY KEY,
    RType NVARCHAR(50) NOT NULL,
    RStatus NVARCHAR(50) NOT NULL,
    RSize NVARCHAR(50) NOT NULL,
    Price INT NOT NULL
);

-- Customer Table
CREATE TABLE dbo.Customer (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(100) NOT NULL,
    email NVARCHAR(100) NOT NULL,
    phone NVARCHAR(20) NOT NULL,
    gender NVARCHAR(10) NOT NULL,
    dob DATE NOT NULL
);

-- Employee Table
CREATE TABLE dbo.Emp (
    id INT IDENTITY(1,1) PRIMARY KEY,
    username NVARCHAR(50) NOT NULL,
    email NVARCHAR(100) NOT NULL,
    gender NVARCHAR(10) NOT NULL,
    password NVARCHAR(100) NOT NULL,
    phone NVARCHAR(20) NOT NULL,
    address NVARCHAR(200) NOT NULL
);

-- Booking Table
CREATE TABLE dbo.Booking (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    RNum INT NOT NULL,
    Cid INT NOT NULL,
    BDate DATE NOT NULL,
    EDate DATE NOT NULL,
    Cost DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (RNum) REFERENCES dbo.Room(RNum),
    FOREIGN KEY (Cid) REFERENCES dbo.Customer(id)
);
```

### 3. Insert Sample Data
```sql
-- Sample Rooms
INSERT INTO dbo.Room VALUES 
(101, 'Standard', 'Available', 'Single', 50),
(102, 'Deluxe', 'Available', 'Double', 80),
(103, 'Suite', 'Available', 'King', 120);

-- Sample Employee
INSERT INTO dbo.Emp VALUES 
('reception1', 'reception@hotel.com', 'Female', 'password123', '123-456-7890', '123 Main St');
```

### 4. Update Connection String
Update the connection string in all form files to match your SQL Server instance:
```csharp
private string connectionString = "Data Source=YOUR_SERVER;Initial Catalog=hoteldb;Integrated Security=True";
```

## 📖 Usage

### Administrator Login
1. Launch the application
2. Click "Administrator" button
3. Enter credentials: `admin` / `admin`
4. Access all system features

### Reception Login
1. Launch the application
2. Click "Reception" button
3. Enter employee credentials from database
4. Access booking and customer management features

### Managing Rooms
1. Navigate to Room Management
2. Fill in room details (Number, Type, Status, Size, Price)
3. Click "Add" to create new room
4. Select room from grid to edit or delete

### Creating Bookings
1. Navigate to Booking Management
2. Select available room and customer
3. Choose booking and checkout dates
4. Click "Fetch" to calculate cost
5. Click "Book" to confirm booking

### Viewing Statistics
1. Navigate to Statistics dashboard
2. View real-time business metrics
3. Monitor revenue, occupancy, and customer data

## 📁 Project Structure

```
Hotel_Management_System/
├── 📁 Forms/
│   ├── Form1.cs                 # Main login selection
│   ├── Admin.cs                 # Administrator login
│   ├── Reception.cs             # Reception staff login
│   ├── Room.cs                  # Room management
│   ├── Customer.cs              # Customer management
│   ├── Booking.cs               # Booking system
│   ├── Employee.cs              # Employee management
│   └── Statistic.cs             # Statistics dashboard
├── 📁 Resources/
│   ├── *.resx files             # Form resources
│   └── *.Designer.cs files      # Auto-generated UI code
├── Program.cs                   # Application entry point
├── Hotel_Management_System.csproj # Project file
└── README.md                    # This file
```

## 🔧 Configuration

### Connection String
Update the connection string in each form file:
```csharp
private string connectionString = "Data Source=YOUR_SERVER;Initial Catalog=hoteldb;Integrated Security=True";
```

### Admin Credentials
Default admin credentials are hardcoded:
- Username: `admin`
- Password: `admin`

### Pricing Configuration
Base booking price is set to $20 per day in `Booking.cs`:
```csharp
decimal totalCost = (20 + roomPrice) * days;
```

## 🐛 Troubleshooting

### Common Issues

1. **Database Connection Error**
   - Verify SQL Server is running
   - Check connection string
   - Ensure database exists

2. **Login Failed**
   - For admin: Use `admin`/`admin`
   - For reception: Check employee credentials in database

3. **Build Errors**
   - Ensure .NET 8.0 SDK is installed
   - Run `dotnet restore` before building

4. **Null Reference Warnings**
   - These are handled with null-conditional operators
   - Application will run without issues

## 🤝 Contributing

We welcome contributions! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

### Development Guidelines
- Follow C# coding conventions
- Add comments for complex logic
- Test all functionality before submitting
- Update documentation for new features

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 📞 Contact

- **Developer**: Your Name
- **Email**: your.email@example.com
- **GitHub**: [@yourusername](https://github.com/yourusername)
- **LinkedIn**: [Your LinkedIn Profile](https://linkedin.com/in/yourprofile)

## 🙏 Acknowledgments

- Microsoft for .NET Framework and Windows Forms
- SQL Server team for database support
- Open source community for inspiration and tools

## 📈 Future Enhancements

- [ ] Web-based interface
- [ ] Mobile app integration
- [ ] Advanced reporting features
- [ ] Payment processing integration
- [ ] Multi-language support
- [ ] Cloud database support
- [ ] Real-time notifications
- [ ] Advanced security features

---

⭐ **Star this repository if you found it helpful!**

📧 **Feel free to reach out with questions or suggestions!**
