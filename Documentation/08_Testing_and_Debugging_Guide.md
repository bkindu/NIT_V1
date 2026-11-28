# 08 — Testing and debugging guide

## Environment

| Need | What the project uses |
|---|---|
| OS | Windows |
| IDE | Visual Studio 2022 or later, with the .NET desktop workload, or the `dotnet` SDK that can build `net10.0-windows` |
| UI | Windows Forms, included with the desktop workload |
| Database | SQL Server LocalDB, database `NirmalaDB` |
| Script | `SQL\01_schema.sql` for chart tables. Panchang also needs the procedures in `SQL\05_panchang.sql` after that file is repaired |
| Packages | Restored from the `.vbproj` files. You do not hand-copy DLLs |
| Solution | `NirmalaAstro.slnx` |

Open the solution, right-click `Nirmala`, Set as Startup Project, press F5.

Command line, from `D:\Projects\NirmalaAstro`:

```
dotnet build NirmalaAstro.slnx
dotnet test Nirmala.Tests\Nirmala.Tests.vbproj
dotnet run --project Nirmala\Nirmala.vbproj
```

`dotnet run --project Nirmala.Ui\Nirmala.Ui.vbproj` opens the window without calculation. Use it only to look at layout.

Data files the exe expects beside the working directory:

- `Text_Ganit.Txt` (created by Generate)
- `PalmIndex.Txt` (palm list; the form loads `.\PalmIndex.Txt`)
- `Nirmala.dll.config` (copied from `App.config`)

## Automated tests

These do not click the window. They check parsers, numerology, chart geometry, and preview maths.

| Class | File |
|---|---|
| `ChartTests` | `Nirmala.Tests\ChartTests.vb` |
| `StrengthTests` | `StrengthTests.vb` |
| `NumerologyTests` | `NumerologyTests.vb` |
| `HoroscopeEntryModeTests` | `HoroscopeEntryModeTests.vb` |
| `MatchReportTests` | `MatchReportTests.vb` |
| `KundliDiagramTests` | `KundliDiagramTests.vb` |
| `PalmAndLalTests` | `PalmAndLalTests.vb` |
| `PanchangFileParserTests` | `PanchangFileParserTests.vb` |
| `PanchangRulesTests` | `PanchangRulesTests.vb` |
| `TextGanitPreviewTests` | `TextGanitPreviewTests.vb` |
| `DetailedGoldenGenerate` | `DetailedGoldenGenerate.vb` |
| `KundliRegressionTests` | `KundliRegressionTests.vb` + `KundliCompare.vb` |

`DetailedGoldenGenerate.WriteNativeDetailed` writes a report. Read the method before you treat a failure as a product bug. It may need the database and the golden file.

Kundli chart astronomy vs golden: `Documentation\18_Kundli_Regression_Harness.md` and `powershell -File tools/kundli-compare.ps1`.

## Manual tests by screen

Fill Actual Result and Status when you run them. This table is the plan, not a completed test log.

| Test Case ID | Form/Module | Test Scenario | Steps | Expected Result | Actual Result | Status |
|---|---|---|---|---|---|---|
| SM-1 | MainShell | Startup | F5 on Nirmala | Maximised window, Detailed entry, status Ready | | Not run for this document |
| SM-2 | MainShell | All 15 modules | Click each top item and each side item | The screen in the form index opens. No crash | | Not run |
| SM-3 | MainShell | Full screen | F11 twice | Maximised, then normal, then maximised | | Not run |
| SM-4 | MainShell | Help | F1 | Status text about entering birth details | | Not run |
| DE-1 | Shared entry | Normal detailed | Generate with Save no | Print enables. Text file written | | Not run |
| DE-2 | Shared entry | Empty name | Clear name, Generate | A visible error | | Not run |
| DE-3 | Shared entry | Bad date | `32.13.2020` | Rejected by `Chk_Validity_Dt` or the date box | | Not run |
| DE-4 | Shared entry | Save duplicate serial | Save yes with an existing SN | SQL error on status or a message. No silent success | | Not run |
| DE-5 | Shared entry | Keyboard | Tab through fields, Enter, Ctrl+Enter | Enter moves. Ctrl+Enter generates when valid | | Not run |
| DE-6 | Shared entry | Resize | Restore and maximise | Fields visible. One scroll | | Not run |
| KU-1 | Kundli | Generate | Kundli, Generate | `HoroscopeBoardView` with chart | | Not run |
| MA-1 | Match | Two people | Fill boy and girl, Generate | Dashboard. Sides not swapped | | Not run |
| PR-1 | Prashan | Generate and back | Generate, Back to Entry | Prashan fields still the ones you typed, or a fresh page if Swap disposed them. Swap creates a new page, so typed text is lost on Back unless you stored it. Expect a new Prashan page | | Not run |
| NU-1 | Numerology | Normal | Name and date, OK | Dashboard | | Not run |
| NU-2 | Numerology | Empty | OK with empty name | No blank dashboard | | Not run |
| PL-1 | Palmistry | Normal | Select lines, OK | Result and print | | Not run |
| PA-1 | Panchang | Database up | Open Panchang | Limbs or a clear error | | Not run |
| PA-2 | Panchang | Database down | Stop LocalDB, open Panchang | Not-connected style error | | Not run |
| MU-1 | Muhurat | Find | Find a muhurat | Text in the report box | | Not run |
| RS-1 | Research | Search | Run a yoga search | Rows or empty label | | Not run |
| SR-1 | Search | Find | Ctrl+O, search, OK | Entry sheet receives the hit | | Not run |
| AT-1 | Atlas | Edit place | Tools → Place database | Place loads. Close reloads the list | | Not run |
| PV-1 | Preview | Print | Generate, then Print | Preview dialog, Courier bold | | Not run |
| PV-2 | Preview | Before generate | Ctrl+P on a fresh Detailed page | `Generate a report first.` | | Not run |
| GR-1 | Graphology | Open | Graphology menu, Generate | Old graphology window | | Not run |
| BI-1 | Bio | Generate | Bio menu, Generate | Text file updated | | Not run |

UI alignment, high DPI, and a real printer were not executed while writing this guide. For DPI, set Windows display scale to 100%, then 150%, and repeat SM-1 and DE-6.

## Debugging in Visual Studio

### Break when Generate is clicked

1. Open `Nirmala.Ui\Views\SharedHoroscopeEntryView.vb`.
2. Click the left margin next to the first line inside `RunGenerate`. A red dot appears.
3. Press F5.
4. Click Generate.
5. Visual Studio stops on that line.

### Step commands

| Key | Meaning |
|---|---|
| F11 Step Into | Enter the function on this line. Use it on `ShellBridge.Run` when you want to see the copy onto `aData_Entry` |
| F10 Step Over | Run the function without going inside. Use it on `Basic_Astronomy_Calc` when you only care that it returns |
| Shift+F11 Step Out | Finish the current function and stop in the caller |
| F5 | Continue |

### See values

While stopped, hover `request.Name`, or open Autos / Locals. `sChoice` and `Tx` are globals. Type them in the Immediate window.

Call stack (Debug → Windows → Call Stack) for a Detailed generate should contain, from top to bottom, something like `Control_Panel`, `Cmd_OK_Click` or `RunFromShell`, `ShellBridge.Run`, the lambda in `Program.Main`, `MainShell.Forward`, `RunGenerate`. If `RunGenerate` is missing, the click never left the view.

### Find the handler for a button

New buttons are lambdas or `AddHandler` in the view's `Build` method. Search the button field name. Old buttons use `Handles cmdSave.Click` in the form `.vb` file. The designer does not store the click logic.

### Exceptions

- Status bar text and `%TEMP%\nirmala-run.log` for unhandled errors.
- `%TEMP%\nirmala-report.log` for `Section ... failed`.
- Debug → Windows → Exception Settings. Tick Common Language Runtime Exceptions if you want the debugger to stop on the original throw, not only on the outer `Section ... failed`.

### Database

Put a breakpoint on `modDB.ExecuteQuery` or on `PanchangDb.Procedure`. Look at `sql` or `command.CommandText` and `Parameters`. SQL Server Profiler or the LocalDB log is optional. The breakpoint is enough to see the statement.

### Which method runs for a menu item

Breakpoint `MainShell.OnMenu`. Inspect `e.Item.Key`. Then F11 into `ShowShared`, `ShowPanchang`, or whichever branch matches the key table in [04_Form_Wise_UI_UX_Reference.md](04_Form_Wise_UI_UX_Reference.md).

## Regression

After any change, run SM-1, the screen you edited, Print once, and `dotnet test`. Use [15_Regression_Test_Checklist.md](15_Regression_Test_Checklist.md).
