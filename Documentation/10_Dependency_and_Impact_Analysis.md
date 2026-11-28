# 10 — Dependency and impact analysis

## Project references

```mermaid
flowchart LR
    Tests[Nirmala.Tests] --> Nirmala
    Nirmala --> Ui[Nirmala.Ui]
```

`Nirmala.Ui` cannot call `Control_Panel`. `Nirmala` can call UI types (`MainShell`, `RunRequest`, `HoroscopeBoard`). A new reference from `Nirmala.Ui` back to `Nirmala` would be a circular project reference. Do not add it. Keep raising events.

## Shared services

| Piece | Consumers |
|---|---|
| `zVariables` | every calculation module |
| `modDB` | forms and modules that read chart tables |
| `PanchangDb` | all panchang repositories |
| `ReportShelf` | host, shell, every print button |
| `Theme` (`Nirmala.Ui`) | every new control |
| `PlaceCatalog` | shell startup, place fields |
| `Text_Ganit.Txt` | every report. One path. A new generate overwrites the file. `ReportShelf` is what keeps the previous module's bytes |

## Tables used by more than one feature

| Table | Features |
|---|---|
| `Place` | every screen with a place, Atlas |
| `Record_F_Natives` | save, search, research |
| `Plt9xHs12_Reading` | phalit, varsh phal, Lal Kitab |
| `Numerology_Reading` | numerology text, palmistry |
| `Brg_Reading`, `Upay` | phalit and palmistry |
| `MatchDet` | melapak inside Detailed, and match making |
| `Sign_Reading` | phalit and match |

## What breaks if you change the native record

There is no class named `Customer`. The person record is the table `Record_F_Natives` plus the fields on `aData_Entry` and `RunRequest`.

If you add a column or rename `Native_Name`:

| Area | File |
|---|---|
| Insert and update | `Nirmala\Forms\aData_Entry.vb` |
| Search dialog | `Nirmala.Ui\Views\SearchRecordForm.vb` |
| Old search form | `Nirmala\Forms\Record.vb` |
| Research queries | `Nirmala\Forms\YogResearch.vb` |
| Copy from screen to form | `Nirmala\ShellBridge.vb` |
| Request object | `Nirmala.Ui\Services\RunRequest.vb` |
| Entry fields | `SharedHoroscopeEntryView.vb` |
| Reports that print the name | modules that call `tt` with `sNativeName` |
| Schema script | a new SQL script, not only a comment |

`HoroscopeBoard` shows the name from the calculation globals, not by reading the table again. A column that nothing copies into `sNativeName` will not show on the board.

## What breaks if you change `sChoice`

`Control_Panel`, `aData_Entry` radio buttons, `ShellBridge.RunEntry`, `Program.vb` result branches, and `ReportShelf` keys. Treat the strings as a contract.

## What breaks if you change `Theme.Primary`

Every `ModernButton`, focus ring, and report label cell that uses `Primary`. Preview Courier text stays black unless `ColorName` changes. Atlas does not move if it still uses the old theme.

## What breaks if you change `AppMenus` keys

`OnMenu`, tests in `HoroscopeEntryModeTests.EntryRail_MatchesTheTopStrip`, and any `ChooseMode` call. Changing the display text is safe. Changing `detailed` to `full` is not, unless every comparison is updated.

## Screens that share controls

All new inputs share `ModernTextBox` and `ModernButton`. All report screens share `ReportPage`. Kundli, match, and Lal Kitab share `NorthKundli` or `NorthIndianChart`. A bug in `NorthKundli` shows on every chart.

## High-impact methods

| Method | If it breaks |
|---|---|
| `Control_Panel` | every horoscope |
| `Basic_Astronomy_Calc` | every chart after it |
| `tt` / `WriteTextGanit` | every text report |
| `ShellBridge.RunEntry` | every shared-sheet generate |
| `MainShell.Swap` | every navigation |
| `modDB.ConnectionString` | every SQL call |
| `ReportShelf.Keep` | print shows the wrong module's text |

## Safe edits

- A caption in one view.
- A tooltip.
- A test.
- Documentation.

## Unsafe edits without a full generate comparison

- Reordering `Control_Panel`.
- Changing `dRCN` or ayanamsa.
- Changing Windows-1252 to UTF-8 in only one of the write and read sites.
- Renaming a global array.
