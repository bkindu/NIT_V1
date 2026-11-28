# M04 — Match making, marriage muhurat, yogas

## Match Making (menu key `match`)

| Step | File | What happens |
|---|---|---|
| Screen | `Nirmala.Ui\Views\SharedHoroscopeEntryView.vb` | Boy fields are the main birth fields. Girl fields are `_girlName`, `_girlBorn`, `_girlHour`, `_girlMinute`, `_girlAm`, `_girlPm`, `_girlPlace`. Options `_rashiwise`, `_withoutRashi` |
| Request | `ShellBridge.RunEntry` when `Kind = "MATCH_MAKING"` | Copies girl boxes onto `Txt_Name_F`, `Txt_Dt_F`, `Txt_Time_Hr_F`, `cmb_Place_F`, and the muhurat checkboxes |
| Choice | `aData_Entry` | `sChoice = "MATCH_MAKING"` |
| Calculation | `Nirmala\Modules\nMatch_Making.vb` | `Kundli_Milaan_Detailed` |
| Extra melapak inside Detailed only | `Nirmala\Modules\mMatching.vb` | `Matching_for_27Nak` |
| Result screen | `Nirmala.Ui\Views\MatchMakingDashboardView.vb` | `Program.vb` reads the stored bytes as Windows-1252 and calls `shell.ShowMatchResult` |
| Parser | `Nirmala.Ui\Services\MatchReport.vb` | `MatchSheet`, `MatchKoot`, `MatchFact`, `MatchFinding` |

`MatchMakingView.vb` is a second boy/girl screen. Nothing constructs it. Do not edit it and expect the running Match page to change.

Tables named by the legacy index: `MatchDet`, `Sign_Reading`. Confirm with a search in `nMatch_Making.vb` before you alter columns.

Marriage date lists used by muhurat code: `Marriage_Muhuratas` and `SUR_GUR_Shudhi` in `m1Marriage_Muhurata.vb`. Tables: `VivahMuhurtaDates`, `VivahMuhurtaPuja`. The diary says the Guru table in that module stops at 5 April 2021.

`Marriage_Muhurata_10Dosh` is in `a3Functions_Gen.vb`.

## Muhurat (menu key `muhurat`)

The shell opens `MuhuratView`, not the old form, as the page. Generate raises `RunRequested`. `ShellBridge` handles `Kind = "MUHURAT"` in `RunMuhurat` (method body not copied here; open `ShellBridge.vb` below `Run`). The host then calls `shell.ApplyMuhuratReport(bridge.LastMuhuratText)`, and `MuhuratView.ShowPrinted` shows it in `_report` (Courier New 10).

The old form `Nirmala\Forms\Muhurat.vb` still contains `Abhijit_Muhurat`, `Chatur_Ghatika_Muhurata`, `Rahu_Kaal`, `Pusya`, `Sarvarth_Sidhi_Yog_Etc`, `Grih_Arambh_Muhurata`, `New_Grih_Parvesh_Muhurata`, `Old_Grih_Parvesh_Muhurata`, `Shop_Muhurata`, `Check_Dosha_and_Print`. `Control_Panel` also does `New Muhurat()` and `Show()` when `sChoice = "MUHURAT"`. So both the new page and the old window can appear. Check `RunMuhurat` before removing either.

`tTodayzKaalShudhi.vb` `TodayzKaalShudhiMain` is the long kaal-shuddhi routine (file is thousands of lines). `Muhurat.cmd_Kaal_Shudhi` calls into that area.

## Research (menu key `research`)

| Screen control | Old control it must feed |
|---|---|
| `ResearchToolView` `_yog1`…`_yog6` | `YogResearch` `OptYog1`…`OptYog6` |
| `_planet`, `_house`, `_mode`, `_rashi`, `_maha`, `_pair`, `_yutiHouse`, `_yutiMode` | `Cmb_Planet`, `Cmb_House`, `Cmb_Mode`, `Cmb_Grh_Rsi`, `Cmb_5MahaPurush`, `Cmb_Conjunction`, `Cmb_Yuti_House`, `Cmb_Yuti_Mode` |
| `_query`, `_remarksOn`, `_remarks` | `tbSearchWordingDirect`, `chkWriteDirectQuerry` |
| topic checkboxes | `lst_Major_Spheres_of_Life` |

`ShellBridge` uses `RESEARCH` and `RESEARCH_LIFE`. `YogResearch.RunYogasFromShell` and `RunLifeFromShell` are the entry points. SQL reads `Record_F_Natives` (legacy index). Output still goes to `.\Text_Ganit.Txt`.

`oYogasWithGrammar.Astrology_Related_Grammar` is the yoga text inside a Detailed horoscope. It is not the Research screen. `Astrology_Math` is the helper that must zero arrays instead of erasing them.

## Workflow

```mermaid
flowchart LR
    A[Match fields on SharedHoroscopeEntryView] --> B[RunRequest Kind MATCH_MAKING]
    B --> C[Hidden aData_Entry Opt_Match]
    C --> D[Kundli_Milaan_Detailed]
    D --> E[Text_Ganit.Txt]
    E --> F[MatchReport.Read]
    F --> G[MatchMakingDashboardView]
```
