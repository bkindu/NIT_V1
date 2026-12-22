#Requires -Version 5.1
<#
.SYNOPSIS
  Backs up the developer NirmalaDB (LocalDB) into setup\assets\NirmalaDB.bak.
#>
[CmdletBinding()]
param(
    [string]$ServerInstance = "(localdb)\MSSQLLocalDB",
    [string]$Database = "NirmalaDB",
    [string]$OutFile = ""
)

$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
if ([string]::IsNullOrWhiteSpace($OutFile)) {
    $OutFile = Join-Path $here "assets\NirmalaDB.bak"
}

$dir = Split-Path -Parent $OutFile
New-Item -ItemType Directory -Force -Path $dir | Out-Null

$sqlcmd = Get-Command sqlcmd -ErrorAction SilentlyContinue
if (-not $sqlcmd) {
    throw "sqlcmd not found. Install SQL Server Command Line Utilities or use a machine with LocalDB tools."
}

Write-Host "Backing up $Database from $ServerInstance -> $OutFile"
& sqlcmd -S $ServerInstance -Q "BACKUP DATABASE [$Database] TO DISK = N'$OutFile' WITH FORMAT, INIT, NAME = N'$Database full';" | Out-Host
if ($LASTEXITCODE -ne 0) { throw "BACKUP failed (exit $LASTEXITCODE)." }

$item = Get-Item $OutFile
Write-Host ("OK: {0:N1} MB" -f ($item.Length / 1MB))
