# 03 — Module reference

"Module" here means two different things. Both are documented.

1. **Menu module** — one of the 15 items in `AppMenus`. The user sees these.
2. **Code module** — a `Public Module` in `Nirmala\Modules`, converted from a VB6 `.bas` file. These calculate.

Menu modules and their screens are in [04_Form_Wise_UI_UX_Reference.md](04_Form_Wise_UI_UX_Reference.md). This page is the code-module index. Detail is split so each file stays readable:

| File | Covers |
|---|---|
| [Modules/M01_Shell_and_Request.md](Modules/M01_Shell_and_Request.md) | Startup, bridge, globals, database helper |
| [Modules/M02_Astronomy.md](Modules/M02_Astronomy.md) | Earth/Sun, basic astronomy, trigonometry, panchang maths |
| [Modules/M03_Horoscope_Calculation.md](Modules/M03_Horoscope_Calculation.md) | `Control_Panel` and every horoscope section |
| [Modules/M04_Match_Muhurat_Yoga.md](Modules/M04_Match_Muhurat_Yoga.md) | Match, marriage muhurat, yogas, research data |
| [Modules/M05_Readings_Palm_Numerology_Lal.md](Modules/M05_Readings_Palm_Numerology_Lal.md) | Numerology, palm, Lal Kitab, varsh, bio, graph |
| [Modules/M06_Print.md](Modules/M06_Print.md) | Text file, RTF, preview |
| [Modules/M07_Panchang_Services.md](Modules/M07_Panchang_Services.md) | SQL panchang import and the dashboard maths |

## How a menu choice becomes a code module

`aData_Entry` sets `sChoice`. `Control_Panel` in `a1Action_Plan.vb` calls the modules below.

| `sChoice` | Calls (in order, from `Control_Panel`) |
|---|---|
| `DETAILED` (the `Else` branch) | `Panchang_Calc_and_Print`, `PlanetsLongAndKundli_Printing_Janam_Patri`, `BhavaSpastaAndChalitKundli`, `DashasCalcAndPrinting`, `Varg16KundaliesCalcAndPrinting`, `Special_Lagnas_Calc_Printing`, `Varg16_Table_Printing`, `Graha_Avasthas_Calc_Printing`, `Panchadha_Matri_Calc`, `KinshukAdi_Sangya`, `UpGrahas_Lagnas_Objects`, `Graha_Bala_Calc_Printing`, `Astak_Varg`, `Matching_for_27Nak`, `Astrology_Related_Grammar` |
| `MEDIUM` | Panchang, graha spasta, bhava, dasha (`Pages_Reqd = 5`), 16 vargas, ashtakavarga, graha bala, yoga grammar. No special lagnas, varga table, avasthas, panchadha, kinshukadi, or upagraha in this branch |
| `KUNDALI` or `PRASHAN` | Panchang, then `PlanetsLongAndKundli_Printing_Janam_Patri` |
| `LALKITAB` | Panchang, then `Lal_Kitab` |
| `MATCH_MAKING` | `Kundli_Milaan_Detailed` |
| `VARSH` | `VarshPhalTajik` |
| `MUHURAT` | Shows the old `Muhurat` form and exits `Control_Panel` before the other sections |

`NUMEROLOGY`, `PALMISTRY`, `BIORHYTHMS`, and `GRAPHOLOGY` are set in `aData_Entry` (lines that assign `sChoice`). They are not separate branches inside the `If sChoice` block shown above. Numerology and palmistry are intercepted earlier by `ShellBridge.Run` and do not go through `RunEntry`. Bio-rhythms and graphology do go through `RunEntry`. What `Cmd_OK` does for those two was confirmed only as far as the `sChoice` assignment and the graphology `New Graphology()` call. The full `Cmd_OK` body was not copied into this guide.

## Code module catalogue

Paths are under `Nirmala\Modules\` unless noted.

| Module | File | Public entry the rest of the program calls | Tables it is indexed against |
|---|---|---|---|
| `zVariables` | `zVariables.vb` | declarations only | none |
| `modDB` | `modDB.vb` | `ExecuteQuery`, `ExecuteNonQuery`, `ExecuteScalar`, `GetConnection` | any |
| `AdoRs` | `AdoRs.vb` | `OpenQ`, `Field`, `MoveNext`, `Close` | callers pass SQL |
| `a1Action_Plan` | `a1Action_Plan.vb` | `Control_Panel` | none directly |
| `Earth_Sun` | `00_Earth_Sun.vb` | `LBR_For_Earth_or_Sun` | none |
| `aBasic_Astronomy` | `aBasic_Astronomy.vb` | `Basic_Astronomy_Calc` | none |
| `a2Functions_Antronomy` | `a2Functions_Antronomy.vb` | `FNDG`, `Chk_Validity_Dt`, `Ayanamsa_Calc`, `SunRiseSetTimeZST`, and the other `FN*` helpers | none |
| `a2Functions_Antronomy_Rest` | `a2Functions_Antronomy_Rest.vb` | `FnPanchang`, `PlanetsLongLattDeclRet`, `DT2JDF`, `Mean_Planets`, `Sheeghroch` | none in the index |
| `aPanchanga` | `aPanchanga.vb` | `Panchang_Calc_and_Print`, `ApplyTo` | none in the index |
| `a3Functions_Gen` | `a3Functions_Gen.vb` | `FillPlacesInCombo`, `Print_Kundli_Sng`, `Uday_Astha` | `Place`, `Uday_Astha` |
| `a4Functions_Print_RTF` | `a4Functions_Print_RTF.vb` | `tt`, `WriteTextGanit`, `PrintRTFWithMargins` | none |
| `a5Fill_Yearly_Muhurat_Data` | `a5Fill_Yearly_Muhurat_Data.vb` | `Chandra_Masa_Dates`, `Muhurta_Data` | none in the index |
| `bPlanetsLongAndKundli_Printing` | `bPlanetsLongAndKundli_Printing.vb` | `PlanetsLongAndKundli_Printing_Janam_Patri` | none |
| `cBhavaSpastaAndChalitKundli` | `cBhavaSpastaAndChalitKundli.vb` | `BhavaSpastaAndChalitKundli` | none |
| `eDashasAll` | `eDashasAll.vb` | `DashasCalcAndPrinting` | none |
| `f16Vrg_Kundlies_CalcPrn` | `f16Vrg_Kundlies_CalcPrn.vb` | `Varg16KundaliesCalcAndPrinting` | none |
| `gSpl_LgnKundlies_CalcPrn` | `gSpl_LgnKundlies_CalcPrn.vb` | `Special_Lagnas_Calc_Printing` | none |
| `h16VrgTableGrahAvsthasCalcPrn` | `h16VrgTableGrahAvsthasCalcPrn.vb` | `Varg16_Table_Printing`, `Graha_Avasthas_Calc_Printing` | none |
| `iPanchadhaKinshukadi` | `iPanchadhaKinshukadi.vb` | `Panchadha_Matri_Calc`, `KinshukAdi_Sangya` | none |
| `jUpGrahLgnCalcPrn` | `jUpGrahLgnCalcPrn.vb` | `UpGrahas_Lagnas_Objects` | none |
| `kGrahBalaCalcPrn` | `kGrahBalaCalcPrn.vb` | `Graha_Bala_Calc_Printing` | none |
| `lAstakVarg` | `lAstakVarg.vb` | `Astak_Varg` | none |
| `m1Marriage_Muhurata` | `m1Marriage_Muhurata.vb` | `Marriage_Muhuratas` | `VivahMuhurtaDates`, `VivahMuhurtaPuja` |
| `mMatching` | `mMatching.vb` | `Matching_for_27Nak` | `MatchDet` |
| `nMatch_Making` | `nMatch_Making.vb` | `Kundli_Milaan_Detailed` | `MatchDet`, `Sign_Reading` |
| `oYogasWithGrammar` | `oYogasWithGrammar.vb` | `Astrology_Related_Grammar`, `Astrology_Math` | none in the index |
| `pNumerology` | `pNumerology.vb` | `Numerology` | `Numerology_Reading` |
| `qVarshPhal` | `qVarshPhal.vb` | `VarshPhalTajik` | `Plt9xHs12_Reading` |
| `rLalKitab` | `rLalKitab.vb` | `Lal_Kitab` | `Lal_Kitab_Digits`, `Plt9xHs12_Reading` |
| `sBioRhythms` | `sBioRhythms.vb` | `BioRhythms` | none |
| `tTodayzKaalShudhi` | `tTodayzKaalShudhi.vb` | `TodayzKaalShudhiMain` | none in the index |
| `modTheme` | `modTheme.vb` | `ApplyTheme` | none |

Table names in the last column come from `docs\LEGACY_INDEX.md`, which lists SQL tables the original VB6 file used. They were not re-proven by reading every SQL string in every module during this pass. Before you change a query, search the module for the table name.

`NumerologyMath` in `Nirmala\NumerologyMath.vb` is a second numerology path used by the new dashboard (`NumerologyMath.Calculate`). `pNumerology.Numerology` is the older text writer.

## Dependency sketch

```mermaid
flowchart TD
    Entry[aData_Entry.Cmd_OK] --> CP[Control_Panel]
    CP --> BA[Basic_Astronomy_Calc]
    BA --> ES[LBR_For_Earth_or_Sun]
    BA --> AN[a2Functions_Antronomy and Rest]
    CP --> PAN[Panchang_Calc_and_Print]
    CP --> GRA[PlanetsLongAndKundli_Printing_Janam_Patri]
    CP --> Rest[Dasha, varga, bala, yoga, match]
    Rest --> TT[tt and Tx]
    TT --> FILE[WriteTextGanit]
    PAN --> DB[(modDB)]
    GRA --> DB
```

Every horoscope module reads and writes globals in `zVariables` (`dPlt`, `iRasi`, `Tx`, `sFontName`, `dtBirth`, and many more). They are not passed as parameters. That is the main coupling in the program.
