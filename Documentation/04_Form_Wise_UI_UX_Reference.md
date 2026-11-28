# 04 — Form and screen reference

Every screen the project contains is listed here. Detail is in the `Forms` folder. None of these screens is a Visual Studio `.Designer.vb` layout except the old forms in `Nirmala\Forms`. The new screens build their controls in code (`Build` methods). You change them by editing that code, not by dragging on a design surface.

## How a screen is opened

`MainShell.OnMenu` (`Nirmala.Ui\Shell\MainShell.vb`):

| Menu key | Method | Class the user sees |
|---|---|---|
| `detailed`, `kundli`, `medium`, `match`, `varsh`, `lal` | `ShowShared` | `SharedHoroscopeEntryView` |
| `search` | `ShowSearch` | `SearchRecordForm` dialog |
| `muhurat` | `ShowMuhurat` | `MuhuratView` |
| `panchang` | `ShowPanchang` | `PanchangDashboardView` |
| `prashan` | `ShowPrashan` | `PrashanKundliView` |
| `research` | `ShowResearch` | `ResearchToolView` |
| `palmistry` | `ShowPalmistry` | `PalmistryView` |
| `numerology` | `ShowNumerologyEntry` | `NumerologyEntryView` |
| `bio`, `graph` (anything not listed above) | `ShowBirth` | `DataEntryView` |

After a calculation, the host replaces the page:

| Result | Method | Class |
|---|---|---|
| Kundli or Prashan | `ShowBoard` | `HoroscopeBoardView` |
| Numerology | `ShowNumerology` | `NumerologyDashboardView` |
| Match | `ShowMatchResult` | `MatchMakingDashboardView` |
| Lal Kitab | `ShowLalKitab` | `LalKitabVarshView` |
| Palm | `ShowPalmResult` | `PalmistryResultView` |
| Muhurat text | `ApplyMuhuratReport` | stays on `MuhuratView` |
| Print | `ShowPreview` in `Program.vb` | `TextGanitPreviewForm` |
| Place editor | `ShowAtlas` | `Atlas` |

Panchang page buttons open `MuhuratFinderView` and `PanchangImportView` without a new menu key.

`Swap` removes the previous page and disposes it. Going back creates a new page. Unsaved typing on the old page is gone.

## Files

| Document | Screens |
|---|---|
| [Forms/F01_MainShell.md](Forms/F01_MainShell.md) | Main window, menu, title bar, status bar |
| [Forms/F02_SharedHoroscopeEntry.md](Forms/F02_SharedHoroscopeEntry.md) | Detailed, Medium, Kundli, Varsh, Match, Lal entry |
| [Forms/F03_Result_Boards.md](Forms/F03_Result_Boards.md) | Horoscope board, match dashboard, Lal dashboard, numerology dashboard |
| [Forms/F04_Panchang_Screens.md](Forms/F04_Panchang_Screens.md) | Panchang, finder, import, muhurat entry |
| [Forms/F05_Palm_Numerology_Research_Search.md](Forms/F05_Palm_Numerology_Research_Search.md) | Palm, numerology entry, research, search, prashan, bio/graph entry |
| [Forms/F06_TextGanitPreview.md](Forms/F06_TextGanitPreview.md) | Print preview |
| [Forms/F07_Legacy_Forms.md](Forms/F07_Legacy_Forms.md) | All `Nirmala\Forms` windows |
| [Forms/F08_Screens_Not_Opened.md](Forms/F08_Screens_Not_Opened.md) | Views that exist but are not shown |

## Shell that every new page sits in

```
MainShell (ChromeForm)
 ├── TitleBar (AppTitleBar)
 ├── _mainMenu (MenuStrip) File, Edit, View, Tools, Help
 ├── _nav (ModuleNavigationBar) 15 modules
 ├── ContentHost
 │    ├── _menu (SidebarMenu) same 15 modules
 │    └── _pages
 │         └── current view (Dock Fill)
 └── _status (StatusStripBar)
```

`PlaceChrome` sets the bounds. It does not use `Location` for the page content. The page itself should dock and flow.

Minimum window: `Theme.MinimumWindowWidth` 1280, `Theme.MinimumWindowHeight` 720. The form starts maximised.

## Styling rule for every new screen

Colours and fonts come from `Nirmala.Ui\UI\Theme.vb`. Spacing numbers that are design pixels should go through `Theme.Px(control, pixels)` when they must scale. Several views still pass raw numbers to `Padding` (for example `LalKitabVarshView` uses `Padding(16, 8, 16, 8)`). Those do not scale. See [09_UI_UX_Design_System.md](09_UI_UX_Design_System.md).
