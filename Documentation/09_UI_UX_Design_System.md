# 09 — UI and UX design system

Step-by-step changes for every visual piece are in [18_Design_Change_Steps.md](18_Design_Change_Steps.md). This file is the token list.

The live design system is `Nirmala.Ui\UI\Theme.vb`. One change there recolours every new screen that uses the token. Old forms use `Nirmala\UI\Theme.vb` and `modTheme.ApplyTheme`. They do not share the file.

`Theme.Mono` and `Theme.ReadingFont` are named in `AGENTS.md`. They are not declared in `Nirmala.Ui\UI\Theme.vb`. Print uses `PrintSettings.ReportFontName`. A few views construct `New Font(...)` themselves. Those local fonts are listed below.

## Colour palette

| Token | Hex | Use |
|---|---|---|
| `Window` | `#F8F0DF` | Page background |
| `Card`, `Cream` | `#FFFCF5` | Cards, menu strip |
| `CardBorder`, `InputBorder` | `#E6DAC2` | Borders |
| `Sidebar` | `#FBF3E2` | Side and tab strip |
| `ActiveFill` | `#FBE6BD` | Selected row |
| `HoverFill`, `Zebra`, `InfoFill` | `#FFF8E8` | Hover and alternate |
| `Primary`, `Focus` | `#8C1C1C` | Buttons, focus |
| `PrimaryHover`, `DeepMaroon` | `#841A2B` | Pressed / title / status |
| `PrimaryPressed` | `#6D1323` | Pressed further |
| `Heading`, `TextPrimary` | `#1F3A6E` | Titles |
| `BodyText` | `#2A3140` | Values |
| `TextMuted` | `#6E675A` | Hints |
| `OnPrimary`, `White` | `#FFFFFF` | Text on maroon |
| `Error` | `#B3261E` | Errors |
| `Success` | `#17834B` | Success |
| `Warning` | `#B7791F` | Warning colour |
| `WarningText` | `#9A5B00` | Warning text |
| `WarningFill` | `#FFF0CF` | Warning background |
| `DisabledFill` | `#F1EBDD` | Disabled background |
| `DisabledText` | `#A39C8C` | Disabled text |
| `Gold` | `#C58B20` | Gold accent |
| `LightGold` | `#E1BD55` | Light gold |
| `ChartFill` | `#F0E0B0` | Chart fill |
| `VowelTile` | `#E7F1FB` | Numerology vowels |
| `ConsonantTile` | `#F8E7C0` | Numerology consonants |
| `MissingFill` | `#EEF2F7` | Missing number |

`NumberPalette` is nine colours for digits 1–9. `NumberColor` returns `MissingFill` outside 1–9.

## Typography

| Token | Face | Size | Style |
|---|---|---|---|
| `Body` | Segoe UI | 10.5 | regular |
| `BodyStrong` | Segoe UI Semibold | 10.5 | bold |
| `LabelFont` | Segoe UI Semibold | 10 | bold |
| `CardTitle` | Segoe UI Semibold | 14 | bold |
| `PageTitle` | Segoe UI Semibold | 18 | bold |
| `SectionTitle` | Segoe UI Semibold | 16 | bold |
| `ReportTitle` | Segoe UI Semibold | 28 | bold |
| `ReportLabel` | Segoe UI | 9.5 | regular |
| `ReportValue` | Segoe UI Semibold | 11 | bold |
| `ReportMissing` | Segoe UI | 10.5 | italic |
| `Subtitle`, `Small` | Segoe UI | 9 | regular |
| Icons | Segoe Fluent Icons, else Segoe MDL2 Assets | caller chooses | regular |
| Preview body | Courier New | 9, or 6.75 on narrow sheets | bold by default |
| Muhurat report box | Courier New | 10 | local in `MuhuratView` |
| Palm chip | Consolas | 8 | local in `PalmistryView` |
| Chart source tab | Consolas | 10 | local in `NorthIndianChart` |

## Spacing and shape

| Token | Design pixels at 96 DPI |
|---|---|
| `PagePadding`, `CardPadding` | 24 |
| `InputHeight`, `ButtonHeight` | 36 |
| `TitleBarHeight` | 48 |
| `StatusBarHeight` | 32 |
| `SidebarMinWidth` | 220 |
| `ReportMaxWidth` | 980 |
| `RadiusCard` | 8 |
| `RadiusControl` | 6 |
| `BorderWidth` | 1 |
| `ActiveBarWidth` | 3 |
| `MinimumWindowWidth` × `MinimumWindowHeight` | 1280 × 720 |
| `DesignDpi` | 96 |

`Theme.Px(control, designPixels)` multiplies by `DeviceDpi / 96`. Use it for new sizes. A raw `36` stays 36 physical pixels and looks small at 150% scale.

## Component inventory

| Component | File | Used by | Properties to change |
|---|---|---|---|
| `Theme` | `UI\Theme.vb` | all new UI | tokens above |
| `ChromeForm` | `UI\ChromeForm.vb` | `MainShell` | caption, borderless chrome |
| `AppTitleBar` | `UI\Controls\AppTitleBar.vb` | shell | title, min, max, close |
| `ModuleNavigationBar` | `UI\Controls\ModuleNavigationBar.vb` | shell | top modules |
| `SidebarMenu` | `UI\Controls\SidebarMenu.vb` | shell | left modules |
| `StatusStripBar` | `UI\Controls\StatusStripBar.vb` | shell | left and state text |
| `ModernButton` | `UI\Controls\ModernButton.vb` | entry and toolbars | `ButtonRole` |
| `ModernTextBox` | `UI\Controls\ModernTextBox.vb` | entry | height, colours from Theme |
| `ModernComboBox` | `UI\Controls\ModernComboBox.vb` | time and lists | items |
| `ModernCheckBox` | `UI\Controls\ModernCheckBox.vb` | flags | text |
| `ModernRadioButton` | `UI\Controls\ModernRadioButton.vb` | sex, AM/PM | text |
| `ModernDatePicker` | `UI\Controls\ModernDatePicker.vb` | birth dates | value |
| `SegmentedToggle` | `UI\Controls\SegmentedToggle.vb` | language | items |
| `PlaceField` | `UI\Controls\PlaceField.vb` | place | `Lines`, `LoadLines` |
| `PlaceSelectionDialog` | `UI\Controls\PlaceSelectionDialog.vb` | place search | dialog |
| `CardPanel` | `UI\Controls\CardPanel.vb` | entry cards | padding |
| `FormGrid` | `UI\Forms\FormGrid.vb` | 12-column entry | columns |
| `SearchBox` | `UI\Controls\SearchBox.vb` | preview | text |
| `ReportPage` and the report classes | `UI\Report\` | result screens | section content |
| `NorthKundli` | `UI\Controls\NorthKundli.vb` | charts | house text |
| `DataGridStyler` | `UI\Controls\DataGridStyler.vb` | grids that call it | header and selection |
| `BrandMark`, `BrandAssets` | `UI\BrandMark.vb`, `BrandAssets.vb` | seal | embedded png, or `Assets\Branding` |
| `EmptyStateView` | `UI\Controls\EmptyStateView.vb` | search | message |
| Old `Card`, `RoundButton`, `ThemedTextBox` | `Nirmala\UI\Controls.vb` | old forms | old theme only |

`ButtonRole` has two members: `Primary` (maroon, white text) and `Secondary` (cream, with a border). The class comment on `ModernButton` states that. Hover and press colours are `PrimaryHover` and `PrimaryPressed` inside the button class, not on each form.

## How a central change spreads

| If you change | Screens that change | Screens that do not |
|---|---|---|
| `Theme.Primary` | Every `ModernButton` and focus ring | Courier preview text, old Atlas unless it uses this Theme |
| `Theme.Window` | Page backgrounds that set `BackColor = Theme.Window` | A view that set a one-off colour |
| `Theme.Body` | Labels that use the token | `New Font("Courier New", ...)` |
| `PrintSettings.PaperPoint` | Every print preview | The on-screen Segoe report |
| `AppMenus.TopOrder` | Top strip and left rail | Calculation |

## Manual modification examples

### 1. Form background

File `Nirmala.Ui\UI\Theme.vb`. Token `Window`. Current `#F8F0DF`. Example `#F4E6C8`. Impact: every page that uses `Theme.Window`. Side effect: report sheets and entry sheets all shift. Test SM-2 in the testing guide.

Do this in `Theme.vb`, not in each view.

### 2. Button colour

Token `Primary` (`#8C1C1C`), hover `PrimaryHover`, pressed `PrimaryPressed`. Impact: all modern buttons. Test a primary button and a disabled Print button (`DisabledFill`).

### 3. Font size of labels

`LabelFont` is Segoe UI Semibold 10. Change the `10.0F`. Impact: every field label. At 150% DPI, Windows scales the font again. Do not also multiply by DPI yourself.

### 4. Window minimum size

`MinimumWindowWidth` and `MinimumWindowHeight`. `MainShell.New` does not assign `MinimumSize` in the constructor that was read. Setting the constants alone may do nothing until `MainShell` uses them. After you wire them, test at 1280×720.

### 5. Space between controls

`CardPadding` and `PagePadding` (24). Or the `Padding` on one `TableLayoutPanel`. Prefer one view's padding when only that screen is tight.

### 6. Panel size

Sidebar: `SidebarMinWidth` (220), applied in `MainShell.New` as `_menu.Width`. Title: `TitleBarHeight`.

### 7. Navigation captions

`AppNavigation.vb` `Item(DetailedKey, "Detailed Horoscope", ...)`. Change the second argument. Do not change the first (`detailed`) unless you update `OnMenu`.

### 8. Add a text box

Follow the steps in [Forms/F02_SharedHoroscopeEntry.md](Forms/F02_SharedHoroscopeEntry.md). There is no designer. You write the field and add it to `FormGrid`.

### 9. Add a button

`New ModernButton()`. Set its text in the view. `AddHandler button.Click, ...`. Put it on the header or the action row. Set `Enabled` from real state. For Print, keep it disabled until `ReportShelf.HasText`.

### 10. Add a tab

Palmistry uses `_tabs` as a `FlowLayoutPanel`, not `TabControl`. Add another toggle there and branch on `_tab`. Panchang does not have tabs. Do not introduce a second scrollbar inside a card.

### 11. Grid column width

For `ReportDataTable`, the column list is `SetColumns`. Width is inside that class. For a `DataGridView`, set `Columns(n).Width` after the columns are created in that view. Search `_grid.Columns` in the view.

### 12. Icons and images

Window icon: `Nirmala.Ui\Resources\Nirmala.ico`, referenced by both project files. Logos: `NirmalaLogo.png`, `NirmalaAstrologyLogoNew.png`, embedded in `Nirmala.Ui.vbproj`. Optional `Assets\Branding\nit.png` and `nit.ico`. Glyphs are font characters in `Theme` (`Star`, `Search`, `Calendar`, and the rest), not image files. `AGENTS.md` says the product standard is no emoji icons. The running `AppMenus` still passes `Glyph.Star` and similar into `SideItem`. If you remove them, edit `AppMenus.Item` calls and `SidebarMenu` together.

### 13. Hover

`HoverFill` and the `OnMouseEnter` logic in `ModernButton` and `SidebarMenu`. Change the token to affect every hover. Change one control's mouse handler only for a special case.

### 14. Whole theme

Edit `Theme.vb` tokens. Rebuild. There is no theme file the user can pick at runtime, and Settings is disabled. There is no dark theme in this file. The class comment says "Light theme only."

## High DPI

`Theme.Px` is the supported approach. `MainShell` uses it for chrome heights. Some result views use raw padding. Those are the ones to check at 125% and 150%.

## Old theme

`Nirmala\UI\Theme.vb` and `modTheme.vb` style Atlas and the other legacy forms when those forms call `ApplyTheme`. Recolouring the new shell does not recolour Atlas.
