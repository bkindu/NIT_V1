# 14 — Feature to code mapping

| Feature | First file to open | Class or module | Method |
|---|---|---|---|
| Application start | `Nirmala\Program.vb` | `Program` | `Main` |
| Window | `Nirmala.Ui\Shell\MainShell.vb` | `MainShell` | `New`, `OnMenu` |
| Module list | `Nirmala.Ui\Shell\AppNavigation.vb` | `AppMenus` | `TopOrder` |
| Colours and fonts | `Nirmala.Ui\UI\Theme.vb` | `Theme` | tokens |
| Detailed entry | `Nirmala.Ui\Views\SharedHoroscopeEntryView.vb` | `SharedHoroscopeEntryView` | `RunGenerate`, `ChooseMode` |
| Copy fields into the calculation | `Nirmala\ShellBridge.vb` | `ShellBridge` | `Run`, `RunEntry` |
| Hidden entry form | `Nirmala\Forms\aData_Entry.vb` | `aData_Entry` | `Cmd_OK_Click`, `RunFromShell` |
| Which sections run | `Nirmala\Modules\a1Action_Plan.vb` | `a1Action_Plan` | `Control_Panel` |
| Shared numbers | `Nirmala\Modules\zVariables.vb` | `zVariables` | declarations |
| Julian day and planets | `Nirmala\Modules\aBasic_Astronomy.vb` | `aBasic_Astronomy` | `Basic_Astronomy_Calc` |
| Earth and Sun series | `Nirmala\Modules\00_Earth_Sun.vb` | `Earth_Sun` | `LBR_For_Earth_or_Sun` |
| Panchang page inside a horoscope | `Nirmala\Modules\aPanchanga.vb` | `aPanchanga` | `Panchang_Calc_and_Print` |
| Birth chart text | `Nirmala\Modules\bPlanetsLongAndKundli_Printing.vb` | `bPlanetsLongAndKundli_Printing` | `PlanetsLongAndKundli_Printing_Janam_Patri` |
| Houses | `Nirmala\Modules\cBhavaSpastaAndChalitKundli.vb` | `cBhavaSpastaAndChalitKundli` | `BhavaSpastaAndChalitKundli` |
| Dashas | `Nirmala\Modules\eDashasAll.vb` | `eDashasAll` | `DashasCalcAndPrinting` |
| Sixteen charts | `Nirmala\Modules\f16Vrg_Kundlies_CalcPrn.vb` | `f16Vrg_Kundlies_CalcPrn` | `Varg16KundaliesCalcAndPrinting` |
| Special lagnas | `Nirmala\Modules\gSpl_LgnKundlies_CalcPrn.vb` | `gSpl_LgnKundlies_CalcPrn` | `Special_Lagnas_Calc_Printing` |
| Varga table and avasthas | `Nirmala\Modules\h16VrgTableGrahAvsthasCalcPrn.vb` | `h16VrgTableGrahAvsthasCalcPrn` | `Varg16_Table_Printing`, `Graha_Avasthas_Calc_Printing` |
| Friendship and kinshukadi | `Nirmala\Modules\iPanchadhaKinshukadi.vb` | `iPanchadhaKinshukadi` | `Panchadha_Matri_Calc`, `KinshukAdi_Sangya` |
| Upagraha | `Nirmala\Modules\jUpGrahLgnCalcPrn.vb` | `jUpGrahLgnCalcPrn` | `UpGrahas_Lagnas_Objects` |
| Strength numbers | `Nirmala\Modules\kGrahBalaCalcPrn.vb` | `kGrahBalaCalcPrn` | `Graha_Bala_Calc_Printing` |
| Ashtakavarga | `Nirmala\Modules\lAstakVarg.vb` | `lAstakVarg` | `Astak_Varg` |
| Yoga text in the horoscope | `Nirmala\Modules\oYogasWithGrammar.vb` | `oYogasWithGrammar` | `Astrology_Related_Grammar` |
| Kundli on-screen board | `Nirmala\BoardSnapshot.vb` and `Views\HoroscopeBoardView.vb` | `BoardSnapshot`, `HoroscopeBoardView` | `Capture`, `Build` |
| Match calculation | `Nirmala\Modules\nMatch_Making.vb` | `nMatch_Making` | `Kundli_Milaan_Detailed` |
| Match screen | `Views\MatchMakingDashboardView.vb` | `MatchMakingDashboardView` | constructor |
| Varsh Phal | `Nirmala\Modules\qVarshPhal.vb` | `qVarshPhal` | `VarshPhalTajik` |
| Lal Kitab | `Nirmala\Modules\rLalKitab.vb` | `rLalKitab` | `Lal_Kitab` |
| Lal screen | `Views\LalKitabVarshView.vb` | `LalKitabVarshView` | `Build` |
| Numerology numbers | `Nirmala\NumerologyMath.vb` | `NumerologyMath` | `Calculate` |
| Numerology paragraphs | `Nirmala\Modules\pNumerology.vb` | `pNumerology` | `Numerology` |
| Numerology screens | `Views\NumerologyEntryView.vb`, `NumerologyDashboardView.vb` | those classes | constructors |
| Palmistry | `Forms\Palmistry.vb`, `Views\PalmistryView.vb` | `Palmistry`, `PalmistryView` | `Cmd_OK_Click`, view OK |
| Bio-rhythms | `Modules\sBioRhythms.vb`, `Views\DataEntryView.vb` | `sBioRhythms`, `DataEntryView` | `BioRhythms` |
| Graphology | `Forms\Graphology.vb` | `Graphology` | OK handler |
| Research | `Forms\YogResearch.vb`, `Views\ResearchToolView.vb` | `YogResearch`, `ResearchToolView` | `RunYogasFromShell`, `RunLifeFromShell` |
| Search | `Views\SearchRecordForm.vb` | `SearchRecordForm` | dialog |
| Old search | `Forms\Record.vb` | `Record` | `Cmd_OK_Click` |
| Places | `Forms\Atlas.vb` | `Atlas` | `cmdSave_Click`, `cmdUpdate_Click` |
| Muhurat page | `Views\MuhuratView.vb` | `MuhuratView` | `ShowPrinted` |
| Muhurat calculation | `Forms\Muhurat.vb`, `Modules\tTodayzKaalShudhi.vb` | `Muhurat`, `tTodayzKaalShudhi` | `Cmd_OK_Click`, `TodayzKaalShudhiMain` |
| Panchang dashboard | `Views\PanchangDashboardView.vb` | `PanchangDashboardView` | `LoadDay` |
| Panchang import | `Views\PanchangImportView.vb`, `Panchang\FileImportService.vb` | `PanchangImportView`, `FileImportService` | `Commit` |
| Muhurat finder | `Views\MuhuratFinderView.vb` | `MuhuratFinderView` | search handler in that file |
| SQL connection | `Modules\modDB.vb` | `modDB` | `ExecuteQuery` |
| Panchang SQL | `Panchang\PanchangDb.vb` | `PanchangDb` | `Open`, `Procedure` |
| Report file | `Modules\a4Functions_Print_RTF.vb` | `a4Functions_Print_RTF` | `tt`, `WriteTextGanit` |
| Preview | `Views\TextGanitPreviewForm.vb` | `TextGanitPreviewForm` | constructor |
| Paper and font size | `Preview\PrintSettings.vb` | `PrintSettings` | `PaperPoint`, margins |
| Schema | `SQL\01_schema.sql` | — | table list |
| Tests | `Nirmala.Tests\` | the `*Tests` classes | `dotnet test` |

If a row says "handler in that file", search the button field name in that file. The method was not given a guess name.
