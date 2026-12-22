---
name: niraml-ui-ux
description: Single source of truth for every screen of the Niraml V2 / NirmalaAstro WinForms (VB.NET) app - theme tokens, shell, entry-form and report layouts, shared controls, display formats, copy text, validation, DPI rules and verification gates. Use whenever creating, editing, reviewing or migrating ANY view, form, UserControl, report page, dashboard, dialog, grid, chart panel or Theme.vb code in D:\Projects\NirmalaAstro, or when asked about UI, UX, theme, colours, fonts, layout, spacing, buttons, forms, reports or screen consistency for this project. Do not use for calculation, database or report-text generation code.
---

# Niraml V2 - UI/UX skill

Goal: every screen looks and behaves the same, built from shared parts, with the least code and the fewest tokens.

## 0. How to work (saves tokens, protects accuracy)

1. Read only what you need: `grep -n` for the control or member first; open `Theme.vb` once per session; never re-read files you just edited.
2. Use semantic token names from section 2. Before using one, grep `Theme.vb` for the real member name and signature (for example `Theme.Px`). If a token is missing, ADD it to `Theme.vb`, never inline a value.
3. Pick the screen type (section 4 or 5), compose it from the shared parts (section 3). Do not invent new layouts, controls or colours. If the design needs something not covered, ask ONE question.
4. Change one screen per turn. Show a short diff summary, then run the gates (section 10). Do not restate this skill in answers.
5. Never touch calculation, database, licence or report-text code. UI only. Keep public names/events so other code compiles (adapter, `<Obsolete>`, delete only when usage = 0).
6. Reference images (target look): `01-panchang`, `02-numerology` (superseded by `06`), `03-match-making`, `04-data-entry`, `05-horoscope-board`, `06-numerology-dashboard`. Match structure, spacing and colour, not the sample data.
7. Code templates live in `references/vb-snippets.md`. Copy and adapt them instead of writing controls from scratch.

## 1. Non-negotiable rules

- WinForms, `AutoScaleMode.Dpi`. All numbers come from tokens or `Theme.Px(...)`.
- Layout only with `TableLayoutPanel` / `FlowLayoutPanel` / `Dock`, `AutoSize` rows. FORBIDDEN in views: `.Location = New Point`, `SetBounds` literals, `SizeType.Absolute` for content rows, fixed card heights, fixed page width, nested scrollbars. The page scrolls once.
- Colours only from `Theme`. FORBIDDEN outside `Theme.vb`/`ReportInk`: `Color.FromArgb`, `Color.<Name>`, `ColorTranslator`, `SystemColors`.
- Fonts only from `Theme`. FORBIDDEN: `New Font(`, "Segoe", "Consolas", "Courier", "Arial", "Tahoma". Monospace = `Theme.Mono` only for source text, code chips and legacy report text.
- No decoration: no painted circles, gradients, taglines, underlines under titles, emoji or glyph icons (no heart). Icons only from the shared icon set.
- No system-look controls: no raw `Button`, `TextBox`, `ComboBox`, `CheckBox`, `RadioButton`, `ListBox`, `DateTimePicker`, `FlatStyle.*`, `BorderStyle.FixedSingle/Fixed3D`. Use Modern*/shared controls. Every `DataGridView` is styled by `ThemedGrid`/`DataGridStyler`.
- No `MessageBox` except through `ConfirmDialog` (similar record, delete, unsaved changes). Validation is inline, never a popup.
- One shared copy of each builder: `CommandBar`, `ActionBar`, `FieldBlock`, `ReportHeader`, `ThemedGrid`. No per-view `Header()`, `Footer()`, `FieldBlock()`, `StyleGrid()`.

## 2. Tokens (semantic names; values are final)

| Token | Value | Use |
|---|---|---|
| Window | #F8F0DF | app background, table header fill |
| Card | #FFFCF5 | report sheet, cards, inputs on cards |
| CardBorder / InputBorder | #E6DAC2 | 1 px borders, row lines, rules |
| Sidebar | #FBF3E2 | left navigation, tab strip background |
| ActiveFill | #FBE6BD | active nav item, selected row, highlighted row |
| Primary | #8C1C1C | primary button, label cells, active tab, focus ring, accents |
| DeepMaroon | #841A2B | title bar, status bar |
| Heading | #1F3A6E | page, section and card titles, KPI numbers (titles only) |
| BodyText | #2A3140 | all body text, values, grid text |
| TextMuted | #6E675A | hints, captions, secondary labels |
| OnPrimary | #FFFFFF | text on Primary/DeepMaroon fills (the only white) |
| Error | #B3261E | error border/text, "Not Good", Neecha |
| Success | #17834B | "Good", Ucha/Mooltrikon, after-cancellation bar |
| WarningFill / WarningText | #FFF0CF / #9A5B00 | NoteBox warning, "Average" text |
| DisabledFill / DisabledText | #F1EBDD / #A39C8C | disabled controls |
| ChartFill | #F0E0B0 | centre diamond of North Indian chart |
| AccentFemale | #C23B7A | female marker in Match Making |
| NumberPalette 1-9 | #1F4E9E #0B7A62 #B03A6A #8C3A12 #5C4A1C #1F6E8C #6A3D8F #3D4A5C #8C1C1C | numerology tiles, pyramid, bars |

Fonts (family Segoe UI, `Theme.*`): PageTitle 18 semibold (report title 28), CardTitle 14 semibold, LabelFont 10 semibold, Body 10.5, Small/hint 9, KPI 20 semibold. Mono = Courier New 9 (MonoSmall 8). Language fonts "Kundli"/"Asees" only via `Theme.ReadingFont(name)`.

Spacing (8 px grid, via `Theme.Px`): Gap 16, FieldGap 16, LabelGap 4, PagePadding 24, CardPadding 24, ControlHeight 36, GridRowHeight 36, ButtonMinWidth 96, ChipHeight 28, radius 6 (inputs/buttons) and 8 (cards), ReportMaxWidth 980, FormMaxWidth 900. Focus ring: 2 px Primary.

`TextPrimary` is obsolete: titles -> Heading, everything else -> BodyText.

## 3. Shared parts (use these, do not rebuild)

Shell: `MasterShell` = title bar + menu bar (File, Edit, View, Tools, Help) + module tab strip + sidebar + status bar.
Form: `CommandBar`, `FormCard`, `FormGrid` (12 columns), `FieldBlock`, `TextField`, `NumberField`, `MultiLineField`, `DateField`, `TimeField`, `PlaceField` (+ `PlaceList`), `RadioGroup`, `CheckBoxField`, `CheckGroup`, `DropdownField`, `SearchBox`, `Chip`, `NoteBox`, `ActionBar`, `FieldValidator`, `ConfirmDialog`, `FormSchema` + renderer.
Report: `ReportPage`, `ReportHeader`, `SummaryStrip`, `ReportSection`, `KeyValueTable`, `DataTable`/`ThemedGrid`, `NarrativeBlock`, `TokenRow`, `BarChart`, `PyramidChart`, `ProgressMeter`, `ChartPanel` (+ `NorthKundli`).

Display mapping (what data kind uses which part):

| Data | Part |
|---|---|
| 3-6 headline results | SummaryStrip (label above, value 20 semibold) |
| Label/value facts | KeyValueTable: 4 columns (2 pairs per row) for short values, 2 columns when values are long. Label cell = Primary fill, white semibold 9.5 text; value cell = BodyText, row line CardBorder |
| Rows x columns (Panchang limbs, dashas, Graha Spasta, Melapak) | DataTable via ThemedGrid. Header = Window fill + TextMuted 9 semibold (Graha Spasta header = Primary + white). Numbers right-aligned |
| Percent / strength / matching | ProgressMeter: label, bar, % right-aligned, verdict word. General bar Primary, "after cancellations" bar Success |
| Paragraph text (effects, readings) | NarrativeBlock, max line about 90 characters, body 10.5 |
| Letters/numbers as tiles | TokenRow; numbers coloured by NumberPalette |
| Kundli chart(s) | ChartPanel Single (chart left, related table/meters right) or Dual (two equal columns, same size); each chart has "Enlarge" and "Source text" tabs; chart is square, never clipped, scales by width |
| Empty or unavailable data | NoteBox (neutral or warning) inside that section only |

## 4. Entry form template (target `04-data-entry`)

```
MasterShell
 CommandBar:  [Title Heading 18 + hint]  [Refill Previous Data] [Refresh] ........ [Data file] [Show title etc.] [Search record]
 FormBody (scrolls):  two cards 60/40  (one card, max 900, if the module has no options)
    FormCard "<Module> - Birth details"      FormCard "<Options>" (e.g. Horoscope topics)
 ActionBar (sticky): [Exit] ........................... [Print] [Generate (OK)]
```
- Fields come from a `FormSchema` (id, label, type, width class, required, visibility). Width classes on the 12-column grid: S=3 (Sr. No., Age), M=6 (Name, Father's name, Date, Time), L=12 (Place, Reference).
- Label above control, 4 px gap, never touching the border; required = Primary asterisk; hint/error line below (9 pt).
- Standard order: Sr. No. > Save birth data (Save yes / Save no / Temporary) > Name > Father's name > Gender > Date of birth (dd.mm.yyyy) + Time of birth (hour, minute, AM/PM; empty by default; "Unknown time" checkbox) > Place (text + search button + resolved line "PATIALA, INDIA, 30.19 N, 76.25 E, UTC +5:30") > Reference (3 lines, no scrollbar when empty).
- Match Making: two person cards (Male | Female) with identical field order; Female uses AccentFemale for its title marker only.
- Topics: grouped pairs (Health, Nature, Study, Career, Marriage, Children, Wealth, Property each with "+" and "-") plus Other (Father, Mother, Misc, Relations, Nothing); Select all / Clear links in the card header; "Nothing" is exclusive; selected row ActiveFill.
- Buttons: Generate (OK) = the one primary. Print Enabled=False with tooltip "Generate a report first" until a report exists (never Visible=False). Enter = Generate when valid, Esc = Exit (confirm only if changed), F5 = Refresh. First field focused on open; tab order top to bottom, left to right.

## 5. Report screen template (targets `03`, `05`, `06`, `01`)

```
MasterShell
 ReportHeader: Title (Heading 28)  ..... [Back to Entry] [Export PDF] [Print]   (Numerology adds [Export PNG])
               one subject line: "NATIVE - 25 - Sunday - Age 0 - Eng"  (muted)
 ReportPage (one sheet, Card fill, max 980, scrolls once)
    SummaryStrip
    ReportSection* (title + thin rule, optional muted note right of the title)
 status bar
```
- Sections are full width and stacked, auto height. Two columns only for two short tables of similar height; below 1100 px everything stacks.
- Section order follows the legacy report order of that module. Show every fact once (no repeated "YOUR BIRTH NUMBER" cards, no "=====" text lines).
- Match Making: SummaryStrip (Ashtakoot, After cancellations, Male, Female) > Male | Female particulars (4-column KeyValueTable) > ChartPanel Dual > Ashtakoot guna matching (two ProgressMeters + explanation + "See full report").
- Horoscope: SummaryStrip > Birth data | Calendarical terms > Suryodya Panchang | Hora and Ghat Chakram > Taatkalik Panchang table > Miscellaneous | Planet number > Lagna Kundli + planet strength > Nirayana Graha Spasta > 12 divisions of life.
- Numerology: SummaryStrip > Name and date of birth | Name letters > Pyramid > Effect of vowels | consonants > Number frequency + missing-numbers NoteBox > Controlling number | Day of birth + Birth number > Life reading.
- Panchang: filters in CommandBar (date, Previous/Today/Next, place, Calculate, status chip) > five limbs table (Element | Name | Ends at) > Sun and special times | Calendar terms > Chatur-Ghatika and Dosha NoteBoxes > month calendar (today = Primary fill).
- The same `ReportPage` renders to screen, print and PDF (A4, no shell).

## 6. Display formats and copy

- Date `dd.mm.yyyy`; time `hh:mm` or `hh:mm AM/PM` as the source gives; panchang ends `dd.mm, hh:mm`; latitude/longitude `30.19 N, 76.25 E`; percentages `80%`; Dasha dates `dd.mm.yyyy`.
- Empty value: muted italic "No value returned". Unavailable source: NoteBox warning in that section ("Panchang database is not connected, so doshas cannot be shown."). Never show a blank cell, "-" alone for a missing value, or "NaN".
- Verdict words (check the existing code with `grep "Not Good"` before changing): below 35 = "Not Good" (Error), 35 to 54 = "Average" (WarningText), 55 and above = "Good" (Success).
- Labels: sentence case ("Effect of vowels"), not ALL CAPS. Legacy ALL-CAPS headings are converted for section titles only.
- Button labels (exact): Generate (OK), Print, Exit, Back to Entry, Export PDF, Export PNG, Refill Previous Data, Refresh, Calculate, Select all, Clear, Enlarge, Source text, See full report.
- Status bar: left "Niraml V2 | Astrology Software", right "Ready" / "Calculating..." / "Error: <short message>".
- Module order everywhere (tab strip AND sidebar): Detailed Horoscope, Medium Horoscope, Kundli, Varsh Phal, Match Making, Prashan Kundli, Muhurat, Panchang, Numerology, Palmistry, Research, Lal Kitab, Bio-Rhythms, Graphology, Search Record. Active = Primary fill (tab) / ActiveFill + 3 px Primary bar (sidebar).

## 7. States and validation

- Every control: default, hover (border darkens), focus (2 px Primary ring, visible for keyboard too), disabled (DisabledFill/Text), read-only, error (Error border + message under the field; never colour alone).
- Validate on blur and on Generate. On failure: focus the first invalid field, show "n fields need attention" at the top of the card. Required by default: Name, Gender, Date of birth, Time of birth (unless Unknown time), Place. Messages in plain words: "Enter a date as dd.mm.yyyy", "Choose AM or PM", "Select a place from the search".
- Dialogs only: PlaceSearch, Enlarge, ConfirmDialog.

## 8. Accessibility and scaling

Label bound to control, `AccessibleName` set, tooltips on icon-only buttons, contrast at least 4.5:1, works at 100/125/150% DPI and from 1280x720, no clipped text, no overlap (a section title and its note are on one line).

## 9. Charts

North Indian chart: maroon lines, ChartFill centre diamond, house/sign numbers TextMuted small, planet abbreviations Primary (LAG, SUR, CHA, MGL, BUD, GUR, SUK, SAN, RAH, KET). Same control for every module; Dual mode for Male/Female or Lagna/Navamsa. Bars and pyramids use `NumberPalette`. Chart code never uses literal colours.

## 10. Verification gates (run after every screen; all must be 0 unless noted)

PowerShell from the repo root (replace `rg` with `Select-String` if ripgrep is missing), excluding Theme.vb and ReportInk:
```
rg -n "Color\.FromArgb|Color\.(Red|Blue|Green|Black|White|Gray)|ColorTranslator|SystemColors" --glob "*.vb"
rg -n "New Font\(|\"Segoe|\"Consolas|\"Courier|\"Arial|\"Tahoma" --glob "*.vb"
rg -n "\.Location *= *New Point|SizeType\.Absolute|SetBounds\(" --glob "*View*.vb"
rg -n "Theme\.TextPrimary|BorderStyle\.(FixedSingle|Fixed3D)|FlatStyle\.|MessageBox\.Show" --glob "*.vb"
rg -in "blue" --glob "*.vb"
```
Then: build 0 errors and 0 new warnings; Home + the same 15 modules in tab strip and sidebar (collapsed sidebar shows icons with tooltips); Home and Panchang are full width, entry forms and report sheets keep their max width; no duplicate `Header()/Footer()/FieldBlock()/StyleGrid()`; screen checked at 100/125/150% DPI and 1280x720 with no clipping or inner scrollbars. Report results as a 5-line table (gate, before, after). Allowed exceptions: `ReportInk` (legacy print colours Red/Blue/Magenta/Black) and `Theme.vb`.

## 11. Anti-patterns to reject on sight

Equal-size dashboard cards; scrollbars inside cards; label left / value far right across a wide card; title overlapping subtitle; unlabeled icon buttons; hard-coded sizes; per-screen button rows; ♥ or emoji icons; tiles repeating the same fact; text-art separators; a Print button that disappears; "OK" without "Generate"; blue (old theme) anywhere.
