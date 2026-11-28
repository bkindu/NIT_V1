# F04 — Panchang, muhurat finder, import, muhurat entry

## PanchangDashboardView

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\PanchangDashboardView.vb` |
| Title | Shell caption `Niraml V2 — Panchang Dashboard`. Header text `Panchang` |
| Opened by | `MainShell.ShowPanchang` |
| Opens | `MuhuratFinderView`, `PanchangImportView`, Atlas, print preview, back to Detailed |

```
ReportPage
 ├── ReportHeader _header
 ├── Filters: _date (ModernTextBox), _place (PlaceField)
 ├── _limbsSection "Five limbs of the day" → _limbs (Element, Name, Ends at)
 ├── ReportSplit: _timesSection "Sun and special times" | _termsSection "Calendar terms"
 ├── _chaturSection "Chatur-Ghatika"
 ├── _doshaSection "Dosha"
 ├── _monthSection
 └── ReportFooter
```

`_chip` is a label on the header area. `_snap` holds the day.

Events: `OpenFinder`, `OpenImport`, `PrintRequested`, `PlaceRequested`, `StatusChanged`, `BackRequested`.

Styling: sections use `ReportSection` and `Theme`. The date box is a `ModernTextBox`, not `ModernDatePicker`. Format follows what `LoadDay` parses. Tests accept several file formats; the box on screen is whatever `FormDefaults.Today()` writes.

### Change the five-limb columns

`_limbs.SetColumns(New String() {"Element", "Name", "Ends at"})` in `New`. Adding a column without filling it in `LoadDay` shows an empty cell.

## MuhuratFinderView

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\MuhuratFinderView.vb` |
| Caption | `Niraml V2 — Muhurat Finder` |
| Opened by | `ShowMuhuratFinder` from the panchang page |
| Back | `ShowPanchang` |

Fields: `_date`, `_place`, `_sunrise` (`CheckBox`, not `ModernCheckBox`), `_clock`, `_kinds` (`ListBox`), `_skip` (`CheckBox`), `_boy`, `_girl`, `_summary`, `_grid`, `_hits`.

`_sunrise` and `_skip` and `_kinds` are stock WinForms controls. Their colour will not follow `ModernCheckBox` until someone replaces them. That is a real inconsistency, not a theme token.

## PanchangImportView

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\PanchangImportView.vb` |
| Caption | `Niraml V2 — Data Import` |
| Opened by | `ShowPanchangImport` |
| Service | `FileImportService` |

Fields: `_place`, `_kind`, `_format`, `_delimiter`, `_encoding`, `_grid`, `_history`, `_import` (`ModernButton`).

`_grid` is the preview. `_history` is past batches. Both are `DataGridView`. Style them with the grid helper the view already calls (search `DataGridStyler` in this file). If it does not call `DataGridStyler.Apply` or `ThemedGrid`, the grid still looks like a default grid. Do not edit the designer; there is none.

## MuhuratView (the Muhurat menu item)

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\MuhuratView.vb` |
| Caption | `Niraml V2 — Data Entry Sheet` |
| Opened by | `ShowMuhurat` |
| Result | `ShowPrinted` fills `_report` |

Fields: `_language` (`SegmentedToggle`), `_eventType`, `_eventName`, `_start`, `_end`, `_place`, `_nakshatra`, `_tithi`, `_weekday`, `_morning`, `_afternoon`, `_evening`, `_night`, `_useBirth`, `_dataFile`, `_showTitle`, `_grid`, `_report` (`RichTextBox`, Courier New 10), `_count`, `_empty`.

`_report.Font = New Font("Courier New", 10.0F)` is local.

The old `Muhurat` form can still appear because `Control_Panel` shows it for `sChoice = "MUHURAT"`. If you see two muhurat windows, that is why.

## Test

| ID | Screen | Steps | Expected |
|---|---|---|---|
| PA-1 | Panchang | Open Panchang with the database up | Five limbs or a clear not-connected message. No crash |
| PA-2 | Empty database | Panchang tables missing | Message about connection or missing procedure, not a silent blank with no status |
| PA-3 | Finder | Open finder, pick a kind, search | Grid of hits or an empty explanation |
| PA-4 | Import bad date | Preview a row with an impossible day | Parser marks an error (`PanchangRulesTests.Parser_RejectsABadDate`) |
| PA-5 | Muhurat menu | Muhurat, Find | Printed text in `_report`. Note if the old Muhurat window also opens |
| PA-6 | Resize | Narrow the window | Report page scrolls vertically. Side menu remains usable |
