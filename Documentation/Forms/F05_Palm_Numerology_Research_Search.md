# F05 — Palmistry, numerology entry, research, search, prashan, bio and graph

## PalmistryView

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\PalmistryView.vb` |
| Caption | `Niraml V2 — Palmistry` |
| Opened by | `ShowPalmistry` |
| Exit | `ExitRequested` → Detailed, not application exit |
| Result | `PalmistryResultView` after OK |

Fields: `_name`, `_language`, `_search`, `_viewMode`, `_count`, `_error`, `_chips`, `_columns`, `_tabs`, `_mount`, `_remedy`, `_lucky`, `_rows` (checkboxes), `_selected` (codes).

Tabs are a `FlowLayoutPanel` (`_tabs`), not a `TabControl`. The first tab value in code is `Palm & Hand` (`_tab`).

Chip font is local: `New Font("Consolas", 8.0F)`.

`PalmistryResultView` (`Views\PalmistryResultView.vb`) shows the reading and a `PalmSketch`. Edit goes back to `PalmistryView`. Print uses the stored palm report.

## NumerologyEntryView

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\NumerologyEntryView.vb` |
| Opened by | `ShowNumerologyEntry` |
| Fields | `_name`, `_nick`, `_born`, `_special`, `_message`, `_print` |

OK raises `RunRequested`. The dashboard replaces this page. Print on the entry page stays off until `ReportKind` is set (`RefreshPrintState` pattern; this view has `_print`).

`_message` is the validation label. Empty name and a name that is only a hyphen are rejected by `NumerologyMath` (see tests).

## ResearchToolView

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\ResearchToolView.vb` |
| Caption | `Niraml V2 — Research Tool` |
| Opened by | `ShowResearch` |

Fields: `_yog1` … `_yog6`, `_planet`, `_house`, `_mode`, `_rashi`, `_maha`, `_pair`, `_yutiHouse`, `_yutiMode`, `_query`, `_remarksOn`, `_remarks`, `_topicSearch`, `_topics`, `_grid`, `_empty`, `_count`, `_showTitle`, `_note`.

The grid lists natives from `Record_F_Natives`. The search itself runs in `YogResearch.vb` through `ShellBridge`.

## SearchRecordForm

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\SearchRecordForm.vb` |
| Opened by | `MainShell.ShowSearch` as a dialog (`ShowDialog`) |
| Also | File → Open record, and the entry sheet search event |

Fields: `_date`, `_name`, `_place`, `_reference`, `_remarks`, `_serial`, `_grid`, `_empty` (`EmptyStateView`), `_count`, `_error`.

`SearchHit` is the class returned in `Chosen`. `SharedHoroscopeEntryView.ApplyFound` fills the sheet. The dialog reads `Record_F_Natives`. The old `Record` form is a separate window and is not what Ctrl+O opens.

## PrashanKundliView

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\PrashanKundliView.vb` |
| Caption | `Niraml V2 — Prashan Kundli` |
| Opened by | `ShowPrashan` |

Fields: `_special`, `_nick`, `_name`, `_born`, `_hour`, `_minute`, `_clock`, `_am`, `_pm`, `_place`, `_language`, `_question`, `_count`, `_dataFile`, `_showTitle`, `_note`.

Name default in the diary is `Prasan Lagan`, time is now, place is the Patiala line (`FormDefaults`). The question box is not stored. Do not expect it in `Record_F_Natives`.

After generate, `HoroscopeBoardView` opens. Back returns here.

## DataEntryView (Bio-rhythms and Graphology)

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\DataEntryView.vb` |
| Opened by | `ShowBirth` |
| Modes | `ChoiceKey` is `bio` or `graph` |

Fields: `_name`, `_born`, `_hour`, `_minute`, `_clock`, `_ampm` (`SegmentedToggle`), `_place`, `_male`, `_female`, `_language`, `_prashan`, `_dataFile`, `_showTitle`, `_print`.

This view does not show graphology trait combos. Those remain on `Nirmala\Forms\Graphology.vb`. Bio-rhythms output is the text file, not a dashboard.

`DetailedHoroscopeEntryView` is not this class and is not opened. See [F08_Screens_Not_Opened.md](F08_Screens_Not_Opened.md).

## Test

| ID | Screen | Steps | Expected |
|---|---|---|---|
| PL-1 | Palm | Select two lines, OK | Result view. Print enabled. Edit returns with the same lines |
| PL-2 | Palm refill | Refill | No second result (`PALM_REFILL` returns early in `Program.vb`) |
| NU-1 | Numerology | Name `Test`, a real date, OK | Dashboard. Print works |
| NU-2 | Empty name | OK | `_message` or calculation error. No dashboard of blanks |
| RS-1 | Research | Pick a yoga, search | Grid or `_empty`. Database error shows on status, not a vanished window |
| SR-1 | Search | Ctrl+O, enter a known name | Grid row. OK fills the entry sheet |
| SR-2 | Search cancel | Esc or the dialog's cancel | Sheet unchanged |
| PR-1 | Prashan | Generate | Board kind PRASHAN. Back opens Prashan again |
| BG-1 | Bio | Menu Bio-rhythms, Generate | Text file written. Ctrl+S on this page says to open a data entry screen, because File Save only targets the shared sheet |
| BG-2 | Graph | Menu Graphology, Generate | Old Graphology form appears if `aData_Entry` still constructs it |
