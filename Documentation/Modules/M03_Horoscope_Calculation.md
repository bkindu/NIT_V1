# M03 — Horoscope calculation sections

All of these append text by calling `tt` (which adds to `Tx`) from `a4Functions_Print_RTF.vb`. They run only after `Basic_Astronomy_Calc`. They read planet arrays already stored in `zVariables`.

`Control_Panel` wraps each Detailed section in `RunReportSection`. The name in the error log is the first argument: `"Panchang"`, `"Graha spasta"`, `"Bhava spasta"`, `"Vimshottari"`, `"Shodasha varga"`, `"Special lagnas"`, `"Varga table"`, `"Avasthas"`, `"Panchadha maitri"`, `"Kinshukadi"`, `"Upagrahas"`, `"Graha bala"`, `"Astakvarga"`, `"Melapak"`, `"Yogas"`.

## Section map

| Report section | File | Method | Called for Detailed | Called for Medium |
|---|---|---|---|---|
| Panchang page | `aPanchanga.vb` | `Panchang_Calc_and_Print` | yes | yes |
| Graha spashta and birth chart | `bPlanetsLongAndKundli_Printing.vb` | `PlanetsLongAndKundli_Printing_Janam_Patri` | yes | yes |
| Bhava cusps and chalit | `cBhavaSpastaAndChalitKundli.vb` | `BhavaSpastaAndChalitKundli` | yes | yes |
| Dashas | `eDashasAll.vb` | `DashasCalcAndPrinting` | yes (`Pages_Reqd = 5`) | yes |
| Sixteen division charts | `f16Vrg_Kundlies_CalcPrn.vb` | `Varg16KundaliesCalcAndPrinting` | yes | yes |
| Special lagnas | `gSpl_LgnKundlies_CalcPrn.vb` | `Special_Lagnas_Calc_Printing` | yes | no |
| Shodasha varga table | `h16VrgTableGrahAvsthasCalcPrn.vb` | `Varg16_Table_Printing` | yes | no |
| Avasthas | same file | `Graha_Avasthas_Calc_Printing` | yes | no |
| Panchadha maitri | `iPanchadhaKinshukadi.vb` | `Panchadha_Matri_Calc` | yes | no |
| Kinshukadi names | same file | `KinshukAdi_Sangya` | yes | no |
| Upagraha and special points | `jUpGrahLgnCalcPrn.vb` | `UpGrahas_Lagnas_Objects` | yes | no |
| Shadbala | `kGrahBalaCalcPrn.vb` | `Graha_Bala_Calc_Printing` | yes | yes |
| Ashtakavarga | `lAstakVarg.vb` | `Astak_Varg` | yes | yes |
| 27-nakshatra melapak | `mMatching.vb` | `Matching_for_27Nak` | yes | no |
| Yoga grammar | `oYogasWithGrammar.vb` | `Astrology_Related_Grammar` | yes | yes |

Kundli and Prashan stop after graha spashta. Their on-screen board is built afterwards by `BoardSnapshot.Capture` (called from `Program.vb`) and shown by `HoroscopeBoardView`.

## Kundli drawing used by the text

`Print_Kundli_Sng` and `Print2Kundlies` are in `a3Functions_Gen.vb`. The new diamond control does not recalculate houses. `KundliDiagram` and `NorthIndianChart` read the printed chart. If the drawing is wrong but the text is right, edit the diagram reader. If both are wrong, edit `bPlanetsLongAndKundli_Printing.vb`.

## Strength bars

`Nirmala\Chart\StrengthCatalog.vb` (`SnapshotStrengthCalculator`) and `VerdictClassifier` read `iHsBalPerc` and `iGBPerc`. Bands used by tests: below 33, below 50, and 50 and above (`StrengthTests.Classifier_UsesTheReportBands`). Wording is also in the embedded `Chart\StrengthText.json`.

## House click and grid on the old Text_Ganit form

`Text_Ganit.vb` has `OnHouseClicked`, `ColorPlanetRow`, `SortPlanetColumn`, `ToggleChartStyle`, `ExportChartPng`, `PrintChartSheet`. The shell's Detailed path stores the file and opens `TextGanitPreviewForm` on Print. It does not show this old form for Detailed. The old form still matters if `Control_Panel` reaches the `ganit.Show()` lines (choices other than Kundli, Prashan, Lal Kitab, Detailed, Medium).

## What not to change

- Do not reorder Detailed sections without comparing a full `Text_Ganit.Txt` to the golden file. Later text assumes earlier pages exist.
- `Astrology_Math` must not `Erase` the fixed arrays. The diary records that VB.NET `Erase` set `iHsOfPlt` to `Nothing` and the house line threw. Arrays are zeroed instead (`docs\PROGRESS.md`, 2026-10-16).
- `FnShodashVargCalc` must reset `iSodasV` before a second chart (`docs\PROGRESS.md`).

## Feature to method

| Feature | File | Method |
|---|---|---|
| Birth chart text | `Modules\bPlanetsLongAndKundli_Printing.vb` | `PlanetsLongAndKundli_Printing_Janam_Patri` |
| Chalit | `Modules\cBhavaSpastaAndChalitKundli.vb` | `BhavaSpastaAndChalitKundli` |
| Vimshottari | `Modules\eDashasAll.vb` | `DashasCalcAndPrinting` |
| Shadbala | `Modules\kGrahBalaCalcPrn.vb` | `Graha_Bala_Calc_Printing` |
| Ashtakavarga | `Modules\lAstakVarg.vb` | `Astak_Varg` |
| Board on screen | `BoardSnapshot.vb` | `Capture` |
| Bars | `Chart\StrengthCatalog.vb` | `SnapshotStrengthCalculator` |
