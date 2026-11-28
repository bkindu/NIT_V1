# M05 — Numerology, palmistry, Lal Kitab, varsh phal, bio-rhythms, graphology

## Numerology

Two implementations exist.

| Path | File | Method | Used when |
|---|---|---|---|
| Dashboard numbers | `Nirmala\NumerologyMath.vb` | `Calculate`, `ReadPrint` | `Program.vb` after `ShellBridge` returns `LastKind = "NUMEROLOGY"` |
| Legacy paragraph text | `Nirmala\Modules\pNumerology.vb` | `Numerology` | Old `Opt_Numerology` path. Reads `Numerology_Reading` |
| Screen in | `NumerologyEntryView` | fields `_name`, `_nick`, `_born`, `_special`, button `_print` | Menu key `numerology` |
| Screen out | `NumerologyDashboardView` | `ReportPage` | `MainShell.ShowNumerology` |

`NumerologyMath.Calculate(request.Name, request.BirthDate)` builds the sheet. `NumerologyMath.ReadPrint(sheet, Tx)` fills print text. Empty name and a hyphen are rejected by `NumerologyTests.EmptyNameAndHyphen_AreRejected`. The golden numerology file is still pending (`GoldenFile_StaysPendingUntilSupplied`).

Language on the request is `request.Language`. Nick is `request.Nick`. Special number is `request.SpecialNo`, copied to `Chk_Prashan_Kundli` on the old form when `RunEntry` runs. Numerology itself is handled in `ShellBridge.Run` before `RunEntry`, in `RunNumerology`. Open that method before changing the special-number checkbox.

## Palmistry

| Piece | Path |
|---|---|
| Entry | `Nirmala.Ui\Views\PalmistryView.vb` |
| Result | `Nirmala.Ui\Views\PalmistryResultView.vb` |
| Catalogue | `Nirmala.Ui\Services\PalmCatalog.vb` |
| Old form | `Nirmala\Forms\Palmistry.vb` |
| Old list file | `.\PalmIndex.Txt` (loaded by the form; diary note) |
| Tables | `Palmistry`, `Brg_Reading`, `Numerology_Reading`, `Upay` |

`ShellBridge` kind `PALMISTRY` calls `RunPalm`. On success `Program.vb` stores `bridge.PalmDraft` and calls `shell.ShowPalmResult`. Kind `PALM_REFILL` returns without a new dashboard.

`Palmistry.Concatenate_Palm_Reading` builds the text. `Cmd_OK_Click` is the button. Mount, remedy, and lucky text are `MountText`, `RemedyText`, `LuckyText`.

The result view uses `ReadingFont`: if the face name is `Kundli` or `Asees` it tries that font at 16 pt or 13 pt. If the font is not installed, the `Try` in that function falls back (read `PalmistryResultView.ReadingFont` before relying on the fallback).

## Lal Kitab

| Piece | Path |
|---|---|
| Entry mode | `SharedHoroscopeEntryView` fields `_lalJanam`, `_lalVarsh` |
| Calculation | `Nirmala\Modules\rLalKitab.vb` `Lal_Kitab` |
| Tables | `Lal_Kitab_Digits`, `Plt9xHs12_Reading` |
| Parser | `Nirmala.Ui\Services\LalKitabReport.vb` |
| Screen | `LalKitabVarshView` |

`Control_Panel` for `LALKITAB` calls panchang, then `Lal_Kitab`. Hindi font still exits with the VB6 message (`MsgBox` count includes `rLalKitab.vb`). `ShellBridge` sets `Opt_LalKitabJanam` from `request.LalJanam`.

`Program.vb` shows `ShowLalKitab` with the Windows-1252 text of the stored file.

## Varsh Phal

`qVarshPhal.vb` `VarshPhalTajik`. Readings from `Plt9xHs12_Reading`. The year is `request.Nick`. If that text is empty, `ShellBridge` substitutes `Year(Today)` into `Txt_NickName`. The shell does not open a separate varsh dashboard after Generate. It stores the report under kind `VARSH` (`ReportShelf.VarshKey`). Print uses the Text Ganit preview.

## Bio-rhythms

Menu key `bio` falls through `OnMenu` to `ShowBirth`, which shows `DataEntryView`. `RunEntry` checks `Opt_BioRhythms` when `Kind` is `BIORHYTHMS`. `sBioRhythms.BioRhythms` writes physical, emotional, and intellectual cycles to `.\Text_Ganit.Txt`. There is no dedicated bio dashboard class.

## Graphology

Menu key `graph` also uses `DataEntryView`. `aData_Entry` sets `sChoice = "GRAPHOLOGY"` and constructs `Graphology` (seen at the `New Graphology()` call). The form's OK path writes a reading from the combo text into `RichTextBox1`. No SQL (legacy index). Combos are listed in [Forms/F07_Legacy_Forms.md](../Forms/F07_Legacy_Forms.md).

The new `DataEntryView` does not show those handwriting combos. If graphology looks empty, the old form is where the traits are chosen. Confirm `ShellBridge.RunEntry` does not set the combos (it does not, in the method that was read).

## Prashan Kundli

Not a separate calculation module. `sChoice = "PRASHAN"`. `Control_Panel` uses the same two calls as Kundli. The entry screen is `PrashanKundliView`, not the shared sheet. Question text is on `_question`. The diary says the question is not saved. `Chk_Prashan_Kundli` is `request.SpecialNo`.
