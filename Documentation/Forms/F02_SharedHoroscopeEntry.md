# F02 — Shared horoscope entry

This one class is the data-entry sheet for six menu items. The mode string decides which extra fields are enabled.

## Form details

| Item | Value |
|---|---|
| Class | `SharedHoroscopeEntryView` |
| File | `Nirmala.Ui\Views\SharedHoroscopeEntryView.vb` |
| Base | `UserControl` |
| Designer | none. Layout is built in code |
| Title | The shell caption stays `Niraml V2 — Data Entry Sheet` |
| Opened by | `MainShell.ShowShared` |
| Opens | Search (event), Atlas (place event), calculation (run event), print preview (print event) |
| Related | `ShellBridge.RunEntry`, `aData_Entry`, `FormGrid`, `CardPanel`, `PlaceField` |

Constructors: `New(places)` and `New(places, mode)`.

## Modes

| Mode key | What the user is doing | `RunRequest.Kind` you should expect |
|---|---|---|
| `detailed` | Full horoscope, optional save | `DETAILED` |
| `medium` | Shorter horoscope | `MEDIUM` |
| `kundli` | Chart only | `KUNDALI` |
| `varsh` | Yearly chart. Year box is `_year` | `VARSH` |
| `match` | Boy plus girl | `MATCH_MAKING` |
| `lal` | Lal Kitab janam or varsh | `LALKITAB` |

`ChooseMode` is public. The top nav calls it when the shared sheet is already open, so the page is not destroyed.

`HoroscopeEntryModeTests` checks that each mode keeps its own extra section and that Kundli shows only its own extras. Read that test before hiding a field.

## Layout

```
SharedHoroscopeEntryView
 ├── header actions: _refill, _refresh, _print
 ├── _columns (TableLayoutPanel)
 │    ├── _birthCard (CardPanel)
 │    │    └── _birthGrid (FormGrid, 12 columns)
 │    │         ├── _name, _father (in _fatherHost)
 │    │         ├── _born, _hour, _minute, _am, _pm
 │    │         ├── _male, _femaleSex
 │    │         ├── _place (PlaceField)
 │    │         ├── _year (_yearHost), _language (_languageHost)
 │    │         ├── _lalJanam, _lalVarsh (_lalHost)
 │    │         ├── _serial (_serialHost), _saveYes, _saveNo (_saveHost)
 │    │         ├── _notes (_notesHost)
 │    │         ├── _temp, _dataFile, _showTitle, _prashan
 │    │         └── _error, _saveState
 │    ├── _topicCard   list of _topics checkboxes
 │    └── _femaleCard  girl fields, match mode
 └── _middle (Panel)
```

`FieldHost` and `ReportModeButton` are friend classes at the bottom of the same file. `FieldHost` is how a whole labelled field is shown or hidden per mode.

## Control reference

Names are the private fields. They are not `txtName` style. The old names live on `aData_Entry`.

| Field | Type | Purpose | Wired to old control by ShellBridge |
|---|---|---|---|
| `_name` | `ModernTextBox` | Native name | `Txt_Name` |
| `_father` | `ModernTextBox` | Father name | `Txt_FatherName` |
| `_born` | `ModernDatePicker` | Birth date | `Txt_Dt` |
| `_hour` | `ModernComboBox` | Hour | part of `Txt_Time_Hr` |
| `_minute` | `ModernComboBox` | Minute | part of `Txt_Time_Hr` |
| `_am`, `_pm` | `ModernRadioButton` | Morning or afternoon | `Opt_AM`, `Opt_PM` |
| `_male`, `_femaleSex` | `ModernRadioButton` | Sex | `Opt_Male`, `Opt_Female` |
| `_place` | `PlaceField` | Place line | `Cmb_Place` |
| `_year` | `ModernTextBox` | Varsh year, sent as `Nick` | `Txt_NickName` when kind is VARSH |
| `_language` | `SegmentedToggle` | Hindi, Punjabi, English | `Opt_Font_H`, `Opt_Font_P`, `Opt_Font_E` |
| `_prashan` | `ModernCheckBox` | Special / prashan flag | `Chk_Prashan_Kundli` |
| `_lalJanam`, `_lalVarsh` | `ModernRadioButton` | Which Lal chart | `Opt_LalKitabJanam`, `Opt_LalKitabVarsh` |
| `_serial` | `ModernTextBox` | Record serial | `Txt_SN` |
| `_notes` | `ModernTextBox` | Remarks | `Txt_Remarks` |
| `_temp` | `ModernCheckBox` | Temporary record | `cbTemp_Rec` |
| `_saveYes`, `_saveNo` | `ModernRadioButton` | Save on Detailed generate | `Opt_SaveY`, `Opt_SaveN` |
| `_dataFile` | `ModernCheckBox` | Data file flag | Not copied to `Chk_DataFile` in `RunEntry`. On Detailed it does turn on `SaveRecord`, which sets `Opt_SaveY` |
| `_showTitle` | `ModernCheckBox` | Print company name | `chkPrintCompanyNameOrNot` |
| `_girlName` | `ModernTextBox` | Girl name | `Txt_Name_F` |
| `_girlBorn` | `ModernDatePicker` | Girl date | `Txt_Dt_F` |
| `_girlHour`, `_girlMinute` | `ModernComboBox` | Girl time | `Txt_Time_Hr_F` |
| `_girlAm`, `_girlPm` | `ModernRadioButton` | Girl AM/PM | `Opt_AM_F`, `Opt_PM_F` |
| `_girlPlace` | `PlaceField` | Girl place | `cmb_Place_F` |
| `_boyRecords`, `_girlRecords` | `ModernComboBox` | Stored match lines | not in the `RunEntry` block that was read |
| `_rashiwise`, `_withoutRashi` | `ModernCheckBox` | Muhurat filters | `cbMuhuratRsiwise`, `cbMuhuratNoRsi` |
| `_print` | `ModernButton` | Print stored report | event `PrintRequested` |
| `_refill` | `ModernButton` | Last values | `RunRefill` |
| `_refresh` | `ModernButton` | Defaults | refresh handler in this file |
| `_topics` | list of `ModernCheckBox` | Life topics | old list boxes on `aData_Entry` |
| `_error` | `Label` | Inline error | not copied to the old form |
| `_saveState` | `Label` | Save hint | display only |

Public methods the shell calls: `ReloadPlaces`, `RefreshPrintState`, `ApplyFound`, `SelectAllTopics`, `ClearAllTopics`, `RunRefill`, `ClearForm`, `RunGenerate`, `ToggleDataFile`, `ToggleShowTitle`, `ChooseMode`.

`RunGenerate` calls `Generate`. `Generate` checks the date, time, and place, then raises `RunRequested` with `CurrentRequest()`.

`CurrentRequest` sets `Kind` from `HoroscopeEntryMode.KindOf` (`KUNDALI`, `MEDIUM`, `DETAILED`, `MATCH_MAKING`, `VARSH`, `LALKITAB`). Time is `hour.minute` from the two combo boxes. `SaveRecord` is true on Detailed when Save yes is checked or the data-file box is checked. Notes are copied to `RunRequest.Reference`, not `Remarks`. `ShellBridge` writes `Remarks` into `Txt_Remarks` and `Reference` into `Txt_Reference`, so the notes box lands in `Txt_Reference`.

Checked validation text in `ReadyBirth`:

| Condition | `_error.Text` |
|---|---|
| Date does not parse | `Enter a date as dd.mm.yyyy` |
| Hour or minute empty | `Enter a time as hh.mm` |
| Place empty when required | `Please Select Place of Birth from drop down List` |
| Match with an empty boy name | `Enter a name.` |

Events: `ExitRequested`, `SearchRequested`, `RunRequested`, `PrintRequested`, `RecordChanged`, `ModeChanged`, `StatusChanged`, `PlaceRequested`.

## Styling

| Item | Where |
|---|---|
| Input height | `Theme.InputHeight` (36) inside `ModernTextBox` |
| Label font | `Theme.LabelFont` (Segoe UI Semibold 10) |
| Card | `CardPanel` uses `Theme.Card`, `Theme.CardBorder`, `Theme.RadiusCard` |
| Grid | `FormGrid` |
| Error colour | `Theme.Error` when the label is coloured in this view |
| Print disabled | `_print.Enabled` and `_printTip` |

This file is long (about 1200 lines). Search for the field name. Do not restyle each control with a new `Color.FromArgb`.

## Manual changes

### Add a text box that must appear on the horoscope

1. Declare `Private ReadOnly _myField As New ModernTextBox()` near the other fields.
2. Put it in a `FieldHost` and add that host to `_birthGrid` in the build method (search `_birthGrid`).
3. Show or hide the host inside `ChooseMode` or the mode filter the tests cover.
4. Add a property on `RunRequest`.
5. Set it where `RunGenerate` builds the request (search `RunGenerate`).
6. Copy it in `ShellBridge.RunEntry` onto a real `aData_Entry` control, or the calculation never sees it.
7. Build. Run Detailed and Kundli. `HoroscopeEntryModeTests` must still pass.

Visual impact: one more row on the card. Side effect: if you forget step 6, the box is decorative.

### Change spacing between fields

`FormGrid` and `Theme.CardPadding` (24). Changing `CardPadding` affects every card that uses it. Changing only this view's grid margin affects this sheet.

### Change the place list

Places load from `PlaceCatalog.LoadLines` (SQL `Place` table) in `MainShell.New`. Add or edit a place with Tools → Place database (`Atlas`). After Atlas closes, `ReloadSharedPlaces` runs.

### Keyboard

The project standard is Enter moves to the next field and Ctrl+Enter generates. Confirm both in `SharedHoroscopeEntryView` (search `Keys.Enter`) after you add a control, and set `TabIndex` order by the order controls are added.

## Test cases

| ID | Scenario | Steps | Expected |
|---|---|---|---|
| DE-1 | Detailed generate | Open app, leave defaults, Generate, Save = No | Status returns to Ready. Print becomes available. `Text_Ganit.Txt` exists beside the exe |
| DE-2 | Empty name | Clear name, Generate | Inline `_error` or the old form's `MsgBox`. Record which one you saw |
| DE-3 | Save yes | Detailed, Save yes, Generate | A row in `Record_F_Natives`. Diary: SN must be supplied or SQL rejects the insert |
| DE-4 | Mode switch | On the sheet, click Kundli then Match | Girl card appears only for Match. Year box appears for Varsh |
| DE-5 | Print before generate | Open Detailed, press Ctrl+P | Status `Generate a report first.` |
| DE-6 | Resize | Restore down, then maximise | One page scroll. Fields stay inside the card |
