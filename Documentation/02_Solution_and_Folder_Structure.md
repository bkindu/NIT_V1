# 02 — Solution and folder structure

Solution file: `D:\Projects\NirmalaAstro\NirmalaAstro.slnx`.

```
NirmalaAstro.slnx
Nirmala\                  calculation host (startup you should use)
Nirmala.Ui\               screens
Nirmala.Tests\            xUnit
NiramalUI_VB\             not in the solution
SQL\                      scripts, not executed by the app
docs\                     older notes and pictures
Documentation\            this guide
tools\                    UI check script (see docs and AGENTS.md)
```

Build output appears under each project's `bin\` and `obj\`. Do not edit those. They are generated.

## Nirmala\ — when you open it

| Path | Purpose | Change it when | Avoid when |
|---|---|---|---|
| `Program.vb` | Starts the shell and connects events | Generate does not reach a result screen | You only want a new colour |
| `ShellBridge.vb` | Copies the new form onto old forms | A new field never arrives in the report | You are changing a formula |
| `App.config` | Connection string | The server or database name changes | You are tempted to commit a password |
| `Nirmala.vbproj` | Target framework, package, icon, embedded files | You add a content file the exe must carry | Casual edits. A bad edit stops the build |
| `NumerologyMath.vb` | Numbers for the numerology dashboard | The letter table or pyramid is wrong | You meant the old `pNumerology.vb` print text. Both exist |
| `BoardSnapshot.vb` | Builds `HoroscopeBoard` from calculation globals | The Kundli screen shows blank pairs | You are changing astronomy |
| `Forms\` | Old windows. Still executed under the shell | A legacy click is wrong | You want the visible layout. That is `Nirmala.Ui\Views` |
| `Modules\` | Calculations and `modDB` | A report line, date check, or SQL for chart data | UI spacing |
| `Chart\` | Parse printed charts into objects, strength bands | The drawn kundli or bars disagree with the text | The text itself. Fix the module that writes `Tx` |
| `UI\` | Older themed controls (`ThemedForm`, `Card`, `RoundButton`) | An old form that still uses them | The new shell. New screens use `Nirmala.Ui\UI` |
| `Resources\Image1.bmp` | Picture embedded for `Display` | The splash picture | Anything else |
| `Chart\StrengthText.json` | Embedded strength wording | Verdict sentences | Colours |

## Nirmala.Ui\ — when you open it

| Path | Purpose | Change it when | Avoid when |
|---|---|---|---|
| `Program.vb` | UI-only startup. No calculation | You are testing layout alone | You think this is the real app entry |
| `Shell\MainShell.vb` | Window, menus, page swap | A menu opens the wrong screen | Planet maths |
| `Shell\AppNavigation.vb` | The 15 module names and keys | You rename a menu item | You change a key without updating `OnMenu` |
| `Views\` | One class per screen | Fields, buttons, report layout | SQL text |
| `UI\Theme.vb` | Colours, fonts, spacing, DPI helper | A colour or font used by many screens | One label only. Prefer the view, or accept that Theme changes every screen |
| `UI\ChromeForm.vb` | Borderless window and title-bar host | Dragging or min/max/close breaks | Page content |
| `UI\Controls\` | Buttons, text boxes, sidebar, date box | How every input looks | One screen's caption |
| `UI\Report\` | Report sheet pieces | Kundli, panchang, or numerology report layout | Entry fields |
| `UI\Forms\FormGrid.vb` | 12-column field grid | Entry alignment | Report tables |
| `Panchang\` | Day panchang, muhurat search, import | Import or the panchang dashboard | Horoscope pages |
| `Services\` | `RunRequest`, place list, report shelf, match and lal parsers | A value is dropped between screen and calculation | Painting |
| `Preview\` | Text Ganit preview, paper, PDF | Print margins, font fit, page range | The words of the horoscope |
| `Resources\` | `Nirmala.ico`, logo png files, embedded | The seal | Calculation |
| `Assets\Branding\` | Optional `nit.png` / `nit.ico` | You have a replacement seal | The files are absent. The project already skips missing files |

## Nirmala.Tests\

| File | What it locks |
|---|---|
| `ChartTests.vb` | House order and degree carry |
| `StrengthTests.vb` | 33 / 50 strength bands |
| `NumerologyTests.vb` | Letter values and empty-name rejection |
| `HoroscopeEntryModeTests.vb` | Which extra fields each mode shows, and that the rail matches the top strip |
| `MatchReportTests.vb` | Boy and girl stay on their own sides of the parsed report |
| `KundliDiagramTests.vb` | Planets land in the printed houses |
| `PalmAndLalTests.vb` | Palm codes and Lal Kitab chart split |
| `PanchangFileParserTests.vb` | Sunrise file dates, including `1-03-2026` |
| `PanchangRulesTests.vb` | Startup stays Detailed, Rahu kaal, bad dates |
| `TextGanitPreviewTests.vb` | Page range, margins, Courier fit |
| `DetailedGoldenGenerate.vb` | Writes a native detailed report. Not a silent unit check |
| `Golden\Text_Ganit.TXT` | Comparison file copied to the test output |

## SQL\

| File | Meaning |
|---|---|
| `01_schema.sql` | Creates `NirmalaDB` if missing, then 29 tables if missing |
| `02_migrate.sql` | Data move from Access. Not re-read line by line for this guide |
| `03_verify.sql` | Row-count check. Creates a temp table `#Actual` |
| `04_panchang_mysql.sql` | MySQL variant. The app does not open MySQL |
| `05_panchang.sql` | SQL Server panchang tables and procedures. Corrupted mid-file |

## docs\

`LEGACY_INDEX.md` maps each VB6 file to a VB.NET file. `PROGRESS.md` is a diary. `ui-migration.md` is the UI queue. `ui-reference\` holds png mockups. Read them for history. Behaviour in this guide was checked against `.vb` and `.sql` files.

## Forms and views that exist

Live screens (constructed by `MainShell` or `Program.vb`):

- `MainShell`, `SharedHoroscopeEntryView`, `DataEntryView`, `PrashanKundliView`, `MuhuratView`, `PanchangDashboardView`, `MuhuratFinderView`, `PanchangImportView`, `ResearchToolView`, `PalmistryView`, `PalmistryResultView`, `NumerologyEntryView`, `NumerologyDashboardView`, `HoroscopeBoardView`, `MatchMakingDashboardView`, `LalKitabVarshView`, `SearchRecordForm`, `TextGanitPreviewForm`, `PlaceSelectionDialog`, `Atlas` (from the host).

Present in source, not constructed by a search for `New DetailedHoroscopeEntryView` or `New MatchMakingView`:

- `DetailedHoroscopeEntryView`
- `MatchMakingView`

Old forms in `Nirmala\Forms`: `aData_Entry`, `mdi_Nirmala`, `Atlas`, `Record`, `Text_Phalit`, `Text_Ganit`, `Muhurat`, `Palmistry`, `Graphology`, `YogResearch`, `Display`.

`mdi_Nirmala` is not the window `Program.Main` shows. The visible window is `MainShell`.
