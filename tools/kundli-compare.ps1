# Runs kundli regression tests and opens the HTML compare report.
# Usage: powershell -NoProfile -File tools/kundli-compare.ps1

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

Write-Host "Building and running KundliRegressionTests..."
dotnet test "$root\Nirmala.Tests\Nirmala.Tests.vbproj" --filter "FullyQualifiedName~KundliRegressionTests" -o "$root\_testout"

$report = Join-Path $env:TEMP "nirmala-kundli-regression\patiala_1981_02_08\compare.html"
$json = Join-Path $env:TEMP "nirmala-kundli-regression\patiala_1981_02_08\new_snapshot.json"
Write-Host "Snapshot: $json"
Write-Host "Report:   $report"
if (Test-Path $report) {
    Start-Process $report
} else {
    Write-Host "Report not found — check test output for failures before export."
}
