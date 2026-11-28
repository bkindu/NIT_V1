# Niraml V2 UI gate. Usage: powershell -File tools/check-ui.ps1 [-UpdateBaseline]
param(
    [switch]$UpdateBaseline,
    [string]$Root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
)
$ErrorActionPreference = 'Stop'

$rules = @(
    @{ Id = 'G1'; Name = 'hard-coded colour';        Pattern = 'Color\.FromArgb|Color\.(Red|Blue|Green|Black|White|Gray|Yellow|Orange|Magenta|Navy)\b|ColorTranslator|SystemColors' },
    @{ Id = 'G2'; Name = 'hard-coded font';          Pattern = 'New\s+Font\(|"(Segoe UI|Consolas|Courier New|Arial|Tahoma|Calibri)"' },
    @{ Id = 'G3'; Name = 'absolute layout';          Pattern = '\.Location\s*=\s*New\s+Point|SizeType\.Absolute|\.SetBounds\(' },
    @{ Id = 'G4'; Name = 'old theme / system look';  Pattern = 'Theme\.TextPrimary|BorderStyle\.(FixedSingle|Fixed3D)|FlatStyle\.|MessageBox\.Show' },
    @{ Id = 'G5'; Name = 'blue wording';             Pattern = '(?i)\bblue\b' }
)
$exclude  = '\\(bin|obj|\.git|\.vs|packages|node_modules)\\|\\Theme\.vb$|\\ReportInk\.vb$'
$baseFile = Join-Path $PSScriptRoot 'ui-baseline.txt'

$counts = @{}
$detail = @{}
Get-ChildItem -Path $Root -Recurse -Filter *.vb -File |
    Where-Object { $_.FullName -notmatch $exclude } |
    ForEach-Object {
        $text = Get-Content -LiteralPath $_.FullName -Raw -ErrorAction SilentlyContinue
        if (-not $text) { return }
        $total = 0; $parts = @()
        foreach ($r in $rules) {
            $n = [regex]::Matches($text, $r.Pattern).Count
            if ($n -gt 0) { $total += $n; $parts += "$($r.Id)=$n" }
        }
        if ($total -gt 0) {
            $rel = $_.FullName.Substring($Root.Length).TrimStart('\', '/')
            $counts[$rel] = $total
            $detail[$rel] = ($parts -join ' ')
        }
    }

if ($UpdateBaseline) {
    $lines = $counts.GetEnumerator() | Sort-Object Name | ForEach-Object { "$($_.Name)|$($_.Value)" }
    Set-Content -LiteralPath $baseFile -Value $lines -Encoding UTF8
    Write-Host "Baseline written: $($counts.Count) legacy files, $(($counts.Values | Measure-Object -Sum).Sum) violations."
    exit 0
}

$baseline = @{}
if (Test-Path $baseFile) {
    Get-Content -LiteralPath $baseFile | Where-Object { $_ -match '\|' } | ForEach-Object {
        $p = $_ -split '\|', 2
        $baseline[$p[0]] = [int]$p[1]
    }
}

$fail = @()
foreach ($k in $counts.Keys | Sort-Object) {
    if (-not $baseline.ContainsKey($k)) {
        $fail += "NEW/MIGRATED FILE HAS VIOLATIONS  $k  ($($detail[$k]))"
    } elseif ($counts[$k] -gt $baseline[$k]) {
        $fail += "VIOLATIONS INCREASED  $k  $($baseline[$k]) -> $($counts[$k])  ($($detail[$k]))"
    }
}

$legacy = @($baseline.Keys | Where-Object { $counts.ContainsKey($_) }).Count
$fixed  = @($baseline.Keys | Where-Object { -not $counts.ContainsKey($_) }).Count
Write-Host "Legacy files still listed: $legacy | cleaned since baseline: $fixed (remove them with -UpdateBaseline)"

if ($fail.Count -gt 0) {
    $fail | ForEach-Object { Write-Host $_ -ForegroundColor Red }
    Write-Host "UI gate FAILED. Use Theme tokens and shared parts (see AGENTS.md)." -ForegroundColor Red
    exit 1
}
Write-Host "UI gate passed." -ForegroundColor Green
exit 0
