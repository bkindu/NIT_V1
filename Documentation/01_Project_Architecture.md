# 01 — Project architecture

## 1. Picture of the running program

```mermaid
flowchart TB
    subgraph host [Nirmala.exe]
        Main["Program.Main"]
        Bridge[ShellBridge]
        Calc["Modules: Control_Panel and the rest"]
        OldForms["Forms: aData_Entry, Atlas, Text_Ganit, ..."]
        DB[modDB]
    end
    subgraph ui [Nirmala.Ui.dll]
        Shell[MainShell]
        Views[Views]
        Theme[Theme]
        Pdb[PanchangDb and repositories]
    end
    Main --> Shell
    Main --> Bridge
    Shell -->|RunRequested| Main
    Bridge --> OldForms
    OldForms --> Calc
    Calc --> DB
    Views --> Pdb
    DB --> SQL[(NirmalaDB)]
    Pdb --> SQL
    Calc --> Txt[".\Text_Ganit.Txt"]
```

`Nirmala.vbproj` references `Nirmala.Ui.vbproj`. The UI project does not reference the calculation project. That is why the UI raises events and the host (`Nirmala\Program.vb`) performs the work. The UI cannot call `Control_Panel` directly.

## 2. Technology stack

| Item | Value in source |
|---|---|
| Language | VB.NET |
| UI | Windows Forms |
| Runtime | `net10.0-windows` in all three `.vbproj` files |
| Database client | `Microsoft.Data.SqlClient` |
| Config | `Nirmala\App.config`, copied to output as `Nirmala.dll.config` |
| Tests | xUnit |
| High DPI | Host uses `HighDpiMode.SystemAware`. `Nirmala.Ui\Program.vb` uses `PerMonitorV2`, but that `Main` is not the one that runs when Nirmala is the startup project |

`Nirmala` sets `<NoWarn>WFO1000</NoWarn>`. `Nirmala.Ui` sets `OptionStrict On`, `Nullable enable`.

## 3. Layer responsibilities

| Layer | Where | Does | Must not |
|---|---|---|---|
| Shell | `Nirmala.Ui\Shell\MainShell.vb` | Window, menus, which page is visible | Calculate planets |
| Views | `Nirmala.Ui\Views` | Collect input, show results | Write SQL |
| Shared controls | `Nirmala.Ui\UI` | Look and layout | Know birth data |
| Request | `Nirmala.Ui\Services\RunRequest.vb` | Carry field values to the host | Calculate |
| Bridge | `Nirmala\ShellBridge.vb` | Copy `RunRequest` onto the hidden `aData_Entry` and call `RunFromShell` | Redesign the screen |
| Legacy forms | `Nirmala\Forms` | Original clicks, still used underneath | Be the window the user sees, except Atlas and a few popups |
| Calculation modules | `Nirmala\Modules` | Astronomy, text report, some SQL | Paint the new shell |
| Chart helpers | `Nirmala\Chart` | Read printed text into house and strength objects | Replace the print text |
| Data access | `modDB`, `AdoRs`, `PanchangDb` | Open SQL Server | Format the window |
| Globals | `zVariables` | Shared state the old code expects (`sChoice`, `Tx`, `dPlt`, …) | Be treated as a clean model. Almost every calculation reads these |

There is no controller class and no service interface. `FileImportService` and `GanitPrintService` are ordinary classes.

## 4. Startup flow (verified in `Nirmala\Program.vb`)

1. `Application.SetHighDpiMode(HighDpiMode.SystemAware)`.
2. `Application.EnableVisualStyles()`.
3. Unhandled UI exceptions go to `OnThreadException`. Other exceptions go to `OnDomainException`. Both append to `%TEMP%\nirmala-run.log`. The UI thread also calls `MainShell.ShowStatus`.
4. `New Nirmala.Ui.MainShell()`. Its constructor loads places, builds the menu, and shows Detailed Horoscope.
5. `PanchangMath` is filled:
   - `Day` → `PanchangBridge.Read`
   - `HinduVaar` → `PanchangBridge.HinduVaar`
   - `Rule` → `PanchangBridge.RuleText`
   - `Lagna` → `PanchangBridge.LagnaText`
   - `Pooja` → `PanchangBridge.PoojaText`
6. Handlers:
   - `RunRequested` → `ShellBridge.Run`, then show the matching result.
   - `PrintRequested` → `ShowPreview` (`TextGanitPreviewForm`).
   - `LegacyTextRequested` → `ShellBridge.ShowBoundReport`.
   - `PlaceRequested` → `ShowAtlas`.
   - `ReportScreenChanged` → `ShellBridge.HideGanit`.
7. `Application.Run(shell)`.

`Nirmala.Ui\Program.vb` only runs `Application.Run(New MainShell())`. It does not attach those handlers. Use it only if you are looking at layout with no calculation.

## 5. Generate flow

`MainShell.Forward` sets the status to `Working...`, raises `RunRequested`, then sets `Ready`.

`ShellBridge.Run` switches on `request.Kind`:

| Kind | What runs |
|---|---|
| `ATLAS` | Shows `Atlas` |
| `MUHURAT` | `RunMuhurat` |
| `RESEARCH` / `RESEARCH_LIFE` | `RunResearch` |
| `PALMISTRY` / `PALM_REFILL` | `RunPalm` |
| `NUMEROLOGY` | `RunNumerology` |
| anything else | `RunEntry` |

`RunEntry` keeps one invisible `aData_Entry` (`ShowInTaskbar = False`, `Opacity = 0`). It checks the matching `Opt_*` radio, copies name, date, time, place, sex, language, and match fields, then calls `form.RunFromShell()`.

`aData_Entry` sets `sChoice` and calls `Control_Panel` in `a1Action_Plan.vb`.

`Control_Panel`:

1. Clears `Tx`, sets planet name arrays, calls `Basic_Astronomy_Calc`.
2. Opens `.\Text_Ganit.Txt` for output (VB `FileOpen` channel 1).
3. Branches on `sChoice` (see the module reference).
4. Closes the file and calls `WriteTextGanit(Tx)`.
5. Sets `sLastPanel = sChoice`.
6. For Kundli, Prashan, Lal Kitab, Detailed, and Medium it returns without showing the old `Text_Ganit` window. The host then shows the new result screen.
7. For other choices it still shows the old `Text_Ganit` form when that path is reached.

Each Detailed section is wrapped in `RunReportSection`. A failure writes `%TEMP%\nirmala-report.log` and throws `Section <name> failed`.

After a successful run, `Nirmala\Program.vb` stores bytes in `ReportShelf` and calls `ShowBoard`, `ShowNumerology`, `ShowMatchResult`, `ShowLalKitab`, `ShowPalmResult`, or `ApplyMuhuratReport`.

## 6. Authentication

Not implemented. No user table is read at startup. `Tools → Settings` is created in `MainShell.BuildMainMenu` and then `settings.Enabled = False`.

## 7. Database connection flow

`modDB.ConnectionString` (private) reads the file beside the executable:

- `Nirmala.dll.config`, or
- `Nirmala.exe.config`

It loads the XML and takes `connectionStrings/add` where `name="NirmalaDB"`. The value is cached in `_connectionString`.

`PanchangDb.ConnectionString` searches the base directory and the current directory for `Nirmala.dll.config`, `Nirmala.exe.config`, `Nirmala.Ui.dll.config`, and `App.config`, same name `NirmalaDB`.

Checked-in value in `Nirmala\App.config`:

`Server=(localdb)\MSSQLLocalDB;Database=NirmalaDB;Integrated Security=True;TrustServerCertificate=True;`

Four methods on `modDB`: `GetConnection`, `ExecuteQuery`, `ExecuteNonQuery`, `ExecuteScalar`. Parameters are `SqlParameter`. Queries are still written beside the forms and modules, not in a repository for the chart tables.

Panchang writes go through stored procedures named in `PanchangRepositories.vb` (`dbo.usp_import_batch_begin`, and the others listed in the database reference).

## 8. Error handling and logging

| Situation | Where it is handled | What the user sees |
|---|---|---|
| Unhandled UI exception | `Program.OnThreadException` | Status text. Full stack in `%TEMP%\nirmala-run.log` |
| Unhandled non-UI exception | `Program.OnDomainException` | Log only |
| One horoscope section throws | `RunReportSection` | Status via `sSectionFault`. Log `%TEMP%\nirmala-report.log` |
| Missing config | `modDB` / `PanchangDb` throw `Connection string NirmalaDB is missing from App.config.` | Becomes the unhandled path if nothing catches it |
| Place list fails at startup | `MainShell.New` empty `Catch` | Empty place list, window still opens |
| Validation on the new entry screen | Labels such as `_error` on the view | Inline text, when that view sets it |
| Old forms | `MsgBox` in the files listed in the troubleshooting guide | A classic dialog |

There is no logging framework (no Serilog, no `Trace` listener in the project file).

## 9. Configuration

| Setting | File | When to change it |
|---|---|---|
| SQL Server location and database name | `Nirmala\App.config` | The database is not on `(localdb)\MSSQLLocalDB` |
| Window icon | `Nirmala.vbproj` `ApplicationIcon` points at `Nirmala.Ui\Resources\Nirmala.ico` | You replace the icon file |
| Optional brand images | `Nirmala.Ui\Assets\Branding\nit.png` and `nit.ico` | Only if those files exist. The project copies them with `Condition="Exists(...)"` |

No `appsettings.json`. No environment-variable reader was found in `modDB` or `PanchangDb`.

## 10. When to edit which project

| Change | Edit | Leave alone |
|---|---|---|
| Colour, spacing, a label, a new input | `Nirmala.Ui` | `Modules` |
| A planet formula or report sentence | `Nirmala\Modules` | Theme |
| Which screen opens for a menu key | `MainShell.OnMenu` and `AppMenus` | Calculation |
| A new column on a chart table | `SQL\01_schema.sql` plus the module that reads it | Theme |
| Startup wiring | `Nirmala\Program.vb` | `Nirmala.Ui\Program.vb` unless you also want the UI-only entry |

## 11. Known structural problems (seen in source)

1. `SQL\05_panchang.sql` is corrupted in the middle. Running the whole file in SSMS will fail.
2. Two `Main` methods exist. Starting the wrong project skips calculation.
3. Global variables in `zVariables` are shared. A second Generate can overwrite the first chart’s numbers.
4. The hidden `aData_Entry` is still the real data-entry engine. Changing only the new screen does nothing until `ShellBridge` copies the new value onto the old control.
5. `DetailedHoroscopeEntryView` and `MatchMakingView` are not constructed anywhere. The live screens are `SharedHoroscopeEntryView` and `MatchMakingDashboardView`.
6. `docs\PROGRESS.md` says narrow print is 6.5 pt. `PrintSettings.NarrowPoint` in source is `6.75F`. Trust the constant.
