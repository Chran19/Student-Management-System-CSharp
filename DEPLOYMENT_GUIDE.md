# Student Management System - Build & Deployment Guide

## Prerequisites Checklist

- [ ] .NET 6.0 SDK or later installed
- [ ] Visual Studio 2022 (Community/Professional/Enterprise)
- [ ] SQL Server 2016 or SQL Server Express installed
- [ ] Git installed (for version control)
- [ ] Administrative rights on your computer (for SQL Server)

## Step 1: Verify .NET Installation

Open PowerShell and run:

```powershell
dotnet --version
dotnet --list-runtimes
```

Expected output: .NET 6.0 or higher

## Step 2: Verify SQL Server Installation

1. Open SQL Server Management Studio (SSMS)
2. Verify the default instance is running
3. Default connection: localhost or (local)

## Step 3: Build the Application

### Option A: Using Visual Studio 2022 (Recommended)

1. Open `StudentManagementSystem.csproj` or `Graded_ass1.sln` in Visual Studio
2. Wait for NuGet package restore to complete
3. Select **Build → Build Solution** or press Ctrl+Shift+B
4. Verify build succeeds in Output window

### Option B: Using Command Line

```bash
# Navigate to project directory
cd C:\path\to\Graded_ass1

# Restore NuGet packages
dotnet restore

# Build the project
dotnet build

# Output will be in: bin\Debug\net6.0-windows
```

## Step 4: Test the Application

### Run from Visual Studio

- Press F5 or click Debug → Start Debugging
- Application will launch with debugger attached

### Run from Command Line

```bash
cd C:\path\to\Graded_ass1
dotnet run
```

### First Run Steps

1. Application will auto-create database "StudentManagementDB"
2. All required tables will be created automatically
3. You can immediately start entering student data

## Step 5: Create Release Build

```bash
# Build in Release configuration
dotnet build --configuration Release

# Output will be in: bin\Release\net6.0-windows
```

## Step 6: Create Deployment (.exe)

### Method 1: Publish as Self-Contained Executable (RECOMMENDED)

```bash
cd C:\path\to\Graded_ass1

# For 64-bit Windows (Most common)
dotnet publish -c Release -r win-x64 --self-contained

# Output: bin\Release\net6.0-windows\win-x64\publish\
# File: StudentManagementSystem.exe
```

### Method 2: Framework-Dependent Executable (Smaller size)

```bash
# .NET must be installed on target machine
dotnet publish -c Release -r win-x64

# Output: bin\Release\net6.0-windows\win-x64\publish\
```

### Method 3: Using Visual Studio Publish Wizard

1. Right-click project in Solution Explorer
2. Select "Publish..."
3. Choose "Folder" as publishing target
4. Configure publish settings:
   - Configuration: Release
   - Target Runtime: win-x64
   - Target Framework: net6.0-windows
   - Self-contained: Yes (for standalone .exe)
5. Click "Publish"
6. .exe will be in your publish folder

## Step 7: Prepare for Distribution

### After creating the .exe:

1. Copy the entire `publish` folder to a distribution package
2. Create a folder structure:

   ```
   StudentManagementSystem/
   ├── StudentManagementSystem.exe
   ├── (all dependencies)
   ├── README.txt
   ├── INSTALL.txt
   └── LICENSE.txt
   ```

3. Create installation instructions file (INSTALL.txt):

   ```
   INSTALLATION INSTRUCTIONS
   ========================

   1. Prerequisites:
      - Windows 7 SP1 or later
      - .NET 6.0 Desktop Runtime (if framework-dependent)
      - SQL Server with database

   2. Database Setup:
      - Ensure SQL Server is running
      - Application creates database automatically on first run

   3. First Launch:
      - Double-click StudentManagementSystem.exe
      - Allow database initialization
      - Application will create all required tables

   4. Configuration:
      - If using different SQL Server instance, edit App.config
      - Located in same directory as .exe
   ```

## Step 8: Create Windows Shortcut (Optional)

1. Right-click on StudentManagementSystem.exe
2. Select "Send to → Desktop (create shortcut)"
3. Name it "Student Management System"
4. Customize icon if desired

## Step 9: Create MSI Installer (Optional - Professional Deployment)

### Using WiX Toolset:

1. Install WiX Toolset v3.11 or later
2. Create WiX project for the published files
3. Configure installer settings (install location, shortcuts, etc.)
4. Build .msi installer
5. Distribute .msi for easy installation

### Alternative Tools:

- Advanced Installer (User-friendly GUI)
- NSIS (Nullsoft Scriptable Install System)
- Inno Setup

## Step 10: Quality Assurance Testing

### Pre-Distribution Checklist:

- [ ] Database connection successful
- [ ] All tabs load without errors
- [ ] Student registration works
- [ ] Photo upload functions
- [ ] Fee calculations correct
- [ ] Library transactions save
- [ ] Exam results display correctly
- [ ] Placement applications submit
- [ ] Data persists after application restart
- [ ] No console errors in debug output
- [ ] Application handles invalid inputs gracefully

## Deployment File Structure

Final deployment package should contain:

```
StudentManagementSystem_v1.0/
│
├── bin/
│   └── StudentManagementSystem.exe
│   └── (all runtime dependencies)
│
├── Documentation/
│   ├── README.md
│   ├── INSTALL.txt
│   ├── USER_GUIDE.txt
│   └── TROUBLESHOOTING.txt
│
└── Config/
    └── App.config (for custom SQL Server settings)
```

## Update the Database Connection String

### For Different SQL Servers:

Edit `App.config` in the directory with .exe:

**Local SQL Server (Default):**

```xml
<add key="ConnectionString" value="Server=localhost;Database=StudentManagementDB;Integrated Security=true;"/>
```

**Remote SQL Server:**

```xml
<add key="ConnectionString" value="Server=remote-server-ip;Database=StudentManagementDB;User Id=sa;Password=password;"/>
```

**Named Instance:**

```xml
<add key="ConnectionString" value="Server=localhost\SQLEXPRESS;Database=StudentManagementDB;Integrated Security=true;"/>
```

## Post-Deployment Verification

1. Run StudentManagementSystem.exe on target machine
2. Test each section (Student, Account, Library, etc.)
3. Add test data to each module
4. Verify database retention after restart
5. Check performance and responsiveness

## Troubleshooting Deployment Issues

### Issue: Application won't start

**Solution:** Ensure .NET 6.0 Desktop Runtime is installed

```powershell
# Check installed runtimes
dotnet --list-runtimes
```

### Issue: Database connection fails

**Solution:** Verify SQL Server is running and connection string is correct

```
1. Open SQL Server Configuration Manager
2. Ensure SQL Server service is running
3. Update connection string in App.config
```

### Issue: Missing dependencies

**Solution:** For framework-dependent .exe, ensure .NET 6.0 Desktop Runtime is installed on target machine

### Issue: File permissions denied

**Solution:** Run as Administrator or check folder write permissions

## Performance Optimization for Deployment

1. Build in Release mode for better performance
2. Use win-x64 for 64-bit systems (most modern systems)
3. Enable Tiered Compilation in App.config (optional)
4. Use self-contained deployment for maximum compatibility

## Version Updates

When updating the application:

1. Update version in StudentManagementSystem.csproj:

   ```xml
   <Version>1.0.1</Version>
   ```

2. Create new build and publish
3. Test thoroughly before distribution
4. Update release notes
5. Commit changes to Git

## Git Workflow for Deployments

```bash
# Tag release version
git tag -a v1.0 -m "Release version 1.0"

# Create release branch
git checkout -b release/v1.0

# Push to repository
git push origin master
git push origin --tags
```

## Support & Documentation

- Comprehensive README.md in project root
- Inline code comments for developers
- User guide for end users
- This deployment guide for administrators

---

**Last Updated:** April 2026  
**Version:** 1.0.0  
**Maintainer:** [Your Name]
