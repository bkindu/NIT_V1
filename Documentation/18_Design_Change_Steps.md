# 18 — Har design change ke steps

Yeh document batata hai ki Niraml V2 ka **dikhai dene wala hissa** kaise badla jaye. Calculation, SQL, aur report ke shabd yahan se nahi badalte.

Nayi screen `Nirmala.Ui` hai. Purani windows (`Atlas`, `Text_Ganit`, `Graphology`) `Nirmala\UI\Theme.vb` use karti hain. Dono alag hain.

Har change ke baad:

```
dotnet build NirmalaAstro.slnx
dotnet run --project Nirmala\Nirmala.vbproj
```

Startup project `Nirmala` hona chahiye. Sirf `Nirmala.Ui` chalaoge to Generate chart nahi banayega. Designer par drag-drop se nayi screen nahi badalti. Controls code mein bante hain.

## Pehle yeh rule

| Change kitni screens par chahiye | Kahan likho |
|---|---|
| Har nayi screen (rang, font, button height) | `Nirmala.Ui\UI\Theme.vb` |
| Sirf ek screen ka layout | us screen ki file, neeche index |
| Sirf ek control ki painting (hover, bar) | us control ki class |
| Purani popup (`Atlas`) | `Nirmala\UI\Theme.vb` aur `Nirmala\Forms\...` |

`Theme.vb` ka ek token badalne se har jagah wahi token use hoti hai. Ek screen ka caption us screen ki file mein string hai.

## 1. Poori app ka rang

File: `Nirmala.Ui\UI\Theme.vb`

| Token | Abhi | Kahan dikhta hai |
|---|---|---|
| `Window` | `#F8F0DF` | Page ka background |
| `Card` | `#FFFCF5` | Card, input ka bhitar |
| `CardBorder` | `#E6DAC2` | Border, grid line |
| `Sidebar` | `#FBF3E2` | Left menu |
| `ActiveFill` | `#FBE6BD` | Selected row |
| `HoverFill` | `#FFF8E8` | Hover |
| `Primary` | `#8C1C1C` | Button, maroon label cell, focus |
| `DeepMaroon` | `#841A2B` | Title bar, status bar |
| `Heading` / `TextPrimary` | `#1F3A6E` | Section title (Birth data, Lagna Kundli) |
| `BodyText` | `#2A3140` | Value text |
| `TextMuted` | `#6E675A` | Hint, "No value returned" |
| `OnPrimary` / `White` | `#FFFFFF` | Maroon par likhai |
| `Error` | `#B3261E` | Error |
| `Success` | `#17834B` | Good |
| `WarningText` | `#9A5B00` | Warning |
| `Gold` | `#C58B20` | Module icon |
| `LightGold` | `#E1BD55` | Title bar ki neeche lakeer, status text |
| `ChartFill` | `#F0E0B0` | Kundli ke beech ka diamond |
| `VowelTile` | `#E7F1FB` | Numerology vowel |
| `ConsonantTile` | `#F8E7C0` | Numerology consonant |

Steps:

1. `Theme.vb` kholo.
2. Sirf `HexColor("...")` ke andar ka hex badlo. Naam (`Primary`) mat badlo.
3. Build karke Detailed, Kundli board, aur Panchang ek baar kholo.
4. Wapas purana hex likh do agar rang galat lage.

`Primary` badloge to button, birth-data ke maroon cell, sidebar ki active lakeer, aur kundli ki line ek saath badlenge.

## 2. Font

Wahi file, `Theme.vb`.

| Token | Face | Size | Kahan |
|---|---|---|---|
| `Body` | Segoe UI | 10.5 | Input, body |
| `BodyStrong` | Segoe UI Semibold | 10.5 | Button, strong value |
| `LabelFont` | Segoe UI Semibold | 10 | Field label |
| `CardTitle` | Segoe UI Semibold | 14 | Card heading |
| `PageTitle` | Segoe UI Semibold | 18 | Page title |
| `SectionTitle` | Segoe UI Semibold | 16 | "Lagna Kundli", "Birth data" |
| `ReportTitle` | Segoe UI Semibold | 28 | Report ka bada title |
| `ReportLabel` | Segoe UI | 9.5 | Chhoti report label |
| `ReportValue` | Segoe UI Semibold | 11 | Table value |
| `ReportMissing` | Segoe UI italic | 10.5 | "No value returned" |
| `Small` | Segoe UI | 9 | Menu, status, grid |

Steps: size ka number badlo (`16.0F` ko `18.0F`). Face tabhi badlo jab woh font Windows par installed ho. `SectionTitle` har report section par lagta hai, sirf Lagna Kundli par nahi.

Print ka font yahan nahi hai. Woh `Nirmala.Ui\Preview\PrintSettings.vb` mein `ReportFontName = "Courier New"`, `PaperPoint = 9`, `NarrowPoint = 6.75` hai.

Kuch jagah seedha `New Font(...)` hai. `Theme` badalne se woh nahi badalte:

| Jagah | File | Abhi |
|---|---|---|
| Muhurat ka report box | `Views\MuhuratView.vb` | Courier New 10 |
| Palm chip | `Views\PalmistryView.vb` | Consolas 8 |
| Chart source box | `UI\Report\NorthIndianChart.vb` | Consolas 10 |
| Match dashboard ki kuch lines | `Views\MatchMakingDashboardView.vb` | Courier New 8 aur 9 |

## 3. Height, gap, corner, DPI

`Theme.vb` constants. Yeh design pixels hain (96 DPI). `Theme.Px` inhe screen scale se badha deta hai.

| Constant | Abhi | Asar |
|---|---|---|
| `InputHeight` | 36 | Text box, combo, date |
| `ButtonHeight` | 36 | `ModernButton` |
| `PagePadding` | 24 | Report sheet ka andar ka margin (`ReportPage`) |
| `CardPadding` | 24 | Card ke andar |
| `TitleBarHeight` | 48 | Upar ki maroon bar |
| `StatusBarHeight` | 32 | Neeche ki bar ki minimum height. Paint `StatusStripBar` mein hai |
| `SidebarMinWidth` | 220 | Left menu. `MainShell.New` `_menu.Width` isi se set karta hai |
| `RadiusControl` | 6 | Button aur input ka corner |
| `RadiusCard` | 8 | Card ka corner |
| `BorderWidth` | 1 | Border |
| `ActiveBarWidth` | 3 | Sidebar ki active lakeer |
| `ReportMaxWidth` | 980 | **Abhi `ReportPage` ise nahi padhta.** Sheet scroll ki poori width leti hai. Sirf yeh constant badalne se sheet nahi sikelegi |

Form ke fields ke beech ka gap: `Nirmala.Ui\UI\Forms\FormGrid.vb`

```vb
field.Margin = New Padding(0, 0, Theme.Px(Me, 16), Theme.Px(Me, 16))
```

`16` ko `24` karoge to har entry field ke right aur neeche zyada jagah. Grid 12 column hai. Span 3 chhota field, 6 aadhi row, 12 poori row (`FormGrid.Add` ke comments).

Report blocks ke beech: `ReportPage.Add` mein `Margin = New Padding(0, 0, 0, 16)`.

## 4. Title bar aur status bar

| Cheez | File | Abhi |
|---|---|---|
| Title bar rang | `UI\Controls\AppTitleBar.vb` `OnPaint` | Gradient `DeepMaroon` se `Primary`. Neeche `LightGold` ki 2 px line |
| Title text | `Theme.White`, font `Theme.BodyStrong` | |
| Window buttons | `CaptionButton` | Close hover `#E04848`. Baaki hover `PrimaryHover` |
| Status bar | `UI\Controls\StatusStripBar.vb` `OnPaint` | Background `DeepMaroon`. Text `LightGold`. Upar gold line 2 px |
| Chrome ki height | `Shell\MainShell.vb` `PlaceChrome` | Title `Theme.TitleBarHeight`, menu 28, nav 76, status `Theme.StatusBarHeight`. `Theme.Px` se scale |

`StatusStripBar` constructor `BackColor = Theme.Card` karta hai, phir paint `DeepMaroon` se poora bharta hai. Dikhai dene wala rang paint wala hai.

Caption text har screen `MainShell` ke `Show*` method mein `Caption = "Niraml V2 — ..."` se aata hai. Sirf us screen ka title badalna ho to wahi string.

## 5. Upar ke 15 module buttons

File: `Nirmala.Ui\UI\Controls\ModuleNavigationBar.vb`

| Number | Abhi | Matlab |
|---|---|---|
| Bar `Height` | 76 | Poori strip. `MainShell.PlaceChrome` bhi `Theme.Px(Me, 76)` use karta hai. Dono ek saath badlo |
| Ek button `Height` | 62 | Module chip |
| Active fill | `Theme.Primary`, text `White`, icon `LightGold` | |
| Hover | `Theme.Cream`, border `LightGold` | |
| Selected-not-hover | `Theme.ActiveFill` | |

Naam aur order: `Nirmala.Ui\Shell\AppNavigation.vb` `TopOrder`. Doosra argument caption hai (`"Detailed Horoscope"`). Pehla argument key hai (`"detailed"`). Key mat badalna. `OnMenu` us string se screen kholta hai.

Icon `Glyph.Star` wagairah hain. Hataane hon to `AppMenus.Item` aur `ModuleNavigationBar` / `SidebarMenu` ki `DrawGlyph` lines ek saath dekho.

## 6. Left menu aur logo

File: `Nirmala.Ui\UI\Controls\SidebarMenu.vb`

| Number | Abhi |
|---|---|
| Row height | `Theme.Px(Me, 40)` |
| Active fill | `Theme.ActiveFill` |
| Active bar | `Theme.Primary`, width `Theme.ActiveBarWidth` (3) |
| Logo box height | `Theme.Px(Me, 118)` |
| Sidebar width | `Theme.SidebarMinWidth` (220), set in `MainShell.New` |

Logo file:

1. `Nirmala.Ui\Assets\Branding\nit.png` rakho (optional `nit.ico`).
2. `BrandAssets.Logo` pehle yeh file dhoondhta hai, na mile to embedded seal (`BrandMark`).
3. Window icon: `Nirmala.Ui\Resources\Nirmala.ico`. Project file isi ko embed karti hai.

## 7. Button

File: `Nirmala.Ui\UI\Controls\ModernButton.vb`

| State | Primary | Secondary |
|---|---|---|
| Normal | fill `Primary`, text `White` | fill `Card`, text `TextPrimary`, border `CardBorder` |
| Hover | `PrimaryHover` | fill `HoverFill`, border `LightGold` |
| Pressed | `PrimaryPressed` | fill `ActiveFill` |
| Disabled | `DisabledFill` / `DisabledText` | same |
| Focus ring | 2 px | 2 px `Focus` |
| Corner | `Theme.RadiusControl` (6) | same |
| Height | `Theme.ButtonHeight` (36) | same |
| Left-right padding | 14 | same |

Screen par button banana: `New ModernButton`, `.Text`, `.Role = ButtonRole.Primary` ya `Secondary`. Print disabled tab `Enabled = False`.

Ek screen ke button ka caption us view mein string hai. Rang `Theme` se aata hai.

## 8. Text box, focus, error

File: `Nirmala.Ui\UI\Controls\ModernTextBox.vb`

| State | Rang |
|---|---|
| Normal border | `InputBorder` |
| Focus | `Focus` (`Primary`), 2 px |
| Error | `Error`, 2 px |
| Disabled fill | `DisabledFill` |
| Text | `BodyText`, font `Body` |
| Height | `InputHeight` (36) |
| Corner | `RadiusControl` |

Date galat hone par message view mein hai, box ke rang mein nahi. Detailed entry: `SharedHoroscopeEntryView.ReadyBirth`

| Galat input | Message |
|---|---|
| Date | `Enter a date as dd.mm.yyyy` |
| Time | `Enter a time as hh.mm` |
| Place khaali | `Please Select Place of Birth from drop down List` |
| Match par naam khaali | `Enter a name.` |

Combo, checkbox, radio, date: `ModernComboBox.vb`, `ModernCheckBox.vb`, `ModernRadioButton.vb`, `ModernDatePicker.vb`. Language chip: `SegmentedToggle.vb`. Inka rang bhi `Theme` tokens se aata hai. Height `InputHeight`.

## 9. Card aur entry form

| Cheez | File | Number |
|---|---|---|
| Card padding | `CardPanel` uses `Theme.CardPadding` (24) | |
| Card corner | `Theme.RadiusCard` (8) | |
| Card border | `Theme.CardBorder` | |
| Shadow | `Theme.ShadowSpread` (6), colour `Theme.Shadow` | |
| Card title font | `Theme.CardTitle` | |
| 12-column grid | `UI\Forms\FormGrid.vb` | |
| Field gap | `FormGrid` margin 16 | |

Kaunsa field kis mode par dikhe: `Nirmala.Ui\Services\HoroscopeEntryMode.vb` (`ShowsFather`, `ShowsDetailedExtras`, …) aur `SharedHoroscopeEntryView.ChooseMode`. Naya text box: [Forms/F02_SharedHoroscopeEntry.md](Forms/F02_SharedHoroscopeEntry.md).

Entry screen: `Views\SharedHoroscopeEntryView.vb` (Detailed, Medium, Kundli, Varsh, Match, Lal). Bio aur Graph: `Views\DataEntryView.vb`. Prashan: `Views\PrashanKundliView.vb`.

## 10. Report sheet

| Cheez | File | Abhi |
|---|---|---|
| Page background | `UI\Report\ReportPage.vb` | `Theme.Window` |
| Sheet padding | `ReportPage` | `Theme.PagePadding` left/right/bottom, top 8 |
| Blocks ke beech | `ReportPage.Add` | neeche 16 |
| Section title | `UI\Report\ReportSection.vb` | font `SectionTitle`, rang `TextPrimary` |
| Title ke neeche line | `ReportSection` `_rule.Height = 1` | rang `CardBorder` |
| Khaali value | `UI\Report\ReportText.vb` | `Missing = "No value returned"` |
| Label/value row | `UI\Report\KeyValueTable.vb` | row `Theme.Px(Me, 34)` |
| Do-do pairs wali row (Birth data) | `KeyValueTable.SetQuad` | columns 22, 28, 22, 28 percent. Maroon label `Theme.Primary`, text `White` |
| Side-by-side sections | `UI\Report\ReportSplit.vb` | 50 / 50. Width 1100 se kam ho to right block neeche |
| Summary chips | `UI\Report\SummaryStrip.vb` | minimum height `Theme.Px(Me, 64)` |
| Data table header | `UI\Report\ReportDataTable.vb` | header 32, row 36 (`Theme.Px`) |
| Graha header maroon | `HoroscopeBoardView` `table.MaroonHeader = True` | |

Birth data ka text kat raha ho (RAUDRA, DAKSHIN): `SetQuad` ke value percent (28) badhao, label percent (22) utna hi kam karo. Charon ka jod 100.

Row unchi karni ho: `34` ko `SetRows` aur `SetQuad` dono mein badlo.

## 11. Lagna Kundli, bars, enlarge

Poora procedure: [17_How_To_Resize_Report_Pieces.md](17_How_To_Resize_Report_Pieces.md).

Short:

| Kya | File | Abhi | Steps |
|---|---|---|---|
| Do badi columns | `Views\HoroscopeBoardView.vb` `TopBand` | 30 aur 70 | Left = Kundli + Planet strength. Right = 12 divisions. Jod 100 |
| 12 divisions ke 4 sub-column | `UI\Report\ProgressMeter.vb` `New` | naam 220, bar bachi jagah, % = 52, verdict = 84 | Neeche section 11b |
| Square ki max side | `UI\Report\NorthIndianChart.vb` `FitSquare` aur `GetPreferredSize` | `Theme.Px(Me, 380)` | Dono jagah same nayi cap |
| `_chart.Height = 180` | same file `New` | 180 | `FitSquare` ise overwrite karta hai. Sirf ise badalne se asar nahi |
| Diamond ka gehra rang | `Theme.ChartFill` | `#F0E0B0` | |
| Diamond ki line | `NorthKundli` pen | `Theme.Primary`, 1.6 | |
| Graha ke naam | `NorthKundli.DrawPrinted` | `Theme.Primary` | |
| Enlarge popup | `NorthIndianChart.Enlarge` | `ClientSize` 640 × 680 | |
| Strength bar motai | `UI\Report\ProgressMeter.vb` | track height 10, paint rectangle 8 | Teeno (`_track.Height`, `MeterTrack.Height`, paint `8`) ek saath |
| Good / Average colour | `ProgressMeter.BandInk` | `Success`, `Warning`, `Error` | |

Diamond square hai. Sirf height badhane se drawing nahi badhti. Column width aur 380 cap badhani padti hai.

## 11b. 12 divisions of life — sub-column width

Screen: Horoscope board. Section ka title "12 divisions of life".
Wahi row Planet strength mein bhi hai. Dono `ProgressMeter` use karte hain, is liye yahan ka number dono sections par lagega.

File: `Nirmala.Ui\UI\Report\ProgressMeter.vb`, method `New`.

| Sub-column | Code ka naam | Abhi | Kya badlo |
|---|---|---|---|
| 1 Naam ("1 Self, Health...") | `_caption` | `Theme.Px(Me, 220)` | Sirf `220`. Bada = naam ek line mein, bar patli |
| 2 Bar | `_track` | `Percent, 100` | Ise mat badlo. Yeh bachi hui width khud le leta hai |
| 3 Percent ("75%") | `_score` | `Absolute, 52` | `52` badhao agar % kat raha ho |
| 4 Verdict ("Good") | `_verdict` | `Absolute, 84` | `84` badhao agar "Not Good" kat raha ho |

Steps:

1. `ProgressMeter.vb` kholo. `Public Sub New` dhundo. Upar wala comment bataata hai kaun sa number kiska hai.
2. Naam ki width: `220` ko `280` karo. `52` aur `84` abhi mat chhedo.
3. `dotnet build NirmalaAstro.slnx` phir Kundli Generate karo.
4. "12 divisions of life" dekho. Naam kam wrap ho aur bar chhoti ho to theek. Bar gayab ho gayi ho to `280` ko `240` kar do.
5. "Not Good" do line mein ja raha ho to `84` ko `110` karo.

Board ki do badi columns alag hain. Woh `HoroscopeBoardView.vb` ke `TopBand` mein `30` aur `70` hain. `30` left (kundli + strength), `70` right (12 divisions). Jod 100. Sub-column ke `220` se yeh `30/70` nahi badalta.

`NorthKundli.vb` ke `SignAt` / `BodyAt` ghar ki position hain. Size ke liye unhe mat hilaana.

## 12. Grid (search, research, import)

File: `Nirmala.Ui\UI\Controls\DataGridStyler.vb`  
Jo view `DataGridStyler.Apply` call karti hai, us grid par yeh lagta hai.

| Style | Token |
|---|---|
| Header back | `Primary` |
| Header text | `White`, font `Small` |
| Cell | `Card` / `BodyText` |
| Selection | `ActiveFill` / `TextPrimary` |
| Alternate row | `Cream` |
| Line | `CardBorder` |

Column width us view mein `Columns(n).Width` se badalti hai, theme se nahi. Search: `Views\SearchRecordForm.vb`. Research: `Views\ResearchToolView.vb`. Import: `Views\PanchangImportView.vb`.

## 13. Print preview

| Cheez | File | Abhi |
|---|---|---|
| Font name | `Preview\PrintSettings.vb` `ReportFontName` | Courier New |
| Normal size | `PaperPoint` | 9 |
| Narrow kundli sheet | `NarrowPoint` | 6.75 |
| Bold | `Bold = True` | |
| Paper | A4, 210 × 297 | |
| Margins mm | Left 25, Right 13, Top 25, Bottom 25 | Test 0 se 50 ke bahar ko reject karta hai |
| Dialog controls | `Views\TextGanitPreviewForm.vb` | zoom, colour radios, margins |

Toolbar button ka look: `Preview\PreviewControls.vb` (`ToolbarButton`, `ColorRadio`, `MarginUpDown`).

## 14. Dialog

| Dialog | File | Kaise khulta hai |
|---|---|---|
| Search record | `Views\SearchRecordForm.vb` | Ctrl+O, `ShowDialog` |
| Print preview | `Views\TextGanitPreviewForm.vb` | Print |
| Place list | `UI\Controls\PlaceSelectionDialog.vb` | Place field |
| Kundli enlarge | `NorthIndianChart.Enlarge` | Enlarge link |
| Atlas (purani window) | `Nirmala\Forms\Atlas.vb` | Tools → Place database |

Nayi screen par `MessageBox` sirf `PlaceSelectionDialog`, `SharedHoroscopeEntryView`, aur unused `MatchMakingView` mein hai. Confirm dialog class nahi hai.

## 15. Screen-by-screen: layout file

Rang `Theme.vb`. Layout neeche wali file.

| Screen | File |
|---|---|
| Bahari window, File menu | `Shell\MainShell.vb` |
| Module names | `Shell\AppNavigation.vb` |
| Detailed, Medium, Kundli, Varsh, Match, Lal entry | `Views\SharedHoroscopeEntryView.vb` |
| Kundli / Prashan result | `Views\HoroscopeBoardView.vb` |
| Match result | `Views\MatchMakingDashboardView.vb` |
| Lal result | `Views\LalKitabVarshView.vb` |
| Numerology entry / result | `Views\NumerologyEntryView.vb`, `NumerologyDashboardView.vb` |
| Palm entry / result | `Views\PalmistryView.vb`, `PalmistryResultView.vb` |
| Panchang | `Views\PanchangDashboardView.vb` |
| Muhurat finder | `Views\MuhuratFinderView.vb` |
| Panchang import | `Views\PanchangImportView.vb` |
| Muhurat menu | `Views\MuhuratView.vb` |
| Research | `Views\ResearchToolView.vb` |
| Prashan entry | `Views\PrashanKundliView.vb` |
| Bio, Graph entry | `Views\DataEntryView.vb` |
| Search | `Views\SearchRecordForm.vb` |

`DetailedHoroscopeEntryView.vb` aur `MatchMakingView.vb` kisi `New` se nahi khulte. Unhe edit karne se chalti screen nahi badlegi.

Lal result ki row height raw pixels hain (`LalKitabVarshView.Build`: 72, 92, percent 72 aur 28, padding 16,8,16,8). DPI par chhote lag sakte hain. `Theme.Px(Me, 72)` use karo.

## 16. Purani windows

`Atlas`, `Record`, `Text_Ganit`, `Text_Phalit`, `Muhurat`, `Palmistry`, `Graphology`, `YogResearch`, `Display`.

Inka theme `Nirmala\UI\Theme.vb` aur `Nirmala\Modules\modTheme.vb` `ApplyTheme`. `Nirmala.Ui\UI\Theme.vb` badalne se Atlas ka rang nahi badalta.

Control ke naam designer mein hain (`Txt_Name`, `Cmd_OK`). List: [Forms/F07_Legacy_Forms.md](Forms/F07_Legacy_Forms.md).

## 17. Har change ke baad kya dekho

1. Jis screen ko badla, use kholo.
2. 1280×720 (restore) aur maximise.
3. Button hover, focus, disabled Print.
4. Khaali value par `No value returned`.
5. Kundli chart ke ghar same pattern mein hon.
6. `dotnet test Nirmala.Tests\Nirmala.Tests.vbproj`  
   Layout numbers se `KundliDiagramTests` / `StrengthTests` nahi tootne chahiye. Percent bands ya drawing maths badloge to tootenge.

## Wapas kaise

Jo number badla tha, purani value likh do (is file ki tables). Rebuild. Git mein commit hai to us file par `git checkout -- path` sirf tab jab poori file purani chahiye.
