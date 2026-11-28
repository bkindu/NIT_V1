# M02 — Astronomy and panchang maths

These modules turn a date, time, latitude, and longitude into Julian day, planet longitudes, sunrise, and panchang limbs (tithi, nakshatra, yoga, karana, vaar). They do not draw the window.

## Files and entries

| File | Entry | What it is for |
|---|---|---|
| `Nirmala\Modules\00_Earth_Sun.vb` | `LBR_For_Earth_or_Sun(At_JDE, E_or_S)` | VSOP87 series. Returns longitude, latitude, and radius as text separated by `\|`. `"S"` adds 180° to longitude and flips the latitude sign (from the conversion note and the function name; the body was not re-read line by line) |
| `Nirmala\Modules\aBasic_Astronomy.vb` | `Basic_Astronomy_Calc()` | Called first by `Control_Panel`. Sets Julian day, combustion, longitudes, lagna, daily motion, weekday. Sunrise and ishat kaal stay commented, as in the VB6 source (`docs\PROGRESS.md` and the module comment history) |
| `Nirmala\Modules\a2Functions_Antronomy.vb` | `FNDG`, `FNDM`, `FNR`, `FNFR`, `FNTGR`, `FNQ`, `iFNR`, `Chk_Validity_Dt`, `Cal_Nak_N_Charan`, `Ayanamsa_Calc`, `DT2JD`, `SunRiseSetTimeZST`, `FNSN`, `FNCS`, `FNTN`, `FNAT`, `FNASN`, `SunBriefSyn` | Rounding, dates, nakshatra, ayanamsa, sunrise text |
| `Nirmala\Modules\a2Functions_Antronomy_Rest.vb` | `FnPanchang`, `PlanetsLongLattDeclRet`, `DT2JDF`, `JD2DT`, `Mean_Planets`, `Sheeghroch`, `Hora_Sangya`, `VaarAnkHindu`, `Correction_Delta_T`, `RsiNum2RsiName`, `Grah9_Rasi_Pravesh_Dt_DataFile_Creation` | The long astronomy remainder. `FnPanchang` is what the panchang screen uses when no stored day exists |
| `Nirmala\Modules\aPanchanga.vb` | `Panchang_Calc_and_Print`, `ApplyTo` | Writes the first horoscope page and can fill `HoroscopeBoard` |
| `Nirmala\Modules\PanchangBridge.vb` | `Read`, `HinduVaar`, `RuleText`, `LagnaText`, `PoojaText` | The functions `Program.Main` assigns to `PanchangMath`. Not re-read line by line in this pass. Open this file before changing a panchang number |
| `Nirmala\Modules\a5Fill_Yearly_Muhurat_Data.vb` | `Chandra_Masa_Dates`, `Muhurat_Dosha_Manual`, `Muhurta_Data` | Yearly dosha and muhurat date lists kept in code |

## Workflow

```mermaid
flowchart TD
    A[Birth date time place] --> B[Chk_Validity_Dt and place lookup]
    B --> C[DT2JDF / DT2JD]
    C --> D[Basic_Astronomy_Calc]
    D --> E[LBR_For_Earth_or_Sun]
    D --> F[PlanetsLongLattDeclRet]
    F --> G[dPlt and iRasi in zVariables]
    G --> H[FnPanchang or Panchang_Calc_and_Print]
```

Place coordinates come from the `Place` table through `FillPlacesInCombo` / `Place_LaustFocus` in `a3Functions_Gen.vb`, after the screen has put a place line into `Cmb_Place`.

## Date check

`Chk_Validity_Dt` in `a2Functions_Antronomy.vb` is the legacy date validator. The new screens also check dates in the view (for example numerology). If the two disagree, the report follows the old function, because `aData_Entry` still runs it.

## Tables

These modules are marked with no SQL table in `docs\LEGACY_INDEX.md`, except the place lookup which is in `a3Functions_Gen` (`Place`, `Uday_Astha`).

## What not to change casually

- `dRCN` in `zVariables` (`57.2957795`, degrees per radian).
- The order of calls inside `Basic_Astronomy_Calc`. Later modules assume `dPlt` is already filled.
- Commented sunrise lines inside `Basic_Astronomy_Calc`. They were left commented to match VB6.

## How to test a maths change

1. Note a known birth: the project diary uses Native, 08.02.1981, 07.47 AM, Patiala.
2. Generate Detailed.
3. Compare `Text_Ganit.Txt` with `Nirmala.Tests\Golden\Text_Ganit.TXT`.
4. Run `dotnet test Nirmala.Tests\Nirmala.Tests.vbproj`.
5. `PanchangRulesTests` and `PanchangFileParserTests` cover the panchang file rules, not the full VSOP87 series.
