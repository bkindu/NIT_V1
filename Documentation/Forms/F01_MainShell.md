# F01 — MainShell (the application window)

## Form details

| Item | Value |
|---|---|
| Class | `MainShell` |
| Base | `ChromeForm` |
| File | `Nirmala.Ui\Shell\MainShell.vb` |
| Designer file | none |
| Title at startup | `Niraml V2 — Data Entry Sheet` (`Caption`) |
| Purpose | Holds every page, the menus, and the status bar |
| Opened by | `Nirmala\Program.vb` `Application.Run(shell)` |
| Opens | Every view in the form index, plus `Atlas` indirectly |

## Layout

```
MainShell
 ├── TitleBar          AppTitleBar, top, height Theme.TitleBarHeight (48, scaled)
 ├── _mainMenu         MenuStrip, under the title
 ├── _nav              ModuleNavigationBar, under the menu (design height 76)
 ├── ContentHost
 │    ├── _menu        SidebarMenu, left, width Theme.SidebarMinWidth (220)
 │    └── _pages       Panel, fill, back Theme.Window
 └── _status           StatusStripBar, bottom, Theme.StatusBarHeight (32)
```

`PlaceChrome` uses `SetBounds`. Dock on these chrome pieces is `None` because the title bar, menu, and nav must stack in a fixed order. The page inside `_pages` uses `Dock = Fill`.

## Controls and events

| Name | Type | Purpose | Handler |
|---|---|---|---|
| `TitleBar` | `AppTitleBar` | Caption, min, max, close | inherited from `ChromeForm` |
| `_mainMenu` | `MenuStrip` | File Edit View Tools Help | `BuildMainMenu` |
| `_nav` | `ModuleNavigationBar` | Top module strip | `OnNav` |
| `_menu` | `SidebarMenu` | Left module list | `OnMenu` |
| `_pages` | `Panel` | Current screen | `Swap` |
| `_status` | `StatusStripBar` | Left product text, right state | `ShowStatus`, view `StatusChanged` |

### File menu (`BuildMainMenu`)

| Item | Shortcut | Action |
|---|---|---|
| New entry | Ctrl+N | `ShowDetailed` |
| Open record | Ctrl+O | `ShowSearch` |
| Save | Ctrl+S | `SharedHoroscopeEntryView.RunGenerate` |
| Export PDF | Ctrl+E | `PrintOpenReport` |
| Print | Ctrl+P | `PrintOpenReport` |
| Exit | Alt+F4 | `Close` |

Save and the Edit menu call `RunSheet`. If the page is not `SharedHoroscopeEntryView`, the status becomes `Open a data entry screen first.`

### Edit menu

| Item | Shortcut | Method on the shared entry |
|---|---|---|
| Refill previous data | Ctrl+R | `RunRefill` |
| Clear form | Ctrl+L | `ClearForm` |
| Select all topics | none | `SelectAllTopics` |
| Clear topics | none | `ClearAllTopics` |

### View menu

| Item | Action |
|---|---|
| Show title etc. | `ToggleShowTitle` |
| Data file | `ToggleDataFile` |
| Full screen | F11, `ToggleFullScreen` |

### Tools and Help

| Item | Action |
|---|---|
| Place database | raises `PlaceRequested("")` → Atlas |
| Settings | disabled. Click does not run. Status text would be `Ready` |
| User guide | F1. Status: `Enter the birth details, then Generate.` |
| About Niraml V2 | Status: `Niraml V2 \| Astrology Software` |

There is no separate Help window.

## Status bar

`ShowStatus` sets `LeftText` to the message and `StateText` to `Error`. Normal pages set `LeftText` to `Niraml V2 | Astrology Software` and `StateText` to `Ready`.

## Styling

| Element | Defined in |
|---|---|
| Menu back and text | `BuildMainMenu`: `Theme.Card`, `Theme.BodyText`, `Theme.Small` |
| Page background | `_pages.BackColor = Theme.Window` (`#F8F0DF`) |
| Sidebar width | `Theme.SidebarMinWidth` |
| Title and status heights | `Theme.TitleBarHeight`, `Theme.StatusBarHeight`, scaled with `Theme.Px` |

The class comment still says "blue title bar". The colours in `Theme` are maroon (`DeepMaroon` `#841A2B`). Trust `Theme` and `AppTitleBar`, not that comment.

## How to change the window

### Change the title

`MainShell` assigns `Caption` in each `Show*` method. Example: Detailed uses `Niraml V2 — Data Entry Sheet`. Change that string. Visual impact: title-bar text. Side effect: none on calculation.

### Add a menu item

In `BuildMainMenu`, `file.DropDownItems.Add(Item("My item", Keys.None, Sub() ...))`. `Item` is the private function in the same file. If the action needs the entry form, use `RunSheet`. Test: open the menu with the mouse and with the shortcut. Confirm Bio-rhythms still shows the "open a data entry screen" status for Ctrl+S, because that page is `DataEntryView`.

### Change module order

Edit `AppMenus.TopOrder` only. `EntryRail` and `DetailedOrder` return `TopOrder()`. `ChoiceOrder`, `MatchOrder`, and `PrashanOrder` are different lists. Search for `SetItems` before you assume every screen uses `TopOrder`. `ShowPrashan` uses `DetailedOrder`, which currently equals `TopOrder`.

### Resize behaviour

The window starts maximised. F11 toggles maximised and normal. There is no stored custom size. Minimum constants exist on `Theme` but this file does not assign `MinimumSize` in the constructor that was read. If the window can shrink below 1280, set `MinimumSize` in `MainShell.New` using `Theme.Px`.

## Keyboard

Shortcuts above, plus whatever the child view handles (Enter to next field is on the entry view, not here). Esc is not handled in `MainShell.New`.
