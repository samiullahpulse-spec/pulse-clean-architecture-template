<#
  One-time local development setup (Windows, SQL Server LocalDB). Runs automatically after
  "dotnet new pulse-api"; run it yourself if you skipped that step:

      powershell -ExecutionPolicy Bypass -File setup-dev.ps1

  1. Picks a free LocalDB database name: MyProjectDb, or MyProjectDb1, MyProjectDb2, ... when the
     name is already used, and writes it to src/MyProject.WebAPI/appsettings.Development.json.
  2. Stores a random JWT signing key in user-secrets (never in the repository).

  The script deletes itself when both steps succeed.
#>
$ErrorActionPreference = 'Stop'

$root = $PSScriptRoot
$webApi = Join-Path $root 'src/MyProject.WebAPI'
$settingsPath = Join-Path $webApi 'appsettings.Development.json'
$baseName = 'MyProjectDb'
$ok = $true

# ---- 1. Database name -------------------------------------------------------------------
$taken = @()
try {
    & sqllocaldb start MSSQLLocalDB 2>&1 | Out-Null
    $connection = New-Object System.Data.SqlClient.SqlConnection 'Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Connect Timeout=30'
    $connection.Open()
    $command = $connection.CreateCommand()
    $command.CommandText = 'SELECT name FROM sys.databases'
    $reader = $command.ExecuteReader()
    while ($reader.Read()) { $taken += $reader.GetString(0) }
    $connection.Close()
}
catch {
    Write-Warning "Could not read databases from LocalDB ($($_.Exception.Message)). Keeping '$baseName'."
    $ok = $false
}

function Test-DatabaseNameTaken([string] $name) {
    # Also check leftover files: LocalDB cannot create a database whose .mdf already exists.
    ($taken -contains $name) -or (Test-Path (Join-Path $env:USERPROFILE "$name.mdf"))
}

$dbName = $baseName
$number = 0
while (Test-DatabaseNameTaken $dbName) {
    $number++
    $dbName = "$baseName$number"
}

if ($dbName -ne $baseName) {
    $settings = [System.IO.File]::ReadAllText($settingsPath)
    $settings = $settings.Replace("Database=$baseName;", "Database=$dbName;")
    [System.IO.File]::WriteAllText($settingsPath, $settings, (New-Object System.Text.UTF8Encoding($false)))
    Write-Host "Database '$baseName' already exists in LocalDB, so this project uses '$dbName'."
}
else {
    Write-Host "Database name: $dbName"
}

# ---- 2. JWT signing key -----------------------------------------------------------------
try {
    $bytes = New-Object byte[] 48
    [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
    $key = [Convert]::ToBase64String($bytes)
    & dotnet user-secrets set 'Jwt:SecretKey' $key --project $webApi | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "dotnet user-secrets exited with code $LASTEXITCODE" }
    Write-Host 'JWT signing key stored in user-secrets.'
}
catch {
    Write-Warning "Could not store the JWT key ($($_.Exception.Message)). See README section 1."
    $ok = $false
}

if ($ok) {
    Remove-Item -LiteralPath $PSCommandPath -Force
    Write-Host 'Setup complete. Open the solution and press F5.'
}
