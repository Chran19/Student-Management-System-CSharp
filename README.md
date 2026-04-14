# Student Registration and Management System

A comprehensive Windows Forms Application built with C#.NET for managing student records, accounts, library transactions, exam results, and placement applications.

## Features

### 1. **Student Section**

- Register and manage student basic information
- Full Name, Date of Birth, Gender, Address, Contact Number, Email
- Course/Branch selection based on degree program
- Admission Date tracking
- Passport-size photograph upload and display
- Full CRUD operations (Create, Read, Update, Delete)

### 2. **Account Section**

- Manage student fees and financial records
- Track total fees, fees paid, and pending fees
- Automatic pending fees calculation
- Scholarship amount tracking
- Fine management with fine reason documentation
- Complete financial history for each student

### 3. **Library Section**

- Issue books to students
- Track book transactions with ISBN
- Automatic issue and return date logging
- Book status management (Issued, Returned, Lost, Damaged)
- Complete transaction history view

### 4. **Exam Cell Section**

- Store and display semester-wise academic results
- Subject-wise marks and grades entry
- Automatic grade calculation based on marks
- SGPA (Semester Grade Point Average) tracking
- CGPA (Cumulative Grade Point Average) tracking
- Comprehensive results management

### 5. **Placement Cell Section**

- Resume upload functionality (PDF format)
- Placement type selection (Campus Placement, Internship, Both)
- Interested companies and domains selection
- Application status tracking
- Resume history and management

## System Requirements

- **OS:** Windows 7 SP1 or later
- **.NET:** .NET 6.0 or later
- **Database:** SQL Server 2016 or later (or SQL Server Express)
- **RAM:** Minimum 2 GB
- **HDD:** Minimum 500 MB free space

## Installation Steps

### 1. Prerequisites

- Install [.NET 6.0 SDK or later](https://dotnet.microsoft.com/download)
- Install [SQL Server or SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- Install [Visual Studio 2022](https://visualstudio.microsoft.com/downloads/) (Community edition is free)

### 2. Clone/Download Project

```bash
git clone https://github.com/Chran19/Student-Management-System-CSharp.git
cd Graded_ass1
```

### 3. Database Setup

The application automatically creates the required database and tables on first run. Just ensure SQL Server is running with the default instance name "localhost".

### 4. Configuration

Edit `App.config` file to configure your database connection:

```xml
<!-- For Windows Authentication -->
<add key="ConnectionString" value="Server=localhost;Database=StudentManagementDB;Integrated Security=true;"/>

<!-- For SQL Server Authentication -->
<add key="ConnectionString" value="Server=localhost;Database=StudentManagementDB;User Id=sa;Password=YourPassword;"/>
```

## Building the Application

### Using Visual Studio

1. Open `StudentManagementSystem.csproj` in Visual Studio 2022
2. Restore NuGet packages: `dotnet restore`
3. Build the solution: `dotnet build`
4. Run the application: `dotnet run` or press F5

### Using Command Line

```bash
dotnet restore
dotnet build
dotnet run
```

## Creating Deployment (.exe)

### Method 1: Using Visual Studio (Recommended)

1. Open the project in Visual Studio 2022
2. Go to **Project → Publish...**
3. Select **Folder** as the publish target
4. Click **Finish** and then **Publish**
5. The .exe will be created in the published folder

### Method 2: Using Command Line

```bash
# Create self-contained executable
dotnet publish -c Release -r win-x64 --self-contained

# The executable will be in: bin/Release/net6.0-windows/win-x64/publish/StudentManagementSystem.exe
```

### Method 3: Create Installer with Advanced Installer (Optional)

You can use Advanced Installer, NSIS, or WiX to create a professional MSI installer for distribution.

## Running the Application

### From Visual Studio

- Press F5 or click the Run button

### From Command Line

```bash
dotnet run
```

### From Published Executable

- Navigate to the published folder and double-click `StudentManagementSystem.exe`

## Database Schema

### Tables Created:

1. **Students** - Student basic information
2. **Accounts** - Fee and financial information
3. **LibraryTransactions** - Book issue/return records
4. **ExamResults** - Academic results and grades
5. **PlacementApplications** - Placement application data

## Usage Guide

### Adding a Student

1. Go to **Student** tab
2. Fill in all required fields
3. Upload a photograph
4. Click **Save**

### Managing Fees

1. Go to **Account** tab
2. Select a student from the dropdown
3. Enter fees information
4. Click **Save**

### Issuing Books

1. Go to **Library** tab
2. Select a student
3. Enter book details
4. Click **Issue Book**

### Recording Exam Results

1. Go to **Exam Cell** tab
2. Select a student
3. Choose semester and enter subject marks
4. Grades are auto-calculated
5. Click **Save Result**

### Submitting Placement Application

1. Go to **Placement Cell** tab
2. Select a student
3. Upload resume (PDF)
4. Select placement type
5. Enter interested companies and domains
6. Click **Submit Application**

## Project Structure

```
Graded_ass1/
├── Program.cs                      # Application entry point
├── App.config                      # Configuration settings
├── StudentManagementSystem.csproj  # Project file
├── Data/
│   └── DatabaseConnection.cs       # Database connection class
├── Models/
│   └── Student.cs                  # Data models
├── UI/
│   ├── StudentUI.cs               # Student form UI
│   ├── AccountUI.cs               # Account form UI
│   ├── LibraryUI.cs               # Library form UI
│   ├── ExamCellUI.cs              # Exam cell form UI
│   └── PlacementCellUI.cs         # Placement cell form UI
├── Forms/
│   └── MainForm.cs                # Main application form
└── README.md                       # This file
```

## Troubleshooting

### Database Connection Error

- Ensure SQL Server is running
- Check connection string in App.config
- Verify database credentials

### Missing Controls

- Rebuild the solution
- Ensure .NET 6.0 or later is installed
- Delete bin/obj folders and rebuild

### Photo Upload Issues

- Ensure image format is supported (.jpg, .jpeg, .png, .bmp)
- Check file size is reasonable
- Ensure write permissions to the database

## Development Notes

- The application uses parametrized queries (basic SQL concatenation for demo; production should use SqlCommand parameters)
- Database is automatically initialized on first run
- All data is stored in SQL Server database
- Photo storage uses BLOB (Binary Large Object)

## Contributors

Graded Activity 2026

## License

This project is a student assignment. Use and modify for educational purposes.

## Support

For issues or questions, contact your course instructor.

---

**Version:** 1.0.0  
**Last Updated:** April 2026
