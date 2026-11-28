# 18 — Kundli OLD vs NEW regression harness

## 1. Architecture

```mermaid
flowchart TB
  input[Birth input Patiala 1981-02-08]
  newRun[NEW Control_Panel KUNDALI]
  snap[KundliSnapshot.FromEngine]
  export[JSON + CSV export]
  golden[Golden JSON Swiss Lahiri]
  oldGold[OLD Text_Ganit.TXT golden]
  compare[KundliCompare Layers 1-3]
  report[CSV + HTML PASS FAIL]
  input --> newRun --> snap --> export
  snap --> compare
  golden --> compare
  oldGold --> detailed[DetailedGoldenGenerate]
  compare --> report
```

| Side | Path | How to run |
|---|---|---|
| NEW | `Nirmala\Nirmala.vbproj` | `Control_Panel` with `sChoice="KUNDALI"` or UI Generate |
| OLD | `d:\NirmlaV2` (VB6 Indu) | Generate same birth; keep `Text_Ganit.TXT` |
| Golden #1 | `Nirmala.Tests\Golden\Kundli\patiala_1981_02_08.json` | Swiss Ephemeris / Lahiri table in this doc’s source prompt |
| OLD text golden | `Nirmala.Tests\Golden\Text_Ganit.TXT` | Full Detailed report byte-compare |

Export hook (NEW): `KundliSnapshot.FromEngine` → `WriteJson` / `WriteCsv` in `Nirmala\Chart\KundliSnapshot.vb`.

Driver: `powershell -File tools/kundli-compare.ps1`

## 2. Layers

| Layer | What | Pass rule |
|---|---|---|
| L1 Astronomy | longitude deg from `dPlt`, DMS fields | Lagna ≤ 12′, others ≤ 1′ |
| L2 Derived | sign index, house = HouseMath, nak/pada, vakri, Rahu−Ketu = 180° | exact / flag match |
| L3 Chart | each house box: `signNo` + planet codes | set equality of codes |
| L4 Cross | second run identical; `de-DE` culture still uses invariant decimals | determinism |

## 3. Ranked root causes (wrong box placement)

1. **0/1-based rashi** — `SignIndex` (0=Aries) vs `SignNo` (1=Aries) mixed when picking the diamond cell  
2. **Wrong house formula** — must be `((planetSign - lagnaSign + 12) mod 12) + 1` (`HouseMath.HouseOf`)  
3. **Rotation direction** — North Indian next sign is **left** (house 2), not clockwise  
4. **Rashi number painted as house index** — box chosen by sign instead of house  
5. **Timezone / longitude sign** — IST +5:30 / East positive; wrong UTC → wrong Lagna → whole chart rotates  
6. **Ayanamsa drift** — Lahiri vs other; shifts every longitude  
7. **Chalit vs Rashi** — board uses rashi houses; Chalit needs Bhava Madhya/Sandhi  
8. **Cell overwrite** — two planets in one house must append codes, not replace  
9. **60″ / 60′ carry** — e.g. Saturn `15:49:60` → `15:50:00`  
10. **ASCII parser vs engine** — Match dashboard reads `Print_Kundli_Sng` text; board uses `ChartBuilder.FromEngine`

## 4. Debugging procedure

1. Run `tools/kundli-compare.ps1` (or `dotnet test --filter KundliRegressionTests`).  
2. Open `%TEMP%\nirmala-kundli-regression\patiala_1981_02_08\compare.html`.  
3. If **L1 longitude** fails → fix `PlanetsLongLattDeclRet` / `DT2JDF` / ayanamsa / timezone.  
4. If **L1 OK** but **L2 houseNo** fails → fix `HouseMath` / `iRasi` indexing.  
5. If **L2 OK** but **L3 codes** fail → fix `NorthKundli` / `BoardSnapshot.FillGraha` / `Print_Kundli_Sng` layout.  
6. Compare `new_snapshot.json` houses to on-screen board and to ASCII in `Text_Ganit.Txt`.  
7. Re-run twice (determinism). Switch Windows locale to one with decimal comma; re-run.

## 5. Release checklist

- [ ] `KundliRegressionTests.Patiala1981_LayersAgainstGolden` PASS  
- [ ] `DetailedGoldenGenerate.WriteNativeDetailed` PASS  
- [ ] `ChartTests.Assemble_MatchesTheSampleHouses` PASS  
- [ ] Manual: same birth on UI board matches HTML L3 houses  
- [ ] Manual: print ASCII kundli houses match board  
- [ ] No `15:49:60` (or any 60″) left unnormalised in graha table  
- [ ] Additional golden slots filled when OLD CSV export exists (south / TZ / midnight / node boundary / sign boundary)

## 6. Additional golden cases (slots)

| Id | Intent | Input stub |
|---|---|---|
| `south_hemisphere` | Southern latitude | Sydney |
| `us_eastern` | Negative longitude / TZ | New York |
| `midnight` | 00:00 local | Patiala |
| `rahu_sign_boundary` | Node near 0°/30° | capture when found |
| `planet_sign_boundary` | Planet at sandhi | capture when found |

Fill expected DMS from OLD `KundliSnapshot`-equivalent export when available.
