# 00 — Project overview

## What this program does

Niraml V2 (project name Nirmala) is a Windows astrology program. A person types a name, date, time, and place. The program calculates planetary positions and writes a text horoscope. It can also do match-making, muhurat, panchang, numerology, palmistry, Lal Kitab, research, graphology, and bio-rhythms.

The old program was VB6 (`d:\NirmlaV2`, data file `Indu.mdb`). This repository is the VB.NET conversion. The calculation names (`Control_Panel`, `Cmd_OK`, `Txt_Name`, `sChoice`) were kept on purpose so the old behaviour stays findable.

## What you actually run

Open `NirmalaAstro.slnx`. Set the startup project to **Nirmala** (not Nirmala.Ui). Press F5.

`Nirmala\Program.vb` `Main` does four things:

1. Turns on high-DPI and visual styles.
2. Creates `Nirmala.Ui.MainShell` (the window).
3. Connects panchang maths through `PanchangBridge`.
4. Connects Generate / Print / Place through `ShellBridge`.

The window opens maximised on **Detailed Horoscope** (`MainShell.New` calls `ShowDetailed()`).

There is no login. Anyone who can start the program can use every screen.

## Projects in the solution

| Project | Path | Role | Framework |
|---|---|---|---|
| Nirmala | `Nirmala\Nirmala.vbproj` | Host process, calculations, old forms, database helper | .NET 10, WinForms, `OutputType` WinExe |
| Nirmala.Ui | `Nirmala.Ui\Nirmala.Ui.vbproj` | Current screens, theme, panchang data access | .NET 10, WinForms, Option Strict On |
| Nirmala.Tests | `Nirmala.Tests\Nirmala.Tests.vbproj` | xUnit tests | .NET 10 |

`NiramalUI_VB\` is an older UI experiment. It is **not** in `NirmalaAstro.slnx`. Do not edit it when you mean to change the running program.

## NuGet packages (from the project files)

| Project | Package | Version |
|---|---|---|
| Nirmala, Nirmala.Ui | Microsoft.Data.SqlClient | 7.1.1 |
| Nirmala.Tests | Microsoft.NET.Test.Sdk | 17.14.1 |
| Nirmala.Tests | xunit | 2.9.3 |
| Nirmala.Tests | xunit.runner.visualstudio | 3.1.4 |

No web framework, no Entity Framework, no dependency-injection container.

## Fifteen modules on the menu

Defined once in `Nirmala.Ui\Shell\AppNavigation.vb`, class `AppMenus.TopOrder`:

1. Detailed Horoscope (`detailed`)
2. Medium Horoscope (`medium`)
3. Kundli (`kundli`)
4. Varsh Phal (`varsh`)
5. Match Making (`match`)
6. Prashan Kundli (`prashan`)
7. Muhurat (`muhurat`)
8. Panchang (`panchang`)
9. Numerology (`numerology`)
10. Palmistry (`palmistry`)
11. Research (`research`)
12. Lal Kitab (`lal`)
13. Bio-Rhythms (`bio`)
14. Graphology (`graph`)
15. Search Record (`search`)

The top strip and the left rail use this same list. `MainShell.OnMenu` decides which screen opens. See [04_Form_Wise_UI_UX_Reference.md](04_Form_Wise_UI_UX_Reference.md).

## Where a report comes from

```mermaid
flowchart LR
    User[User clicks Generate] --> View[Screen builds RunRequest]
    View --> Shell[MainShell.Forward]
    Shell --> Host["Nirmala Program.vb handler"]
    Host --> Bridge[ShellBridge.Run]
    Bridge --> Entry[Hidden aData_Entry]
    Entry --> Panel[Control_Panel]
    Panel --> File["Text_Ganit.Txt and Tx"]
    File --> Shelf[ReportShelf]
    Shelf --> Result[Board, dashboard, or print preview]
```

Bio-rhythms and graphology do not use `SharedHoroscopeEntryView`. They use `DataEntryView`. Graphology’s reading is still produced by the old `Graphology` form, opened from `aData_Entry` when `sChoice` is `GRAPHOLOGY`.

## What this program does not have

Checked in source. Do not look for these:

- A login, user table, or role check.
- A web API or REST controller.
- Entity Framework models or DTOs as a separate layer. `RunRequest`, `HoroscopeBoard`, `PanchangSnapshot`, and similar classes are plain data holders.
- Stored procedures for the original 29 chart tables. Those tables are read with SQL text through `modDB`.
- A central `Theme.Mono` or `Theme.ReadingFont` property. `AGENTS.md` mentions them. `Nirmala.Ui\UI\Theme.vb` does not define them. Print uses `PrintSettings.ReportFontName` (`Courier New`). Palm readings pick `Kundli` or `Asees` inside `PalmistryResultView.ReadingFont`.
- `ConfirmDialog`. The new UI does not have that class. A few screens still call `MessageBox` (place dialog, shared entry, unused match view). Old forms call `MsgBox`.

## Database in one paragraph

Chart and reading data live in SQL Server database **NirmalaDB**, described by `SQL\01_schema.sql` (29 tables, no foreign keys). Panchang import data is meant to live in the same database, described by `SQL\05_panchang.sql`. That second script is **not safe to run as a whole**: from the line `CREATE OR ALTER PROCEDURE dbo.ROLE` it contains a pasted design prompt, then more SQL. See [07_Database_Reference.md](07_Database_Reference.md). `SQL\04_panchang_mysql.sql` is a MySQL copy. The running code (`PanchangDb`) opens SQL Server, not MySQL.
