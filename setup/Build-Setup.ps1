#Requires -Version 5.1
<#
.SYNOPSIS
  Builds a shippable installer folder: published app + NirmalaDB.bak + SqlLocalDB.msi + zip.
#>
[CmdletBinding()]
param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [switch]$SkipPublish,
    [switch]$SkipBackup,
    [switch]$SkipLocalDbDownload,
    [switch]$SkipZip
)

$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$repo = Split-Path -Parent $here
$assets = Join-Path $here "assets"
$appOut = Join-Path $assets "app"
$redist = Join-Path $here "redist"
$proj = Join-Path $repo "Nirmala\Nirmala.vbproj"

New-Item -ItemType Directory -Force -Path $assets, $redist | Out-Null

Write-Host "==> Export database backup"
if (-not $SkipBackup) {
    & (Join-Path $here "Export-Database.ps1") -OutFile (Join-Path $assets "NirmalaDB.bak")
}

Write-Host "==> Publish app ($Configuration / $Runtime, self-contained)"
if (-not $SkipPublish) {
    if (Test-Path $appOut) { Remove-Item $appOut -Recurse -Force }
    New-Item -ItemType Directory -Force -Path $appOut | Out-Null
    & dotnet publish $proj `
        -c $Configuration `
        -r $Runtime `
        --self-contained true `
        -p:PublishSingleFile=false `
        -o $appOut
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed." }

    # Ensure config beside exe uses LocalDB
    $cfg = Join-Path $appOut "Nirmala.dll.config"
    if (-not (Test-Path $cfg)) {
        $cfg = Join-Path $appOut "Nirmala.exe.config"
    }
    if (Test-Path $cfg) {
        Write-Host "Published config: $cfg"
    }
}

Write-Host "==> SQL Server LocalDB redistributable"
$msi = Join-Path $redist "SqlLocalDB.msi"
# SQL Server 2022 Express LocalDB (x64). Refresh URL from Microsoft if download fails.
$localDbUrl = "https://download.microsoft.com/download/3/8/d/38de7036-2433-4207-8eae-06e247e17b25/SqlLocalDB.msi"
if (-not $SkipLocalDbDownload) {
    if (Test-Path $msi) {
        Write-Host "Already present: $msi"
    }
    else {
        Write-Host "Downloading SqlLocalDB.msi ..."
        try {
            [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
            Invoke-WebRequest -Uri $localDbUrl -OutFile $msi -UseBasicParsing
        }
        catch {
            Write-Warning "Download failed: $($_.Exception.Message)"
            Write-Warning "Place SqlLocalDB.msi manually in: $redist"
            Write-Warning "Get it from SQL Server 2022 Express Media (LocalDB) on Microsoft Download Center."
        }
    }
}

Write-Host "==> Stage README into package root"
Copy-Item (Join-Path $here "README.md") (Join-Path $here "README.md") -Force -ErrorAction SilentlyContinue

if (-not $SkipZip) {
    Write-Host "==> Create zip"
    $stamp = Get-Date -Format "yyyyMMdd"
    $zip = Join-Path $repo ("NirmalaAstro-Setup-{0}.zip" -f $stamp)
    if (Test-Path $zip) { Remove-Item $zip -Force }

    $stage = Join-Path $env:TEMP ("NirmalaAstro-Setup-stage-" + [guid]::NewGuid().ToString("N"))
    New-Item -ItemType Directory -Force -Path $stage | Out-Null
    try {
        Copy-Item (Join-Path $here "Install.cmd") $stage
        Copy-Item (Join-Path $here "Install-Nirmala.ps1") $stage
        Copy-Item (Join-Path $here "Uninstall-Nirmala.ps1") $stage
        Copy-Item (Join-Path $here "README.md") $stage
        Copy-Item (Join-Path $here "assets") (Join-Path $stage "assets") -Recurse
        if (Test-Path $redist) {
            Copy-Item $redist (Join-Path $stage "redist") -Recurse
        }
        Compress-Archive -Path (Join-Path $stage "*") -DestinationPath $zip -Force
    }
    finally {
        Remove-Item $stage -Recurse -Force -ErrorAction SilentlyContinue
    }
    Write-Host "Package: $zip" -ForegroundColor Green
}

Write-Host ""
Write-Host "Build-Setup done. On a target PC: unzip and run Install.cmd as the end user." -ForegroundColor Green
