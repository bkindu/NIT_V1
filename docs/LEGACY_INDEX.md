# LEGACY INDEX
> One line per file in `d:\NirmlaV2`. SQL tables only (real `FROM`/`INTO`/`UPDATE`). Status: TODO until converted.
> Startup: `aData_Entry`. Project file: `NirmlaV2.vbp`. Data: `Indu.mdb` (29 user tables).

| Legacy file | VB name | Type | Purpose | SQL tables | Status |
|---|---|---|---|---|---|
| Data_Entry.frm | aData_Entry | Form | Startup data entry | Record_F_Natives | DONE (UI + its own logic) |
| mdi_Nirmala.frm | mdi_Nirmala | Form | MDI shell, not startup | — | DONE (empty host) |
| Atlas.frm | Atlas | Form | Place lat/long editor | Place | DONE |
| Record.frm | Record | Form | Native search | Record_F_Natives | DONE |
| Text_Phalit.frm | Text_Phalit | Form | Phalit text (RichText) | Brg_Reading, Dasa_Reading, House_Reading, Lrd12xHs12_Reading, Misc, Nak27_Reading, Numerology_Reading, Plt9xHs12_Reading, Plt9xSign12_Reading, RasPrves9plts1950_2100, Sign_Reading, Upay, Yogas | DONE |
| Text_Ganit.frm | Text_Ganit | Form | Ganit text (RichText) | — | DONE |
| Muhurat.frm | Muhurat | Form | Muhurat / kaal shudhi (RichText) | — | DONE |
| Palmistry.frm | Palmistry | Form | Palmistry (RichText) | Brg_Reading, Numerology_Reading, Palmistry, Upay | DONE |
| Graphology.frm | Graphology | Form | Graphology (RichText) | — | DONE |
| YogResearch.frm | YogResearch | Form | Yoga research (RichText) | Record_F_Natives | DONE |
| Spl.frm | Display | Form | Display | — | DONE |
| zVariables.bas | zVariables | Module | Globals | — | DONE (declarations) |
| a3Functions_Gen.bas | a3Functions_Gen | Module | General helpers, place lookup | Place, Uday_Astha | DONE |
| a2Functions_Antronomy.bas | a2Functions_Antronomy | Module | Astronomy | — | DONE |
| 00_Earth_Sun.bas | Earth_Sun | Module | Earth/Sun | — | DONE |
| aBasic_Astronomy.bas | aBasic_Astronomy | Module | Basic astronomy | — | DONE |
| aPanchanga.bas | aPanchanga | Module | Panchanga | — | DONE |
| a1Action_Plan.bas | a1Action_Plan | Module | Action plan | — | DONE |
| a4Functions_Print_RTF.bas | a4Functions_Print_RTF | Module | RTF print + gdi32/user32 | — | DONE |
| a5Fill_Yearly_Muhurat_Data.bas | a5Fill_Yearly_Muhurat_Data | Module | Yearly muhurat fill | — | DONE |
| bPlanetsLongAndKundli_Printing.bas | bPlanetsLongAndKundli_Printing | Module | Planet longitudes / kundli print | — | DONE |
| cBhavaSpastaAndChalitKundli.bas | cBhavaSpastaAndChalitKundli | Module | Bhava spashta / chalit | — | DONE |
| eDashasAll.bas | eDashasAll | Module | Dashas | — | DONE |
| f16Vrg_Kundlies_CalcPrn.bas | f16Vrg_Kundlies_CalcPrn | Module | 16 varga kundlis | — | DONE |
| gSpl_LgnKundlies_CalcPrn.bas | gSpl_LgnKundlies_CalcPrn | Module | Special lagna kundlis | — | DONE |
| h16VrgTableGrahAvsthasCalcPrn.bas | h16VrgTableGrahAvsthasCalcPrn | Module | Varga table / avasthas | — | DONE |
| iPanchadhaKinshukadi.bas | iPanchadhaKinshukadi | Module | Panchadha maitri | — | DONE |
| jUpGrahLgnCalcPrn.bas | jUpGrahLgnCalcPrn | Module | Upagraha / lagna | — | DONE |
| kGrahBalaCalcPrn.bas | kGrahBalaCalcPrn | Module | Shadbala | — | DONE |
| lAstakVarg.bas | lAstakVarg | Module | Ashtakavarga | — | DONE |
| m1Marriage_Muhurata.bas | m1Marriage_Muhurata | Module | Marriage muhurta | VivahMuhurtaDates, VivahMuhurtaPuja | DONE |
| mMatching.bas | mMatching | Module | Match detail | MatchDet | DONE |
| nMatchMaking.bas | nMatch_Making | Module | Match making | MatchDet, Sign_Reading | DONE |
| oYogasWithGrammar.bas | oYogasWithGrammar | Module | Yogas | — | DONE |
| pNumerology.bas | pNumerology | Module | Numerology | Numerology_Reading | DONE |
| qVarshPhal.bas | qVarshPhal | Module | Varshphal | Plt9xHs12_Reading | DONE |
| rLalKitab.bas | rLalKitab | Module | Lal Kitab | Lal_Kitab_Digits, Plt9xHs12_Reading | DONE |
| sBioRhythms.bas | sBioRhythms | Module | Biorhythms | — | DONE |
| tTodayzKaalShudhi.bas | tTodayzKaalShudhi | Module | Today's kaal shuddhi | — | DONE |

Tables in `Indu.mdb` with no SQL reference in code (still migrate): `Aspect_of_Planets`, `Combustion_4_Uday_Astha`, `Dasa_Lordship_Reading`, `Gochar_Phal8Plts`, `Graha_Yuti`, `Mutual_Aspects_of_Plts`, `NakCharan108_Reading`, `Sign_Reading_Rnd`. `Data_Entry` comments mark several of these as incomplete.

Doc/text folders (`E`, `H`, `P`, `Palmistry`, `TextFiles_OldSystem`, `Img_MiscDoc_etc`) are content, not code. Not indexed per file.
