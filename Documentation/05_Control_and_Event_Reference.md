# 05 — Control and event reference

New screens do not use the VB6 control names. Both names are listed when the bridge copies one onto the other.

## Shell events

| Event on `MainShell` | Raised by | Handled in `Nirmala\Program.vb` |
|---|---|---|
| `RunRequested` | `Forward` after a view raises it | `ShellBridge.Run` |
| `PrintRequested` | `ForwardPrint`, `PrintOpenReport`, muhurat preview | `ShowPreview` |
| `LegacyTextRequested` | Match dashboard | `ShellBridge.ShowBoundReport` |
| `PlaceRequested` | Place fields and Tools → Place database | `ShowAtlas` |
| `ReportScreenChanged` | `ApplyReport` | `ShellBridge.HideGanit` |

## Shared entry → old form

| New field | Old control | Event that matters |
|---|---|---|
| `_name` | `Txt_Name` | `RunGenerate` → `RunRequested` |
| `_father` | `Txt_FatherName` | same |
| `_born` | `Txt_Dt` | same |
| `_hour`, `_minute`, `_am`/`_pm` | `Txt_Time_Hr`, `Opt_AM`, `Opt_PM` | same |
| `_place` | `Cmb_Place` | `PlaceRequested` for Add/Edit |
| `_saveYes` | `Opt_SaveY` | only when kind is DETAILED |
| `_print` | none. Print is the new preview | `PrintRequested` |
| `_refill` | old refill behaviour via `RunRefill` | button click |
| Girl fields | `Txt_Name_F`, `Txt_Dt_F`, `Txt_Time_Hr_F`, `cmb_Place_F` | match generate |

`aData_Entry.Cmd_OK_Click` is the old click `RunFromShell` ends up in. You do not click `Cmd_OK` with the mouse in normal use.

## Buttons the user sees on the main window

| What you click | Where it is created | Method |
|---|---|---|
| A top module | `ModuleNavigationBar` | `MainShell.OnNav` |
| A left module | `SidebarMenu` | `MainShell.OnMenu` |
| File, Edit, View, Tools, Help | `BuildMainMenu` | lambdas in that method |
| Generate on the entry sheet | `SharedHoroscopeEntryView` | `RunGenerate` → `Generate` → `CurrentRequest` |
| Print on a report | `ReportHeader.AddButton` or `_print` | `PrintRequested` |
| Back to Entry | `HoroscopeBoardView.Build` | `BackRequested` |
| Import on the import page | `_import` | `FileImportService.Commit` |

## Old buttons that still run

| Control | Form | Handler |
|---|---|---|
| `Cmd_OK` | `aData_Entry` | `Cmd_OK_Click` |
| `cmdSave`, `cmdUpdate`, `cmdDelete`, `cmdAddPlace` | `Atlas` | the matching `*_Click` |
| `Cmd_OK` | `Muhurat` | `Cmd_OK_Click` |
| `Cmd_OK` | `Palmistry` | `Cmd_OK_Click` |
| `Cmd_OK` | `Graphology` | OK handler in `Graphology.vb` |
| `cmd_Display_Yogas` | `YogResearch` | `cmd_Display_Yogas_Click` |
| `cmd_Print` | `Text_Ganit` | `Cmd_Print_Click` |
| `Command1` | `Display` | `Command1_Click` |

## Grids

| Field | Screen | Styling |
|---|---|---|
| `_grid` | Research, Muhurat, Search, Import, Finder | `DataGridView`. Check the view for `DataGridStyler` |
| `_limbs` | Panchang | `ReportDataTable`, not a `DataGridView` |
| Graha table | Horoscope board | `ReportDataTable` with `MaroonHeader = True` on the current-panchang table |
| Planet grid on old Text_Ganit | `Text_Ganit.vb` | formatting event `ColorPlanetRow` |

## Dialogs

| Class | How it opens | Result |
|---|---|---|
| `SearchRecordForm` | `ShowDialog` | `DialogResult.OK` and `Chosen` |
| `TextGanitPreviewForm` | `ShowDialog` | print or cancel |
| `PlaceSelectionDialog` | from `PlaceField` | a place line. Uses `MessageBox` |
| `Atlas` | `Show` (not modal in `ShowAtlas`) | place table edited |

`ConfirmDialog` does not exist. Do not search for it as a runtime class.
