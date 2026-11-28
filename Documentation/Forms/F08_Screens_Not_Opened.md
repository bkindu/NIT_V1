# F08 — Screens present in source but not opened

A search of `*.vb` files found no `New DetailedHoroscopeEntryView` and no `New MatchMakingView`.

## DetailedHoroscopeEntryView

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\DetailedHoroscopeEntryView.vb` |
| Status | Not used by `MainShell` |
| Replacement | `SharedHoroscopeEntryView` with mode `detailed` |

The file still has its own `_name` and the rest of an entry form. Changing it does not change the running Detailed screen. If you need a behaviour change, edit `SharedHoroscopeEntryView`.

Before deleting it, search again. This guide only proves it was unused on 25 October 2026.

## MatchMakingView

| Item | Value |
|---|---|
| File | `Nirmala.Ui\Views\MatchMakingView.vb` |
| Status | Not used by `MainShell` |
| Replacement | `SharedHoroscopeEntryView` mode `match`, then `MatchMakingDashboardView` |
| Note | Contains one `MessageBox` call |

It has `_male` and `_female` of type `BirthSide`, plus `_rashiwise` and `_withoutRashi`. The live match fields are the `_girl*` fields on the shared sheet.

## NiramalUI_VB

`NiramalUI_VB\MatchMakingForm.vb` and `NiramalUI_VB\UI\*` are an older experiment. They are not in `NirmalaAstro.slnx`. Building the solution does not compile them.

## mdi_Nirmala as a startup window

The class exists and can be constructed, but `Program.Main` does not construct it. Do not set it as the startup form.

## What this means when you add a feature

Copy `SharedHoroscopeEntryView` or a `ReportPage` screen. Do not copy `DetailedHoroscopeEntryView` or `MatchMakingView` or a form from `NiramalUI_VB`.
