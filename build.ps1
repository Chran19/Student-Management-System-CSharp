# Student Management System - Build and Deployment Script
# PowerShell script to automate building and deploying the application

param(
    [string]$buildType = "Release",
    [string]$platform = "win-x64",
    [switch]$selfContained,
    [switch]$createInstaller = $false,
    [switch]$runTests = $true
)

# Color coding for output
function Write-Success {
    Write-Host $args -ForegroundColor Green
}

function Write-Error {
    Write-Host $args -ForegroundColor Red
}

function Write-Info {
    Write-Host $args -ForegroundColor Cyan
}

# Get current directory
$projectRoot = Get-Location
$projectName = "StudentManagementSystem"
$solutionFile = "$projectName.csproj"

Write-Info "========================================="
Write-Info "Student Management System Build Script"
Write-Info "========================================="
Write-Info ""

# Check if project file exists
if (-not (Test-Path $solutionFile)) {
    Write-Error "Error: Project file '$solutionFile' not found!"
    exit 1
}

Write-Info "Project Root: $projectRoot"
Write-Info "Build Type: $buildType"
Write-Info "Platform: $platform"

# Step 1: Clean previous builds
Write-Info ""
Write-Info "Step 1: Cleaning previous builds..."
if (Test-Path "bin") {
    Remove-Item "bin" -Recurse -Force
    Write-Success "✓ Cleaned bin folder"
}
if (Test-Path "obj") {
    Remove-Item "obj" -Recurse -Force
    Write-Success "✓ Cleaned obj folder"
}

# Step 2: Restore NuGet packages
Write-Info ""
Write-Info "Step 2: Restoring NuGet packages..."
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Error "✗ Failed to restore NuGet packages"
    exit 1
}
Write-Success "✓ NuGet packages restored"

# Step 3: Build the project
Write-Info ""
Write-Info "Step 3: Building project..."
dotnet build --configuration $buildType
if ($LASTEXITCODE -ne 0) {
    Write-Error "✗ Failed to build project"
    exit 1
}
Write-Success "✓ Project built successfully"

# Step 4: Run tests (optional)
if ($runTests) {
    Write-Info ""
    Write-Info "Step 4: Running tests..."
    Write-Info "(Note: Add test projects for automated testing)"
}

# Step 5: Publish application
Write-Info ""
Write-Info "Step 5: Publishing application..."

$publishArgs = @(
    "publish"
    "--configuration"
    $buildType
    "--runtime"
    $platform
)

if ($selfContained) {
    $publishArgs += "--self-contained"
    Write-Info "Creating self-contained executable (includes .NET runtime)"
} else {
    Write-Info "Creating framework-dependent executable"
}

dotnet @publishArgs
if ($LASTEXITCODE -ne 0) {
    Write-Error "✗ Failed to publish application"
    exit 1
}

$publishPath = "bin\$buildType\net6.0-windows\$platform\publish"
Write-Success "✓ Application published to: $publishPath"

# Step 6: Verify executable exists
Write-Info ""
Write-Info "Step 6: Verifying executable..."
$exePath = "$publishPath\$projectName.exe"
if (Test-Path $exePath) {
    $fileSize = (Get-Item $exePath).Length / 1MB
    Write-Success "✓ Executable created: $projectName.exe ($fileSize MB)"
} else {
    Write-Error "✗ Executable not found at $exePath"
    exit 1
}

# Step 7: Create deployment package
Write-Info ""
Write-Info "Step 7: Creating deployment package..."
$deployFolder = "$projectRoot\deploy"
if (Test-Path $deployFolder) {
    Remove-Item $deployFolder -Recurse -Force
}
New-Item -ItemType Directory -Path $deployFolder | Out-Null

# Copy published files
Copy-Item "$publishPath\*" -Destination $deployFolder -Recurse
Write-Success "✓ Deployment package created at: $deployFolder"

# Step 8: Copy README and documentation
Write-Info ""
Write-Info "Step 8: Adding documentation..."
if (Test-Path "README.md") {
    Copy-Item "README.md" -Destination $deployFolder
    Write-Success "✓ README.md copied"
}
if (Test-Path "DEPLOYMENT_GUIDE.md") {
    Copy-Item "DEPLOYMENT_GUIDE.md" -Destination $deployFolder
    Write-Success "✓ DEPLOYMENT_GUIDE.md copied"
}
if (Test-Path "App.config") {
    Copy-Item "App.config" -Destination $deployFolder
    Write-Success "✓ App.config copied"
}

# Step 9: Create deployment manifest
Write-Info ""
Write-Info "Step 9: Creating deployment manifest..."
$manifestContent = @"
Student Management System - Deployment Manifest
===============================================
Build Date: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
Build Type: $buildType
Platform: $platform
Self-Contained: $selfContained
.NET Version: 6.0 or later
Executable: $projectName.exe
Size: $fileSize MB
"@

$manifestContent | Out-File -FilePath "$deployFolder\MANIFEST.txt"
Write-Success "✓ Manifest created"

# Final summary
Write-Info ""
Write-Success "========================================="
Write-Success "Build and Deployment Complete!"
Write-Success "========================================="
Write-Info ""
Write-Info "Deployment Package Location: $deployFolder"
Write-Info "Executable: $deployFolder\$projectName.exe"
Write-Info ""
Write-Info "Next Steps:"
Write-Info "1. Test the application: & '$deployFolder\$projectName.exe'"
Write-Info "2. Distribute the 'deploy' folder to end users"
Write-Info "3. Users can run the .exe directly"
Write-Info ""

if ($createInstaller) {
    Write-Info "To create an MSI installer:"
    Write-Info "1. Install WiX Toolset"
    Write-Info "2. Create a .wxs file referencing the deploy folder"
    Write-Info "3. Build with: candle.exe -o obj\ file.wxs && light.exe -o setup.msi obj\file.wixobj"
}

Write-Success ""
Write-Success "Build process finished successfully!"
