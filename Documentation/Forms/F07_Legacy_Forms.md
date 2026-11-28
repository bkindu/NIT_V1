# F07 — Legacy forms in Nirmala\Forms

These are the converted VB6 forms. The user normally sees `MainShell` instead. The host still creates several of them invisibly or as popups. Each form has a `Something.vb` file and a `Something.Designer.vb` file. Change behaviour in the `.vb` file. Change a control's existence in the designer only when you are maintaining that old window. The new shell will not pick up a designer edit by itself.

`ArrangeUi` on these forms is an older layout pass. The visible product layout is the `Nirmala.Ui` view.

There is no login form.

## aData_Entry

| Item | Value |
|---|---|
| Files | `Forms\aData_Entry.vb`, `Forms\aData_Entry.Designer.vb` |
| Role | Real data-entry engine. `ShellBridge` keeps one instance with `Opacity = 0` |
| OK | `Cmd_OK_Click` sets `sChoice` and runs the calculation |
| Shell entry | `RunFromShell` |

Important controls (all `Friend WithEvents` on the designer): `Txt_Name`, `Txt_FatherName`, `Txt_NickName`, `Txt_Dt`, `Txt_Time_Hr`, `Cmb_Hr`, `Cmb_Min`, `Opt_AM`, `Opt_PM`, `Opt_Male`, `Opt_Female`, `Cmb_Place`, `Txt_Remarks`, `Txt_Reference`, `Txt_SN`, `Opt_SaveY`, `Opt_SaveN`, `chkPrintCompanyNameOrNot`, `Chk_DataFile`, `cbTemp_Rec`, `Chk_Prashan_Kundli`, `Opt_Font_H`, `Opt_Font_P`, `Opt_Font_E`, `Opt_Detailed`, `Opt_Medium`, `Opt_Kundli`, `Opt_Varsh`, `Opt_Match`, `Opt_Prashan_Kundli`, `Opt_Numerology`, `Opt_Palmistry`, `Opt_LalKitab`, `Opt_BioRhythms`, `Opt_Graphology`, `Opt_Muhurat`, `Opt_Research`, girl fields `Txt_Name_F`, `Txt_Dt_F`, `Txt_Time_Hr_F`, `Opt_AM_F`, `Opt_PM_F`, `cmb_Place_F`, `Cmd_OK`, `Cmd_Refill`, `Cmd_Refresh`, `Cmd_AddPlace`, `Cmd_Cancel`.

`Cmd_OK_Click` is the method to read when a generate result is wrong and the new screen already shows the right values. Twenty-one `MsgBox` calls are in this file.

Do not show this form to the user as the main window. `Opacity = 0` is intentional. Raising opacity is a debugging trick, not a product change.

## Atlas

| Item | Value |
|---|---|
| Files | `Forms\Atlas.vb`, `Atlas.Designer.vb` |
| Opened by | `Program.ShowAtlas` when a view raises `PlaceRequested` |
| Table | `Place` |
| Purpose | Add, edit, delete latitude and longitude |

| Control | Type | Handler |
|---|---|---|
| `Cmb_Place` | ComboBox | `Cmb_Place_SelectedIndexChanged`, `FillTextBoxes` |
| `tb_Place` | TextBox | `tb_Place_GotFocus` |
| `tb_Country` | TextBox | `tb_Country_GotFocus` |
| `tb_Latt` | TextBox | `tb_Latt_GotFocus` |
| `tb_Long` | TextBox | `tb_Long_GotFocus`, `tb_Long_LostFocus` |
| `tb_TimeZone` | TextBox | `tb_TimeZone_GotFocus` |
| `cb_SumTime` | CheckBox | summer time |
| `cmdAddPlace` | Button | `cmdAddPlace_Click` |
| `cmdEdit` | Button | `cmdEdit_Click` |
| `cmdSave` | Button | `cmdSave_Click` |
| `cmdUpdate` | Button | `cmdUpdate_Click` |
| `cmdDelete` | Button | `cmdDelete_Click` |
| `cmdCancel` | Button | `cmdCancel_Click` |

Update uses the original place name in the `WHERE` clause. Renaming a place updates zero rows. That matches VB6 (`docs\PROGRESS.md`). Longitude formatting uses `FNDM` and `Format_RA`.

When the form closes, the host reloads places on the shared sheet.

## Record

| Item | Value |
|---|---|
| Files | `Forms\Record.vb`, `Record.Designer.vb` |
| Table | `Record_F_Natives` |
| Opened by | the old data-entry search path, not by Ctrl+O |

Ctrl+O opens `SearchRecordForm` instead. Keep `Record.vb` correct if something still does `New Record()`.

Controls: `Txt_Name`, `Txt_Place`, `Txt_DOB`, `Txt_SrNo`, `Txt_Address`, `Txt_Remarks`, `Cmb_Record`, `cmd_OK`, `cmdDelete`, `cmdExit`, `cmd_Exit`. Two exit buttons exist. Both have click handlers.

## Text_Ganit

| Item | Value |
|---|---|
| Files | `Forms\Text_Ganit.vb`, `Text_Ganit.Designer.vb` |
| Purpose | Old report viewer and printer |

Controls: `RichTextBox1`, `Cmd_OK`, `cmd_Print`, `cmd_Prediction`, `cmdPrnHoroscope`, `Cmd_Cancel`, `Chk_BoldorNormalPrinting`, `opt_Red`, `opt_Blue`, `opt_Megenta` (spelling is `Megenta` in the code), `opt_Black`, menu items `PrintMatchOnPaper`, `mnuPrnMatch1page`, `PercentPage`, `Frame1`.

`cmd_Prediction_Click` opens `Text_Phalit`.

## Text_Phalit

| Item | Value |
|---|---|
| Files | `Forms\Text_Phalit.vb`, `Text_Phalit.Designer.vb` |
| Purpose | Prediction topics from reading tables |

Radios in `Frame2`: `opt_Reading`, `opt_Rashi`, `opt_BhavPhal`, `opt_DashaPhal`, `opt_GocharPhal`, `opt_GocharKundhi`, `opt_NakPhal`, `opt_YogPhal`, `opt_SadeSati`, `opt_Remedy`, `opt_Numerology`, `opt_Gems`, `opt_Kundali`, `opt_Sketch`, `opt_PastBirth`, `Opt_GocharMoon`. Language: `Opt_Langu_H`, `Opt_Langu_P`, `Opt_Langu_E`. Also `Txt_Kundhi_From`, `Txt_Kundhi_To`, `Txt_RashiPhal`, `Chk_Max_Phaladesh`, `RichTextBox1`, `Cmd_Print`, `Cmd_Cancel`, `cmd_Prediction`.

Tables from the legacy index: `Brg_Reading`, `Dasa_Reading`, `House_Reading`, `Lrd12xHs12_Reading`, `Misc`, `Nak27_Reading`, `Numerology_Reading`, `Plt9xHs12_Reading`, `Plt9xSign12_Reading`, `RasPrves9plts1950_2100`, `Sign_Reading`, `Upay`, `Yogas`.

## Muhurat (old)

| Item | Value |
|---|---|
| Files | `Forms\Muhurat.vb`, `Muhurat.Designer.vb` |
| Shown by | `Control_Panel` when `sChoice = "MUHURAT"` |

Radios: `Opt_General`, `Opt_Abhijit`, `Opt_ChaturGhatika`, `OptRahuKaal`, `Opt_Pusya`, `Opt_Det_Marriage_Muhurat`, `Opt_GrihArambh`, `Opt_NewGrihParvesha`, `Opt_OldGrihParvesha`, `Opt_Shop`. Also `Txt_DtFromOnMuhurat`, `Txt_TimeForMuhurat`, `Cmb_Place`, `chkSunRiseTimeMuh`, `cmbKaalShudhiMain`, `cmbKaalShudhiSub`, `cmd_Kaal_Shudhi`, `Cmd_OK`, `Cmd_Print`, `Cmd_Cancel`, `Cmd_Gochar_DataFile_Preparation`, `Cmd_LongOfPlanets`, `Txt_9PltFileFrom`, `Txt_9PltFileTo`, `Txt_YearForGrhSpst`, `RichTextBox1`.

## Palmistry (old)

| Item | Value |
|---|---|
| Files | `Forms\Palmistry.vb`, `Palmistry.Designer.vb` |
| Used by | `ShellBridge.RunPalm` |

Controls: `lstboxPalm`, `cmbMount`, `cmbRemedy`, `cmbLucky`, `Opt_Langu_H`, `Opt_Langu_P`, `Opt_Langu_E`, `Cmd_OK`, `Cmd_Print`, `Cmd_Cancel`, `cmdRefill_PrvSelectedListItems`, `RichTextBox1`.

## Graphology

| Item | Value |
|---|---|
| Files | `Forms\Graphology.vb`, `Graphology.Designer.vb` |
| SQL | none |

Combos: `Cmb_Size`, `Cmb_Slant`, `Cmb_Regularity`, `Cmb_Legibility`, `Cmb_Pressure`, `Cmb_Zones`, `Cmb_ZoneDominating`, `Cmb_Lines`, `Cmb_LineDirection`, `Cmb_LinesSpace`, `Cmb_WidthWords`, `Cmb_TerminalOfWords`, `Cmb_ThinThickWords`, `Cmb_WidthOfLetters`, `Cmb_JoiningLetters`, `Cmb_FormsOfLetters`, `Cmb_TypeOfLoops`, `Cmb_LoopUpper`, `Cmb_LowerLoop`, `Cmb_Signatures`. Buttons: `Cmd_OK`, `Cmd_Print`, `Cmd_Cancel`. Output: `RichTextBox1`.

## YogResearch

| Item | Value |
|---|---|
| Files | `Forms\YogResearch.vb`, `YogResearch.Designer.vb` |
| Used by | `ShellBridge` research kinds |
| Table | `Record_F_Natives` |

Controls: `OptYog1` through `OptYog6`, `Cmb_Planet`, `Cmb_House`, `Cmb_Mode`, `Cmb_Grh_Rsi`, `Cmb_5MahaPurush`, `Cmb_Conjunction`, `Cmb_Yuti_House`, `Cmb_Yuti_Mode`, `Cmb_Specific_Querry`, `cmb_Sepecific_Sphere_of_Life`, `chkWriteDirectQuerry`, `tbSearchWordingDirect`, `lst_Major_Spheres_of_Life`, `lst_Sepecific_Sphere_of_Life`, `cmd_Display_Yogas`, `cmdSearchOptedKundalies`, `Cmd_Cancel`, `RichTextBox1`.

The file is large (the yoga click handler starts near line 63 and the life search near line 1463). Search for the control name. Do not rewrite it while changing the new `ResearchToolView` colours.

## Display

| Item | Value |
|---|---|
| Files | `Forms\Display.vb`, `Display.Designer.vb` |
| Controls | `Command1`, `Image1` |
| SQL | none |

`Command1_Click` draws the global `Tx`. `Image1` loads the embedded `Image1.bmp`. The shell does not open this form in `OnMenu`. It remains for the old display path.

## mdi_Nirmala

| Item | Value |
|---|---|
| Files | `Forms\mdi_Nirmala.vb`, `mdi_Nirmala.resx` |
| Role | Old MDI host with its own sidebar |

`Program.Main` does not run this form. `Control_Panel` still looks for an open `mdi_Nirmala` when it wants to host `Text_Ganit` as an MDI child. If none is open, `Text_Ganit` shows as a normal window.

## Styling on old forms

`modTheme.ApplyTheme` and `Nirmala\UI\Theme.vb` (a different file from `Nirmala.Ui\UI\Theme.vb`) style these forms. Editing `Nirmala.Ui\UI\Theme.vb` does not recolour Atlas. Editing the old theme does not recolour `MainShell`.

## Test

| ID | Form | Steps | Expected |
|---|---|---|---|
| LG-1 | Atlas | Tools → Place database, pick Patiala | Latitude and longitude fill |
| LG-2 | Atlas rename | Change the place name, Update | Zero rows change, or a message. The old name remains |
| LG-3 | Atlas add | Add a test place, close | Shared sheet place list contains it after reload |
| LG-4 | Text_Ganit | From Match, use the legacy text action if the dashboard exposes it | Old window with the same report |
| LG-5 | Graphology | Generate from the Graphology menu | This form opens |
