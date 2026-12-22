#Requires -Version 5.1
<#
.SYNOPSIS
  Installs NirmalaAstro on this PC: SQL Server LocalDB, NirmalaDB (schema+data), and the app.

.NOTES
  LocalDB is per-user. Only the LocalDB MSI is elevated. Database restore runs as the
  logged-in user so the app can open (localdb)\MSSQLLocalDB with Windows auth.
  App files go under %LOCALAPPDATA% so Program Files elevation is not required.
#>
[CmdletBinding()]
param(
    [string]$InstallRoot = "$env:LOCALAPPDATA\Programs\NirmalaAstro",
    [string]$DataRoot = "$env:LOCALAPPDATA\NirmalaAstro",
    [string]$ServerInstance = "(localdb)\MSSQLLocalDB",
    [string]$Database = "NirmalaDB",
    [switch]$SkipLocalDbInstall,
    [switch]$ForceRestore
)

$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path

function Test-IsAdmin {
    $id = [Security.Principal.WindowsIdentity]::GetCurrent()
    $p = New-Object Security.Principal.WindowsPrincipal($id)
    return $p.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

function Write-Step([string]$Message) {
    Write-Host ""
    Write-Host "==> $Message" -ForegroundColor Cyan
}

function Get-SqlLocalDbExe {
    $cmd = Get-Command SqlLocalDB.exe -ErrorAction SilentlyContinue
    if ($cmd) { return $cmd.Source }
    $candidates = @(
        "${env:ProgramFiles}\Microsoft SQL Server\170\Tools\Binn\SqlLocalDB.exe",
        "${env:ProgramFiles}\Microsoft SQL Server\160\Tools\Binn\SqlLocalDB.exe",
        "${env:ProgramFiles}\Microsoft SQL Server\150\Tools\Binn\SqlLocalDB.exe",
        "${env:ProgramFiles}\Microsoft SQL Server\140\Tools\Binn\SqlLocalDB.exe"
    )
    return ($candidates | Where-Object { Test-Path $_ } | Select-Object -First 1)
}

function Ensure-LocalDb {
    $exe = Get-SqlLocalDbExe
    if ($exe) {
        Write-Host "SqlLocalDB already present: $exe"
        $dir = Split-Path $exe
        if ($env:Path -notlike "*$dir*") { $env:Path = "$dir;$env:Path" }
        return
    }

    if ($SkipLocalDbInstall) {
        throw "SqlLocalDB.exe not found and -SkipLocalDbInstall was set."
    }

    $msi = Join-Path $here "redist\SqlLocalDB.msi"
    if (-not (Test-Path $msi)) {
        throw @"
SqlLocalDB.msi not found at:
  $msi

Run Build-Setup.ps1 on the build machine (downloads MSI into setup\redist),
or place SqlLocalDB.msi there manually (SQL Server 2022 Express LocalDB).
"@
    }

    Write-Host "Installing SQL Server LocalDB (Administrator prompt) ..."
    $log = Join-Path $env:TEMP "Nirmala-SqlLocalDB-install.log"
    $arg = "/i `"$msi`" /qn /norestart /L*v `"$log`" IACCEPTSQLLOCALDBLICENSETERMS=YES"
    $p = Start-Process -FilePath "msiexec.exe" -ArgumentList $arg -Verb RunAs -Wait -PassThru
    if ($null -eq $p) { throw "LocalDB install was cancelled or failed to start." }
    if ($p.ExitCode -ne 0 -and $p.ExitCode -ne 3010) {
        throw "SqlLocalDB MSI failed (exit $($p.ExitCode)). See $log"
    }

    Start-Sleep -Seconds 2
    $exe = Get-SqlLocalDbExe
    if (-not $exe) { throw "SqlLocalDB installed but SqlLocalDB.exe not found. Log: $log" }
    $env:Path = (Split-Path $exe) + ";" + $env:Path
}

function Start-LocalDbInstance {
    $exe = Get-SqlLocalDbExe
    if (-not $exe) { throw "SqlLocalDB.exe not on PATH." }
    Write-Host "Starting LocalDB instance MSSQLLocalDB for current user ..."
    & $exe create MSSQLLocalDB 2>$null | Out-Null
    & $exe start MSSQLLocalDB | Out-Host
}

function Get-SqlConnection([string]$Conn) {
    Add-Type -AssemblyName System.Data
    $c = New-Object System.Data.SqlClient.SqlConnection($Conn)
    $c.Open()
    return $c
}

function Invoke-Sql([System.Data.SqlClient.SqlConnection]$Conn, [string]$Sql, [int]$TimeoutSec = 600) {
    $cmd = $Conn.CreateCommand()
    $cmd.CommandText = $Sql
    $cmd.CommandTimeout = $TimeoutSec
    [void]$cmd.ExecuteNonQuery()
}

function Test-DatabaseExists([System.Data.SqlClient.SqlConnection]$Conn, [string]$Name) {
    $cmd = $Conn.CreateCommand()
    $cmd.CommandText = "SELECT CAST(CASE WHEN DB_ID(N'$Name') IS NULL THEN 0 ELSE 1 END AS INT)"
    return ([int]$cmd.ExecuteScalar() -eq 1)
}

function Restore-NirmalaDb {
    $bak = Join-Path $here "assets\NirmalaDB.bak"
    if (-not (Test-Path $bak)) {
        throw "Missing database backup: $bak (run Export-Database.ps1 / Build-Setup.ps1 first)."
    }

    $dataDir = Join-Path $DataRoot "Data"
    New-Item -ItemType Directory -Force -Path $dataDir | Out-Null
    $mdf = Join-Path $dataDir "NirmalaDB.mdf"
    $ldf = Join-Path $dataDir "NirmalaDB_log.ldf"

    $master = "Server=$ServerInstance;Integrated Security=True;Connect Timeout=30;"
    $conn = Get-SqlConnection $master
    try {
        $exists = Test-DatabaseExists $conn $Database
        if ($exists -and -not $ForceRestore) {
            Write-Host "Database $Database already exists. Skipping restore (use -ForceRestore to replace)."
            return
        }

        if ($exists) {
            Write-Host "Dropping existing $Database ..."
            Invoke-Sql $conn @"
ALTER DATABASE [$Database] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE [$Database];
"@
        }

        Write-Host "Restoring $Database from backup (schema + data) ..."
        $bakSql = $bak.Replace("'", "''")
        $mdfSql = $mdf.Replace("'", "''")
        $ldfSql = $ldf.Replace("'", "''")
        Invoke-Sql $conn @"
RESTORE DATABASE [$Database]
FROM DISK = N'$bakSql'
WITH REPLACE,
     MOVE N'NirmalaDB' TO N'$mdfSql',
     MOVE N'NirmalaDB_log' TO N'$ldfSql',
     RECOVERY;
"@
        Write-Host "Restore complete."
    }
    finally {
        $conn.Close()
        $conn.Dispose()
    }
}

function Install-AppFiles {
    $src = Join-Path $here "assets\app"
    if (-not (Test-Path $src)) {
        throw "Missing published app folder: $src (run Build-Setup.ps1 first)."
    }

    Write-Host "Copying app to $InstallRoot ..."
    New-Item -ItemType Directory -Force -Path $InstallRoot | Out-Null
    Copy-Item -Path (Join-Path $src "*") -Destination $InstallRoot -Recurse -Force

    $connXml = @"
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
  <connectionStrings>
    <add name="NirmalaDB"
         connectionString="Server=$ServerInstance;Database=$Database;Integrated Security=True;TrustServerCertificate=True;" />
  </connectionStrings>
</configuration>
"@
    foreach ($name in @("Nirmala.dll.config", "Nirmala.exe.config")) {
        $cfg = Join-Path $InstallRoot $name
        if (Test-Path $cfg) {
            Set-Content -Path $cfg -Value $connXml -Encoding UTF8
            Write-Host "Wrote connection string -> $cfg"
        }
    }
}

function New-AppShortcut {
    $exe = Join-Path $InstallRoot "Nirmala.exe"
    if (-not (Test-Path $exe)) {
        Write-Warning "Nirmala.exe not found at $exe — shortcut skipped."
        return
    }

    $programs = Join-Path $env:APPDATA "Microsoft\Windows\Start Menu\Programs\NirmalaAstro"
    New-Item -ItemType Directory -Force -Path $programs | Out-Null
    $lnkPath = Join-Path $programs "NirmalaAstro.lnk"

    $w = New-Object -ComObject WScript.Shell
    $lnk = $w.CreateShortcut($lnkPath)
    $lnk.TargetPath = $exe
    $lnk.WorkingDirectory = $InstallRoot
    $lnk.Description = "NirmalaAstro — Astrology Software"
    $ico = Get-ChildItem -Path $InstallRoot -Filter "*.ico" -Recurse -ErrorAction SilentlyContinue |
        Select-Object -First 1 -ExpandProperty FullName
    if ($ico) { $lnk.IconLocation = "$ico,0" }
    $lnk.Save()

    $desktop = [Environment]::GetFolderPath("Desktop")
    Copy-Item $lnkPath (Join-Path $desktop "NirmalaAstro.lnk") -Force
    Write-Host "Shortcuts created (Start Menu + Desktop)."
}

function Verify-Install {
    $master = "Server=$ServerInstance;Integrated Security=True;Connect Timeout=30;"
    $conn = Get-SqlConnection $master
    try {
        $cmd = $conn.CreateCommand()
        $cmd.CommandText = @"
USE [$Database];
SELECT
  (SELECT COUNT(*) FROM dbo.Place) AS PlaceRows,
  (SELECT COUNT(*) FROM dbo.Record_F_Natives) AS NativeRows,
  (SELECT COUNT(*) FROM sys.tables) AS TableCount;
"@
        $r = $cmd.ExecuteReader()
        if ($r.Read()) {
            Write-Host ("Verify: tables={0}, Place={1}, Record_F_Natives={2}" -f $r["TableCount"], $r["PlaceRows"], $r["NativeRows"])
        }
        $r.Close()
    }
    finally {
        $conn.Close()
        $conn.Dispose()
    }

    $exe = Join-Path $InstallRoot "Nirmala.exe"
    if (-not (Test-Path $exe)) { throw "Install incomplete: missing $exe" }
}

# --- main ---
if (Test-IsAdmin) {
    Write-Warning "Running as Administrator. LocalDB is per-user; prefer a normal user session so the DB is created for your login."
}

Write-Host "NirmalaAstro setup"
Write-Host "  InstallRoot : $InstallRoot"
Write-Host "  DataRoot    : $DataRoot"
Write-Host "  SQL         : $ServerInstance / $Database"

Write-Step "1/4 SQL Server LocalDB"
Ensure-LocalDb
Start-LocalDbInstance

Write-Step "2/4 Restore NirmalaDB (schema + data)"
Restore-NirmalaDb

Write-Step "3/4 Application files"
Install-AppFiles
New-AppShortcut

Write-Step "4/4 Verify"
Verify-Install

Write-Host ""
Write-Host "Install finished. Launch NirmalaAstro from the Desktop shortcut." -ForegroundColor Green
