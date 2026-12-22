# UI migration queue

Rule: one screen per turn. After migrating, run `tools/check-ui.ps1 -UpdateBaseline`, set status to `done`, note the date.
Status: `todo` | `doing` | `done` | `blocked (reason)`.

| # | Screen / file | Type | Target image | Status | Notes |
|---|---|---|---|---|---|
| 1 | Theme.vb (tokens, TextPrimary -> Heading/BodyText, Focus maroon, Mono, ReadingFont, spacing tokens) | theme | - | todo | do first |
| 2 | Shared shell: ChromeForm, AppTitleBar, MasterShell, menu bar, tab strip, sidebar, status bar | shell | 03 | todo | Home + the same 15 modules everywhere |
| 3 | Shared parts: CommandBar, FormCard, FormGrid, FieldBlock, ActionBar, ReportPage, ReportSection, KeyValueTable, ThemedGrid, ProgressMeter, ChartPanel | components | 03, 04 | todo | see skill snippets |
| 4 | DataEntryView | entry | 04 | todo | remove tagline/circles, Generate (OK) |
| 5 | DetailedHoroscopeEntryView + SharedHoroscopeEntryView | entry | 04 | todo | decide duplicates first |
| 6 | MatchMakingView | entry | 04 | todo | Male/Female cards |
| 7 | MatchMakingDashboardView | report | 03 | todo | Theme.Success / AccentFemale |
| 8 | NumerologyEntryView | entry | 04 | todo | |
| 9 | NumerologyDashboardView | report | 06 | done | 2026-10-25 shared report sheet |
| 10 | PanchangDashboardView | report | 01 | done | 2026-11-29 shared `PanchangRows`: Starts/Ends, karana rows, moonrise/moonset, kaal table (Rahu, Gulika, Yamaganda, Abhijit); calendar without absolute rows |
| 10a | HomeView (new, start page) | report | 01 | done | 2026-11-29 full width: zodiac cards, panchang with running-item highlight, kaal, Sun and Moon, mantra flash card |
| 10b | MainShell + SidebarMenu | shell | 03 | done | 2026-11-29 docked chrome (no SetBounds), collapsible sidebar (toggle row, Ctrl+B, View menu, remembered in ui-prefs.txt), Home first |
| 11 | PanchangImportView | entry+grid | 04 | todo | ThemedGrid |
| 12 | MuhuratFinderView / MuhuratView | entry+report | 04 | todo | finder uses shared controls; MuhuratView still listed |
| 13 | HoroscopeBoardView | report | 05 | todo | top band is two columns: kundli over strength, 12 divisions on the right |
| 14 | LalKitabVarshView | report | 03 | done | 2026-10-25 shared report sheet. Varsh Phal dashboard is VarshPhalDashboardView. Graphology uses the same fonts and buttons |
| 15 | PrashanKundliView | entry | 04 | todo | |
| 16 | PalmistryView / PalmistryResultView | entry+report | 04, 03 | todo | Chip control |
| 17 | ResearchToolView | entry+grid | 04 | todo | |
| 18 | SearchRecordForm | dialog | 04 | todo | |
| 19 | TextGanitPreviewForm | preview | - | todo | colours via ReportInk |
| 20 | All remaining forms found by `tools/check-ui.ps1` | any | - | todo | take from tools/ui-baseline.txt |
