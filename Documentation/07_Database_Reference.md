# 07 — Database reference

## Database name

`NirmalaDB` on SQL Server. The checked-in server is `(localdb)\MSSQLLocalDB` with Windows authentication (`Integrated Security=True`). No SQL password is stored in `App.config`.

The application does not create the database. You run the scripts yourself. `01_schema.sql` creates the database if it is missing, then creates each missing table. It does not alter a table that already exists.

## Access methods

| Code | Use |
|---|---|
| `modDB.ExecuteQuery` | SELECT into a `DataTable` |
| `modDB.ExecuteNonQuery` | INSERT, UPDATE, DELETE |
| `modDB.ExecuteScalar` | one value |
| `AdoRs` | small recordset-style reader over `modDB` |
| `PanchangDb.Procedure` | stored procedures for panchang only |

There is no trigger, no view, and no scalar function in `01_schema.sql`. The only index created there, besides primary keys, is `IX_Place_Place` on `Place.Place`.

Pass-1 rules, written at the top of `01_schema.sql`: no third-normal-form split, no audit columns, no foreign keys. A delete does not cascade. Orphan text is possible.

## Chart and reading tables (`SQL\01_schema.sql`)

| Table | Purpose | Used by | Important columns |
|---|---|---|---|
| `Aspect_of_Planets` | Aspect text per planet | not referenced in the legacy index. Present in the database script | PK `Aspects` |
| `Brg_Reading` | Birth reading paragraphs | Palmistry, Text_Phalit | PK `ID_Brg` |
| `Combustion_4_Uday_Astha` | Combustion dates | legacy index: no SQL in the old code | PK `RowId` identity |
| `Dasa_Lordship_Reading` | Dasha lord text | legacy index: no SQL in the old code | PK `RowId` identity |
| `Dasa_Reading` | Dasha readings | Text_Phalit | PK `ID` |
| `Gochar_Phal8Plts` | Transit readings | legacy index: no SQL in the old code | PK `ID` |
| `Graha_Yuti` | Conjunction text | legacy index: no SQL in the old code | see script |
| `House_Reading` | House text | Text_Phalit | see script |
| `Lal_Kitab_Digits` | Lal Kitab numbers | `rLalKitab` | see script |
| `Lrd12xHs12_Reading` | Lord in house | Text_Phalit | see script |
| `MatchDet` | Match scores | `mMatching`, `nMatch_Making` | see script |
| `Misc` | Miscellaneous lines | Text_Phalit | see script |
| `Mutual_Aspects_of_Plts` | Mutual aspects | legacy index: unused by SQL | see script |
| `Nak27_Reading` | 27 nakshatra texts | Text_Phalit | see script |
| `NakCharan108_Reading` | 108 charan texts | legacy index: unused by SQL | see script |
| `Numerology_Reading` | Number texts | `pNumerology`, Palmistry | see script |
| `Palmistry` | Palm line texts | `Palmistry.vb` | PK `Palm_ID` |
| `Place` | Cities, latitude, longitude, zone | Atlas, every place combo | `Place`, `Country`, `Latt`, `Long`, `TimeZone`, `SMTCorr`. PK `RowId` |
| `Plt9xHs12_Reading` | Planet in house, including Lal and gochar | Text_Phalit, Varsh, Lal Kitab | PK `ID` |
| `Plt9xSign12_Reading` | Planet in sign | Text_Phalit | PK `ID` |
| `RasPrves9plts1950_2100` | Sign ingress 1950–2100 | Text_Phalit gochar | PK `ID` |
| `Record_F_Natives` | Saved birth records | Data entry save, Record search, Yog research | PK `SN`. Name `Native_Name`, `sBirth_Dt`, `sBirth_Time`, `Birth_Place`, planet columns `Asc` through `Ket` |
| `Sign_Reading` | Rashi text | Text_Phalit, match | PK `ID` |
| `Sign_Reading_Rnd` | Rounded sign text | legacy index: unused by SQL | see script |
| `Uday_Astha` | Rising and setting | `Uday_Astha` function | PK `RowId` |
| `Upay` | Remedies | Text_Phalit, Palmistry | see script |
| `VivahMuhurtaDates` | Marriage dates | `m1Marriage_Muhurata` | see script |
| `VivahMuhurtaPuja` | Marriage puja | `m1Marriage_Muhurata` | see script |
| `Yogas` | Yoga text | Text_Phalit | see script |

"Used by" follows `docs\LEGACY_INDEX.md` plus the modules named in this guide. A table marked unused can still be read by a query that the index missed. Search the `.vb` files for the table name before you drop it.

`Record_F_Natives.SN` is the primary key and is not an identity column. The save must supply `SN`. The conversion diary says an insert that omits `SN` is rejected by SQL Server.

Dates of birth are stored as `sBirth_Dt` text, not as `datetime`. Do not assume you can `ORDER BY` them as dates.

## Panchang tables (`SQL\05_panchang.sql`, the part before the damage)

| Table | Purpose | Repository |
|---|---|---|
| `import_batch` | One file import | `ImportBatchRepository` |
| `muhurat_type` | Codes such as `GRIH_ARAMBH`, `VIVAH` | merged in the script |
| `muhurat_special` | Special muhurat rows | `MuhuratSpecialRepository` |
| `dosha_period` | Dosha from-to | `DoshaPeriodRepository` |
| `chandra_masa_start` | Lunar month start | `ChandraMasaRepository` |
| `guru_transit` | Jupiter sign | `GuruTransitRepository` |
| `vivah_muhurta_date` | Marriage muhurat dates | `VivahMuhurtaRepository` |
| `vivah_muhurta_lagna` | Lagna rows for those dates | `VivahMuhurtaRepository` |
| `panchang_daily` | One stored day | `PanchangDailyRepository` |

These are separate from `VivahMuhurtaDates` (the chart-database table). Do not mix the two names.

## Stored procedures the repositories call

| Procedure | Repository method |
|---|---|
| `dbo.usp_import_batch_begin` | `ImportBatchRepository.Begin` |
| `dbo.usp_import_batch_finish` | `Finish` |
| `dbo.usp_import_batch_recent` | `ImportBatchRepository.Recent` |
| `dbo.usp_import_batch_undo` | `Undo` |
| `dbo.usp_muhurat_special_range` | `MuhuratSpecialRepository.ForRange` |
| `dbo.usp_muhurat_special_insert` | `Insert` |
| `dbo.usp_dosha_period_covering` | `DoshaPeriodRepository.Covering` |
| `dbo.usp_dosha_period_insert` | `DoshaPeriodRepository.Insert` |
| `dbo.usp_chandra_masa_name_on` | `ChandraMasaRepository.NameOn` |
| `dbo.usp_chandra_masa_insert` | `Insert` |
| `dbo.usp_guru_transit_rashi_on` | `GuruTransitRepository.RashiOn` |
| `dbo.usp_guru_transit_insert` | `Insert` |
| `dbo.usp_vivah_date_range` | `VivahMuhurtaRepository.Dates` |
| `dbo.usp_vivah_lagna_day` | `Lagnas` |
| `dbo.usp_vivah_date_insert` | `InsertDate` |
| `dbo.usp_vivah_lagna_insert` | `InsertLagna` |
| `dbo.usp_panchang_daily_find` | `PanchangDailyRepository.Find` |
| `dbo.usp_panchang_daily_insert` | `Insert` |
| `dbo.usp_panchang_daily_upsert` | `UpsertParsed` |

## Broken script

`SQL\05_panchang.sql` line 292 is `CREATE OR ALTER PROCEDURE dbo.ROLE` followed by an English UI prompt, not SQL. The dosha insert procedure's `CREATE` line was overwritten. Later `CREATE OR ALTER PROCEDURE` statements for chandra masa, guru, vivah, and panchang daily are real SQL again. Running the file from the top fails at `dbo.ROLE`.

`SQL\04_panchang_mysql.sql` is MySQL. The program never opens it.

## Operation flow — save a native

```mermaid
flowchart LR
    A[Save yes on Detailed] --> B[ShellBridge sets Opt_SaveY]
    B --> C[aData_Entry.Cmd_OK]
    C --> D[INSERT Record_F_Natives]
    D --> E[modDB.ExecuteNonQuery]
```

The exact `INSERT` text is in `aData_Entry.vb` (search `Record_F_Natives`). It was not copied here so this guide does not drift from the query.

## Operation flow — load a place

`PlaceCatalog.LoadLines` reads `Place`. Atlas `cmdSave_Click` inserts. `cmdUpdate_Click` updates. `cmdDelete_Click` deletes. All through `modDB`.

## Secrets

Do not paste the connection string into a screenshot if you later add a password. The current file uses Windows login. `PanchangDb` and `modDB` both refuse to start when the `NirmalaDB` entry is missing.
