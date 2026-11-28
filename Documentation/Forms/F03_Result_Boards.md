# F03 — Result boards

These screens do not calculate. They display text and numbers that already exist.

## HoroscopeBoardView

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\HoroscopeBoardView.vb` |
| Opened by | `MainShell.ShowBoard` after Kundli or Prashan |
| Data | `HoroscopeBoard` from `BoardSnapshot.Capture` |
| Back | `BackRequested` → Prashan entry, or `ShowShared` for Kundli |

Layout built in `Build`:

```
ReportPage
 ├── ReportHeader   title, subject, Back to Entry, Export PDF, Print
 ├── SummaryStrip   Rashi, Nakshatra, Tithi, Yoga, Lagna
 ├── ReportSplit    Birth data | Calendarical terms
 ├── TopBand        chart, strength, life divisions
 ├── GrahaSection   graha grid
 ├── ReportSplit    Suryodya Kaalik Panchang | Hora and Ghat Chakram
 ├── CurrentSection Taatkalik Panchang (Element, Name, Bhukat, Bhogya)
 ├── ReportSplit    Miscellaneous | Planet number
 └── ReportFooter or _board.Footer
```

Print is enabled only when `ReportShelf.HasText(kind)`.

To change a section title, edit the string in `Build` or `PairSection`. To change a value, edit `BoardSnapshot` or the calculation that filled the global. Changing the label here does not recompute the planet.

Lagna Kundli is a square. Its on-screen size is the left column in `TopBand` (34%) capped by `NorthIndianChart.FitSquare` at `Theme.Px(Me, 380)`. Steps to make that diamond, the strength bars, or the birth-data rows larger are in [17_How_To_Resize_Report_Pieces.md](../17_How_To_Resize_Report_Pieces.md).

## MatchMakingDashboardView

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\MatchMakingDashboardView.vb` |
| Opened by | `ShowMatchResult` |
| Data | `MatchSheet` parsed from the report string |
| Edit | `EditRequested` → `ShowMatch` |
| Print | `PrintRequested` |
| Legacy text | `LegacyTextRequested` → old `Text_Ganit` window |

Charts use `NorthKundli` / drawn houses from the printed codes, not a second calculation. Some labels use `New Font("Courier New", 8.0F)` and `9.0F` inside this file. Those two sizes are local, not `Theme`.

## LalKitabVarshView

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\LalKitabVarshView.vb` |
| Opened by | `ShowLalKitab` |
| Data | `LalKitabReport.Read` |
| Back | `ShowShared(AppMenus.LalKey)` |

`Build` uses a `TableLayoutPanel` with absolute row heights 72 and 92, then percent rows 72 and 28, padding 16, 8, 16, 8. Those numbers are not `Theme.Px`. At 150% DPI the header row can feel short. If you change them, use `Theme.Px(Me, 72)` and check 100% and 150%.

Header subtitle in code starts as `Varsh Phal of Native` (see `Header()`).

## NumerologyDashboardView

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\NumerologyDashboardView.vb` |
| Opened by | `ShowNumerology` |
| Data | `NumerologyResult` from `NumerologyMath.Calculate` |
| Again | `AgainRequested` → numerology entry |
| Print | kind `NUMEROLOGY` |

Fields: `_sheet`, `_page` (`ReportPage`), `_tip`. The page is the shared report sheet: summary, name, letter tiles, pyramid, vowel and consonant readings, frequency bars, one life table. Tile colours: `Theme.VowelTile`, `Theme.ConsonantTile`, `Theme.NumberColor`.

`NumerologyTests.Dashboard_BuildsAtThreeWidths` builds the dashboard at three widths without showing a window.

## Shared report pieces

| Class | File | Use |
|---|---|---|
| `ReportPage` | `UI\Report\ReportPage.vb` | The one scroll |
| `ReportHeader` | `ReportHeader.vb` | Title and buttons |
| `ReportSection` | `ReportSection.vb` | A titled block |
| `SummaryStrip` | `SummaryStrip.vb` | The top facts |
| `KeyValueTable` | `KeyValueTable.vb` | Label and value cells |
| `ReportDataTable` | `ReportDataTable.vb` | Grid-like rows |
| `ReportSplit` | `ReportSplit.vb` | Two sections side by side |
| `ReportFooter` | `ReportFooter.vb` | Bottom line |
| `NoteBox` | `NoteBox.vb` | Empty or note text |
| `ProgressMeter` | `ProgressMeter.vb` | Bars |
| `NorthIndianChart` | `NorthIndianChart.vb` | Chart plus source text |
| `PyramidChart` | `PyramidChart.vb` | Numerology pyramid |
| `BarChart` | `BarChart.vb` | Frequency bars |

Empty values use `ReportText.Missing`, which is the string `No value returned` (`Nirmala.Ui\UI\Report\ReportText.vb`). `KeyValueTable.SetRows` calls `ReportText.Display`. A blank, `—`, `-`, or `--` counts as missing. The missing font is `Theme.ReportMissing` and the colour is `Theme.TextMuted`. Label columns are 46% and value columns are 54%. Each row is `Theme.Px` of 34.

## Test

| ID | Screen | Steps | Expected |
|---|---|---|---|
| RB-1 | Kundli | Generate a kundli | Board shows rashi, nakshatra, a chart, a graha table. One vertical scroll |
| RB-2 | Print off | Open board before a report exists | Print button disabled |
| RB-3 | Back | Back to Entry | Entry sheet, not a disposed error |
| RB-4 | Match | Generate match | Boy and girl charts on their own sides |
| RB-5 | Numerology | Enter a name and date, OK | Pyramid and counts match `NumerologyTests` for that name |
