#Requires -Version 5.1
<#
.SYNOPSIS
  MSI deferred custom action (elevated). Creates a shared LocalDB instance and restores NirmalaDB.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$BakPath,
    [Parameter(Mandatory = $true)]
    [string]$DataRoot,
    [string]$InstanceName = "Nirmala",
    [string]$ShareName = "Nirmala",
    [string]$Database = "NirmalaDB"
)

$ErrorActionPreference = "Stop"
$log = Join-Path $env:TEMP "NirmalaAstro-InstallDb.log"
function Log([string]$m) {
    $line = "{0:u} {1}" -f (Get-Date), $m
    Add-Content -Path $log -Value $line
}

# Shared instance connection: (localdb)\.\Nirmala
$ServerInstance = "(localdb)\.\$ShareName"

try {
    Log "InstallDb start. Bak=$BakPath DataRoot=$DataRoot Share=$ShareName"

    if (-not (Test-Path $BakPath)) { throw "Backup not found: $BakPath" }

    $exe = $null
    $cmd = Get-Command SqlLocalDB.exe -ErrorAction SilentlyContinue
    if ($cmd) { $exe = $cmd.Source }
    if (-not $exe) {
        foreach ($c in @(
            "${env:ProgramFiles}\Microsoft SQL Server\170\Tools\Binn\SqlLocalDB.exe",
            "${env:ProgramFiles}\Microsoft SQL Server\160\Tools\Binn\SqlLocalDB.exe",
            "${env:ProgramFiles}\Microsoft SQL Server\150\Tools\Binn\SqlLocalDB.exe"
        )) {
            if (Test-Path $c) { $exe = $c; break }
        }
    }
    if (-not $exe) {
        throw "SQL Server LocalDB is not installed. Use NirmalaAstroSetup.exe (bootstrapper)."
    }

    & $exe create $InstanceName 2>$null | Out-Null
    # Share so non-admin users can connect (requires elevation — we are elevated).
    & $exe share $InstanceName $ShareName 2>$null | Out-Null
    & $exe start $InstanceName | Out-Null
    Log "LocalDB shared instance ready: $ServerInstance via $exe"

    $dataDir = Join-Path $DataRoot "Data"
    New-Item -ItemType Directory -Force -Path $dataDir | Out-Null
    $mdf = Join-Path $dataDir "NirmalaDB.mdf"
    $ldf = Join-Path $dataDir "NirmalaDB_log.ldf"

    Add-Type -AssemblyName System.Data
    $cs = "Server=$ServerInstance;Integrated Security=True;Connect Timeout=60;"
    $conn = New-Object System.Data.SqlClient.SqlConnection($cs)
    $conn.Open()
    try {
        $check = $conn.CreateCommand()
        $check.CommandText = "SELECT CAST(CASE WHEN DB_ID(N'$Database') IS NULL THEN 0 ELSE 1 END AS INT)"
        $exists = ([int]$check.ExecuteScalar() -eq 1)
        if ($exists) {
            Log "Database $Database already exists — skip restore."
        }
        else {
            $bakSql = $BakPath.Replace("'", "''")
            $mdfSql = $mdf.Replace("'", "''")
            $ldfSql = $ldf.Replace("'", "''")
            $cmdRestore = $conn.CreateCommand()
            $cmdRestore.CommandTimeout = 600
            $cmdRestore.CommandText = @"
RESTORE DATABASE [$Database]
FROM DISK = N'$bakSql'
WITH REPLACE,
     MOVE N'NirmalaDB' TO N'$mdfSql',
     MOVE N'NirmalaDB_log' TO N'$ldfSql',
     RECOVERY;
"@
            [void]$cmdRestore.ExecuteNonQuery()
            Log "Restore complete."
        }
    }
    finally {
        $conn.Close()
        $conn.Dispose()
    }

    # Point installed app config at the shared instance
    $appDir = Split-Path -Parent $BakPath
    if ((Split-Path -Leaf $appDir) -eq "Data") { $appDir = Split-Path -Parent $appDir }
    foreach ($name in @("Nirmala.dll.config", "Nirmala.exe.config")) {
        $cfgPath = Join-Path $appDir $name
        if (Test-Path $cfgPath) {
            $xml = @"
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
  <connectionStrings>
    <add name="NirmalaDB"
         connectionString="Server=$ServerInstance;Database=$Database;Integrated Security=True;TrustServerCertificate=True;" />
  </connectionStrings>
</configuration>
"@
            Set-Content -Path $cfgPath -Value $xml -Encoding UTF8
            Log "Updated $cfgPath"
        }
    }

    # Shortcuts (Start Menu + Public Desktop) — created here to avoid MSI ICE43/57.
    $exePath = Join-Path $appDir "Nirmala.exe"
    if (Test-Path $exePath) {
        $w = New-Object -ComObject WScript.Shell
        $programs = Join-Path $env:ProgramData "Microsoft\Windows\Start Menu\Programs\NirmalaAstro"
        New-Item -ItemType Directory -Force -Path $programs | Out-Null
        $lnk = $w.CreateShortcut((Join-Path $programs "NirmalaAstro.lnk"))
        $lnk.TargetPath = $exePath
        $lnk.WorkingDirectory = $appDir
        $lnk.Description = "NirmalaAstro — Astrology Software"
        $lnk.Save()
        $publicDesktop = Join-Path $env:PUBLIC "Desktop\NirmalaAstro.lnk"
        Copy-Item (Join-Path $programs "NirmalaAstro.lnk") $publicDesktop -Force
        Log "Shortcuts created."
    }

    Log "InstallDb OK"
    exit 0
}
catch {
    Log "ERROR: $($_.Exception.Message)"
    exit 1603
}
