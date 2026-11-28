# M01 — Shell, request, globals, database helper

## What this group does

It starts the window, carries the user's fields into the old form, and opens SQL Server. It does not compute a planet position.

## Files

| Piece | Path | Class or module |
|---|---|---|
| Host | `Nirmala\Program.vb` | `Program` |
| Bridge | `Nirmala\ShellBridge.vb` | `ShellBridge` |
| Window | `Nirmala.Ui\Shell\MainShell.vb` | `MainShell` |
| Menu keys | `Nirmala.Ui\Shell\AppNavigation.vb` | `AppMenus` |
| Parcel of fields | `Nirmala.Ui\Services\RunRequest.vb` | `RunRequest` |
| Saved report bytes | `Nirmala.Ui\Services\ReportShelf.vb` | `ReportShelf` |
| Globals | `Nirmala\Modules\zVariables.vb` | `zVariables` |
| SQL | `Nirmala\Modules\modDB.vb` | `modDB` |
| Small record helper | `Nirmala\Modules\AdoRs.vb` | `AdoRs` |
| Panchang SQL | `Nirmala.Ui\Panchang\PanchangDb.vb` | `PanchangDb` |
| Old theme hook | `Nirmala\Modules\modTheme.vb` | `modTheme.ApplyTheme` |

## Workflow — user clicks Generate on Detailed Horoscope

```mermaid
sequenceDiagram
    participant V as SharedHoroscopeEntryView
    participant M as MainShell
    participant P as Program
    participant B as ShellBridge
    participant E as aData_Entry
    participant C as Control_Panel
    V->>V: RunGenerate builds RunRequest
    V->>M: RunRequested
    M->>P: event handler
    P->>B: Run(request)
    B->>E: set Opt_Detailed and text boxes
    B->>E: RunFromShell
    E->>C: Control_Panel
    C-->>P: sLastPanel = DETAILED
    P->>P: ReportShelf.Keep
    P->>M: ShowPreview only when Print is used
```

For Detailed and Medium, `Program.vb` does not open a dashboard after Generate. It stores the report. Print then opens `TextGanitPreviewForm`. That matches the branch `ElseIf sLastPanel = "DETAILED" OrElse sLastPanel = "MEDIUM"`.

## RunRequest fields you will pass

Defined in `RunRequest.vb`. Important ones: `Kind`, `Name`, `Nick`, `Father`, `BirthDate`, `BirthTime`, `Morning`, `Male`, `Place`, `Remarks`, `Reference`, `Serial`, `SaveRecord`, `ShowTitle`, `Temp`, `SpecialNo`, `Language` (0 Hindi, 1 Punjabi, 2 English — see `ShellBridge.RunEntry`), `GirlName`, `GirlDate`, `GirlTime`, `GirlMorning`, `GirlPlace`, `Rashiwise`, `WithoutRashi`, `LalJanam`, palm lists.

`ShellBridge.RunEntry` writes these onto `Txt_Name`, `Txt_Dt`, `Txt_Time_Hr`, `Cmb_Place`, and the other controls listed in that method. A field that is not copied there never reaches the calculation, even if the new screen shows it.

## Globals you must not treat as local variables

`zVariables` holds `sChoice`, `Tx` (the report being built), `sFontName`, `dtBirth`, `dBirthTime`, `dLong`, `dLatt`, `dTimeZone`, `sNativeName`, `sGender`, and dozens of arrays. `sLastPanel` and `sSectionFault` live on `a1Action_Plan`, not in `zVariables`.

`Program.Main` sets `sLastPanel = ""` at the start of each run.

## modDB

```vb
modDB.ExecuteQuery(sql, params)      ' SELECT, returns DataTable
modDB.ExecuteNonQuery(sql, params)   ' INSERT, UPDATE, DELETE
modDB.ExecuteScalar(sql, params)     ' one value
```

`GetConnection` does not open the connection. `ExecuteQuery` fills a table without an explicit `Open` (the adapter opens it). `ExecuteNonQuery` and `ExecuteScalar` call `con.Open()`.

## AdoRs

`OpenQ(sql)` runs a query into a private table. `Field(name)` reads a column. `MoveNext` walks rows. Used where the VB6 code used a recordset (`MatchDet` is one caller named in the legacy index). It is not a second connection string. It uses `modDB`.

## When to edit

| Task | File |
|---|---|
| New input must reach the horoscope | `RunRequest`, the view that fills it, `ShellBridge.RunEntry`, and the old control on `aData_Entry` |
| Menu order | `AppMenus.TopOrder` only, if both bars must stay identical |
| Status text after a crash | `Program.OnThreadException` and `MainShell.ShowStatus` |
| Connection | `App.config` only. Do not hard-code a string in `modDB` |

## When not to edit

Do not put SQL in a view. Do not put colours in `ShellBridge`. Do not store a new global if a parameter will do — but if you are changing an existing calculation, it already expects the global. Replacing that pattern is a rewrite, not a small fix.
