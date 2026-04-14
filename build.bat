@echo off
REM Student Management System - Build and Deployment Batch Script
REM This script automates building and deploying the application
REM Usage: build.bat [Release|Debug] [win-x64|win-x86]

setlocal enabledelayedexpansion

REM Set default values
set BUILD_TYPE=Release
set PLATFORM=win-x64
set PROJECT_NAME=StudentManagementSystem

REM Parse command line arguments
if not "%1"=="" set BUILD_TYPE=%1
if not "%2"=="" set PLATFORM=%2

echo.
echo =========================================
echo Student Management System Build Script
echo =========================================
echo.
echo Build Type: %BUILD_TYPE%
echo Platform: %PLATFORM%
echo.

REM Step 1: Clean previous builds
echo Step 1: Cleaning previous builds...
if exist bin (
    rmdir /s /q bin
    echo [OK] Cleaned bin folder
)
if exist obj (
    rmdir /s /q obj
    echo [OK] Cleaned obj folder
)

REM Step 2: Restore NuGet packages
echo.
echo Step 2: Restoring NuGet packages...
dotnet restore
if errorlevel 1 (
    echo [ERROR] Failed to restore NuGet packages
    pause
    exit /b 1
)
echo [OK] NuGet packages restored

REM Step 3: Build the project
echo.
echo Step 3: Building project...
dotnet build --configuration %BUILD_TYPE%
if errorlevel 1 (
    echo [ERROR] Failed to build project
    pause
    exit /b 1
)
echo [OK] Project built successfully

REM Step 4: Publish application
echo.
echo Step 4: Publishing application...
dotnet publish --configuration %BUILD_TYPE% --runtime %PLATFORM% --self-contained
if errorlevel 1 (
    echo [ERROR] Failed to publish application
    pause
    exit /b 1
)
echo [OK] Application published

REM Step 5: Verify executable
echo.
echo Step 5: Verifying executable...
set PUBLISH_PATH=bin\%BUILD_TYPE%\net6.0-windows\%PLATFORM%\publish
set EXE_PATH=%PUBLISH_PATH%\%PROJECT_NAME%.exe

if exist "%EXE_PATH%" (
    echo [OK] Executable created: %PROJECT_NAME%.exe
) else (
    echo [ERROR] Executable not found at %EXE_PATH%
    pause
    exit /b 1
)

REM Step 6: Create deployment package
echo.
echo Step 6: Creating deployment package...
if exist deploy (
    rmdir /s /q deploy
)
mkdir deploy
xcopy "%PUBLISH_PATH%\*" "deploy\" /E /I /Y > nul
echo [OK] Deployment package created

REM Step 7: Copy documentation
echo.
echo Step 7: Adding documentation...
if exist README.md (
    copy README.md deploy\ > nul
    echo [OK] README.md copied
)
if exist DEPLOYMENT_GUIDE.md (
    copy DEPLOYMENT_GUIDE.md deploy\ > nul
    echo [OK] DEPLOYMENT_GUIDE.md copied
)
if exist App.config (
    copy App.config deploy\ > nul
    echo [OK] App.config copied
)

REM Final summary
echo.
echo =========================================
echo Build and Deployment Complete!
echo =========================================
echo.
echo Deployment Package Location: deploy\
echo Executable: deploy\%PROJECT_NAME%.exe
echo.
echo Next Steps:
echo 1. Test: deploy\%PROJECT_NAME%.exe
echo 2. Distribute the 'deploy' folder
echo 3. Users can run the .exe directly
echo.
pause
