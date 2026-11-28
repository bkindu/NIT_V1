# UI changelog

## 2026-10-15 form layout
- Kundli, match, detailed, varsh, prashan, numerology, palmistry, lal kitab, bio-rhythms and graphology use the artboard arrangement: short fields, gender and AM/PM on the same row, place list with Add / Edit Place, options or life topics on the right, Refill and Refresh inside the card, Exit and Generate at the bottom right.
- Muhurat, search, research and horoscope output use the same two-column artboard layout. Selected radios and checks are red.

## 2026-10-15 redesigned screens
- Sidebar is navy `#1D1B3A` with group labels and a red `#D92D20` active item. Brand reads Niramal V2 / Nirmala Astrology.
- Page background is cream `#F6F3EE`. Primary buttons are red. Kundli captions: Generate, Exit, Refill Previous Data, Refresh, Add / Edit Place.
- Hindi / Pbi / Eng sits on the page header. The same `Opt_Font_*` radios still set the reading font.
- Horoscope page keeps the North Indian chart and the horizontal reading.

## 2026-10-12 palette and chart
- Page, cards, and the sidebar use the warm cream and saffron orange of the sample. Active menu item is the orange pill.
- The horoscope page draws a North Indian lagna chart from the houses already calculated (`iHsOfPlt`, `Lag`). Planet colors follow the sample. The reading box stays under the chart.

## 2026-10-12 layout
- Pages fill the main window. Cards use the full width, so names, dates and places are no longer clipped.
- Reading boxes (horoscope, life reading, muhurat, palmistry, graphology, research) use the remaining height.
- Sidebar labels keep their full text. A gold line sits under the title and above the buttons.
- Empty cards, such as Match on a kundli, stay hidden until that choice needs them.

## 2026-10-11 forms
Each form now uses `PageShell`: title, scrolling cards, and a bottom bar. Control names, handlers, and calculations are unchanged. Named text boxes, radios, and checkboxes stay the real controls so the existing show/hide logic still runs. Build: 0 warnings.

- **aData_Entry** — Cards: Person, Match, Notes, Life spheres. Choice radios stay off-screen for the sidebar. Primary caption follows the selected calculation (`Show horoscope`, `Create match report`, and the other choices). `Clear form`, `Restore previous entries`, `Places`, `Close`.
- **Text_Ganit** — Reading card. `Print`, `Reload reading`, `Print horoscope`, `Life reading`, `Close`.
- **Muhurat** — When and where, Muhurat, Files, Result. `Show muhurat` is primary.
- **Text_Phalit** — Topic and Reading. `Show reading` is primary.
- **Record** — Find card. `Search` is primary. `Delete` is the danger button.
- **Atlas** — Place card. `Save` is primary. `Delete` is the danger button. Locked fields use `Theme.Line`; editing uses `Theme.Surface`.
- **Palmistry** — Hand and Reading. `Show reading` is primary.
- **Graphology** — Writing and Reading. `Show reading` is primary.
- **YogResearch** — Yoga search and Result. `Show yogas` is primary. The result screen keeps `Theme.Bg`.
- **Display** — Header and Draw bar only, so `OnPaint` still draws the chart.
- **mdi_Nirmala** — Sidebar already matches the kit tokens. No second sidebar was added.

Left as-is: Courier New on report text, horoscope ink colors, and the kit grid stripe `Color.FromArgb(250, 249, 255)`.

## 2026-10-11 foundation
- The reference kit (`Theme`, `ThemedForm`, `Controls`, `PersonCard`) is now what `Nirmala` compiles.
- Every designer form already inherited `ThemedForm`. No other designer lines were changed. Startup is still `Sub Main`.
- `ThemedForm.OnLoad` runs `ThemeApplier.Apply`, so forms that are not migrated yet pick up the kit colors and fonts.
- The previous theme helpers are kept as text copies in `Nirmala/UI/previous`. They are not compiled.
- No form layout was migrated in this step. Button captions are the designer text again until each form is migrated.

Light theme applied through `Theme` and `ThemeApplier`. Control names, click handlers, and database calls are unchanged.

## All forms
- Inherit `ThemedForm` (buffered, DPI aware, Segoe UI, page background `#F4F3F8`).
- `modTheme.ApplyTheme` now paints buttons, fields, lists, grids, and menus from `Theme`.
- Future-use choice buttons are hidden. The controls remain.
- OK becomes Generate, Refresh becomes Clear form, Refill Previous Data becomes Restore previous, Exit and Cancel become Close.
- Place combos accept typing and filter the list.

## mdi_Nirmala
- Left sidebar lists the real calculations and clicks the existing option buttons.
- Title is Nirmala Astrology.

## aData_Entry
- Choice grid is hidden. The sidebar replaces it.
- Fields sit in a scrolling column. Generate and Close sit on a bottom bar.
- Window opens maximized inside the shell.

## Corners and type
- Segoe UI on every control. Body, labels, buttons, radios, and the sidebar are 10pt. The page title is 16pt bold.
- Text fields sit in a 10px rounded box. Buttons, Male/Female, AM/PM, and the language choices are pills. Group boxes use a 16px corner.
- Sidebar stays dark. The open calculation is the gold pill. Match Making stays selected when the window is activated again.

## Atlas, Record, Muhurat, Palmistry, Graphology, YogResearch, Text_Ganit, Text_Phalit, Display
- Same colors, fonts, and button roles. Their own layouts are otherwise unchanged.
