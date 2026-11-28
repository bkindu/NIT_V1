# M07 — Panchang services

The Panchang menu is not the first page of a horoscope. That page is `Panchang_Calc_and_Print`. This module is the separate dashboard, finder, and file import.

## Classes

| Class | File | Role |
|---|---|---|
| `PanchangDashboardView` | `Views\PanchangDashboardView.vb` | One day: five limbs, sun times, calendar terms, chatur-ghatika, dosha |
| `MuhuratFinderView` | `Views\MuhuratFinderView.vb` | Search muhurat kinds over a range |
| `PanchangImportView` | `Views\PanchangImportView.vb` | Load a text file, preview, import, undo |
| `PanchangMath` | `Panchang\PanchangModels.vb` | Delegates the host filled in (`Day`, `HinduVaar`, `Rule`, `Lagna`, `Pooja`) |
| `PanchangSnapshot` | same file | One stored or calculated day |
| `MuhuratSearch` | `MuhuratSearch.vb` | Special row versus rule, Rahu, marriage hits |
| `MuhuratTables` | `MuhuratTables.vb` | Vaar names, chatur-ghatika clocks, date parse |
| `PanchangFileParser` | `PanchangFileParser.vb` | Sunrise and detail files |
| `ImportParsers` | `ImportParsers.vb` | CSV-style special and panchang rows |
| `FileImportService` | `FileImportService.vb` | `Commit`, `History`, `Undo` |
| `PanchangDb` | `PanchangDb.vb` | Connection and `Procedure` |
| `ImportBatchRepository` | `PanchangRepositories.vb` | `usp_import_batch_begin`, `finish`, `recent`, `undo` |
| `MuhuratSpecialRepository` | same | `usp_muhurat_special_range`, `usp_muhurat_special_insert` |
| `DoshaPeriodRepository` | same | `usp_dosha_period_covering`, and an insert procedure |
| `ChandraMasaRepository` | same | `usp_chandra_masa_name_on`, `usp_chandra_masa_insert` |
| `GuruTransitRepository` | same | `usp_guru_transit_rashi_on`, `usp_guru_transit_insert` |
| `VivahMuhurtaRepository` | same | `usp_vivah_date_range`, `usp_vivah_lagna_day`, insert date and lagna |
| `PanchangDailyRepository` | same | `usp_panchang_daily_find`, `insert`, `upsert` |

Procedure names above are the strings passed to `PanchangDb.Procedure` or the `CREATE OR ALTER PROCEDURE` lines in `SQL\05_panchang.sql`. The insert for dosha is split by the corrupted region of that file: the `CREATE` line was overwritten, and the parameter list resumes near the phrase `usp_dosha_period_insert`. Do not execute the file until that region is repaired. Repair is a database change; it was not done while writing this guide.

## Dashboard flow

```mermaid
flowchart TD
    A[User enters date and place] --> B[PanchangDashboardView.LoadDay]
    B --> C{Row in panchang_daily?}
    C -->|yes| D[PanchangSnapshot from SQL]
    C -->|no| E[PanchangMath.Day which is PanchangBridge.Read]
    E --> F[FnPanchang inside the calculation project]
    D --> G[ReportDataTable and KeyValueTable]
    F --> G
```

`PanchangDashboardView` comment in source: "Stored rows win. Otherwise FnPanchang fills the tables."

Buttons on that page raise `OpenFinder`, `OpenImport`, `PrintRequested`, `PlaceRequested`, `BackRequested`. `MainShell.ShowPanchang` wires them. Back returns to Detailed (`ShowShared(AppMenus.DetailedKey)`).

## Import flow

1. User picks a file and a kind (`_kind`), delimiter, encoding, date format (`_format`).
2. `ImportParsers.Parse` or `PanchangFileParser.Read` builds `ImportPreview`.
3. `_grid` shows the preview. `_import` is the Import button.
4. `FileImportService.Commit` opens a batch, inserts rows, finishes the batch.
5. `_history` lists batches. Undo calls `FileImportService.Undo` → `ImportBatchRepository.Undo` → `dbo.usp_import_batch_undo`.

Date formats recognised by tests: detail text `Month d, yyyy`, sunrise `d-mm-yyyy` including `1-03-2026`, and the older `dd.mm.yyyy` box left for csv files (`PanchangFileParserTests`).

## MySQL script

`SQL\04_panchang_mysql.sql` creates `import_batch`, `muhurat_type`, `muhurat_special`, `dosha_period`, `chandra_masa_start`, `guru_transit`, `vivah_muhurta_date`, `vivah_muhurta_lagna`, `panchang_daily`. The application class `PanchangDb` uses `SqlConnection` only. The MySQL script is not what the program runs.

## Failure the user sees

`PanchangDashboardView` returns the sentence `Panchang database is not connected.` when the database call fails. The dosha section can show `Panchang database is not connected, so doshas cannot be shown.` If the host did not set `PanchangMath`, the snapshot error is `Calculation is not connected.` That second sentence is what you see when you start `Nirmala.Ui` alone.


