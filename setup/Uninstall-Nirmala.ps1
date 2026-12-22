#Requires -Version 5.1
<#
.SYNOPSIS
  Removes the NirmalaAstro application files and shortcuts.
  Does not uninstall SQL Server LocalDB. Database drop is optional.
#>
[CmdletBinding()]
param(
    [string]$InstallRoot = "$env:LOCALAPPDATA\Programs\NirmalaAstro",
    [string]$DataRoot = "$env:LOCALAPPDATA\NirmalaAstro",
    [string]$ServerInstance = "(localdb)\MSSQLLocalDB",
    [string]$Database = "NirmalaDB",
    [switch]$RemoveDatabase
)

$ErrorActionPreference = "Stop"

Write-Host "Removing shortcuts..."
@(
    (Join-Path $env:APPDATA "Microsoft\Windows\Start Menu\Programs\NirmalaAstro"),
    (Join-Path ([Environment]::GetFolderPath("Desktop")) "NirmalaAstro.lnk")
) | ForEach-Object {
    if (Test-Path $_) { Remove-Item $_ -Recurse -Force }
}

if (Test-Path $InstallRoot) {
    Write-Host "Removing $InstallRoot ..."
    Remove-Item $InstallRoot -Recurse -Force
}

if ($RemoveDatabase) {
    Write-Host "Dropping database $Database ..."
    Add-Type -AssemblyName System.Data
    $cs = "Server=$ServerInstance;Integrated Security=True;Connect Timeout=30;"
    $conn = New-Object System.Data.SqlClient.SqlConnection($cs)
    try {
        $conn.Open()
        $cmd = $conn.CreateCommand()
        $cmd.CommandText = @"
IF DB_ID(N'$Database') IS NOT NULL
BEGIN
  ALTER DATABASE [$Database] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
  DROP DATABASE [$Database];
END
"@
        $cmd.CommandTimeout = 120
        [void]$cmd.ExecuteNonQuery()
    }
    catch {
        Write-Warning "Could not drop database: $($_.Exception.Message)"
    }
    finally {
        if ($conn.State -ne "Closed") { $conn.Close() }
        $conn.Dispose()
    }

    if (Test-Path $DataRoot) {
        Write-Host "Removing $DataRoot ..."
        Remove-Item $DataRoot -Recurse -Force -ErrorAction SilentlyContinue
    }
}

Write-Host "Uninstall finished. LocalDB itself was left installed." -ForegroundColor Green
