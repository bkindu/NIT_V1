# 17 — Report pieces ko bada ya chhota kaise karein

Baaki design (rang, font, button, sidebar, print) ke steps: [18_Design_Change_Steps.md](18_Design_Change_Steps.md). Yeh file sirf Kundli board ke size ke liye hai.

Yeh screen Kundli / Prashan ka result hai: `HoroscopeBoardView`.

Lagna Kundli ka diamond **hamesha square** hai. Sirf `Height` badhane se drawing badi nahi hoti. `NorthKundli` square ka side `Width` aur `Height` mein se jo chhota ho, utna leta hai (`Nirmala.Ui\UI\Controls\NorthKundli.vb`, `side = Math.Min(ClientSize.Width, ClientSize.Height) - 8`).

Is liye chart tab bada dikhega jab us column ki **width** badhe, aur 380 px ki **cap** us se chhoti na ho.

## Kundli kat rahi ho — pehle panel ki height

`FitSquare` square ko column jitna uncha kar deta hai (`_chart.Height = side`). Usi control mein upar title, subtitle, aur Enlarge / Source text ki row bhi hai. Parent ko height yahan se milti hai:

| Method | Line | Abhi | Panel ki asal height |
|---|---|---|---|
| `GetPreferredSize` | `side + Theme.Px(Me, 36)` | square + 36 | Parent itni height deta hai |
| `FitSquare` | `want = side + Theme.Px(Me, 32)` | square + 32 | Minimum size |

36 pixel title + links ke liye kam hain. Parent panel chhota reh jata hai aur diamond ka neeche wala kon kat jata hai. `180` ya `380` badalne se yeh cut nahi hatt-ta. Bada cap to square aur bada karega, cut aur gehra ho sakta hai.

`Nirmala.Ui\UI\Report\NorthIndianChart.vb` mein dono extra numbers same karo. Example `96`:

```vb
Dim want = side + Theme.Px(Me, 96)
```

```vb
Return New Size(Math.Max(width, side), side + Theme.Px(Me, 96))
```

Build karke Kundli kholo. Diamond ka neeche wala kon aur us ghar ka naam poora dikhe. Neeche thodi khaali jagah aayegi. Phir bhi kate to `96` ko `120` karo. Dono jagah same rakho.

## Lagna Kundli — size badhao (yeh wahi chart hai)

Do numbers milkar size banate hain.

| Kya control karta hai | File | Line ke aas-paas | Abhi ki value |
|---|---|---|---|
| Left column kitna % lega | `Nirmala.Ui\Views\HoroscopeBoardView.vb` method `TopBand` | `ColumnStyle` 30 aur 70 | Left 30% = Lagna Kundli, uske neeche Planet strength. Right 70% = 12 divisions of life |
| Square ki maximum side | `Nirmala.Ui\UI\Report\NorthIndianChart.vb` method `FitSquare` aur `GetPreferredSize` | `Theme.Px(Me, 380)` | 380 design pixels. 150% DPI par yeh aur bada ho jata hai |
| Pehli height, resize se pehle | same file, `New` | `_chart.Height = Theme.Px(Me, 180)` | 180. `FitSquare` is ke baad height ko width ke barabar kar deta hai. Sirf 180 badalne se screen par asar nahi padta |

`Enlarge` popup alag hai. Wahan size `NorthIndianChart.Enlarge` mein `form.ClientSize = New Size(640, 680)` hai. Woh sirf Enlarge click par khulta hai.

### Steps

1. Visual Studio mein `NirmalaAstro.slnx` kholo. Startup project `Nirmala` rakho.
2. `Nirmala.Ui\Views\HoroscopeBoardView.vb` kholo. `TopBand` dhundo.
3. Yeh do percent **100** ke barabar rehne chahiye. Pehla left column hai, doosra 12 divisions.

```vb
band.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30))
band.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 70))
```

Kundli badi karni ho to pehla number badhao aur doosra utna kam karo. Example:

```vb
band.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
band.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))
```

12 divisions ki row ke andar naam / bar / % / Good ki width `ProgressMeter.vb` mein hai. Steps: [18_Design_Change_Steps.md](18_Design_Change_Steps.md) section 11b.

4. `Nirmala.Ui\UI\Report\NorthIndianChart.vb` kholo. `FitSquare` aur `GetPreferredSize` dono mein `380` ko same nayi cap do. Example `520`. Dono jagah same number rakho. Ek jagah chhod doge to layout aur drawing alag size maangenge.
5. `180` ko mat chhedo jab tak `FitSquare` maujood hai. Woh overwrite ho jata hai.
6. Build: `dotnet build NirmalaAstro.slnx`
7. App chalao, Kundli Generate karo.
8. Dekho: diamond bada hai, planet names diamond ke andar kate to nahi, right side ke bars ab bhi padh mein hain.

### Side effects

- 46% column strength aur life bars ko patla kar deta hai.
- Cap 520 tab kaam karti hai jab column 520 se chauda ho. Patle column par cap badhane se kuch nahi hota.
- Match aur Lal Kitab is `NorthIndianChart` class ko is screen par nahi, apne views mein alag use karte hain. `HoroscopeBoardView` ka 34 sirf Kundli/Prashan board ka hai. `NorthIndianChart` ki 380 cap **har** screen par lagegi jo yeh class use karti hai. Is repo mein `NorthIndianChart` ka `New` sirf `HoroscopeBoardView.ChartColumn` mein hai. Cap badhana is board tak seemit hai.
- Graha positions, `LAG` / `RAH` text, calculation — in files mein mat badalna.

### Wapas purana size

`34`, `33`, `33` aur `380` wapas likh do. Rebuild.

## Doosri cheezein isi screen par

### Planet strength bar ki motai

File: `Nirmala.Ui\UI\Report\ProgressMeter.vb`

| Property | Abhi | Kya badlega |
|---|---|---|
| `_track.Height = 10` | 10 | Row ke andar control ki height |
| `MeterTrack.New` `Height = 10` | 10 | Wahi track |
| `OnPaint` mein `8` | track rectangle 8 px | Dikhai dene wali bar |

Teeno numbers ek saath badhao, warna bar row ke bahar clip ho sakti hai. Example: `10` ko `16`, aur paint wala `8` ko `12`.

Yeh class numerology frequency ke `BarChart` se alag hai. Sirf `ProgressMeter` wale rows (Planet strength, 12 divisions) badlenge.

### Birth data / Calendar terms ki row height

File: `Nirmala.Ui\UI\Report\KeyValueTable.vb`  
`SetQuad` aur `SetRows` dono mein `Theme.Px(Me, 34)`.

`34` ko `44` karo to Gender, Date of Birth, Samvatsar wali rows unchi hongi. Dono methods mein badlo, warna ek table unchi aur doosri purani rahegi.

Maroon cell ka rang `Theme.Primary` hai (`NameLabel`, jab `MaroonLabels = True`). Height yahan se badhti hai, rang `Theme.vb` se.

### Birth data ka text kat raha ho (RAUDRA…, DAKSHIN…)

`SetQuad` ke column percent:

| Column | Abhi % | Role |
|---|---|---|
| 0 | 22 | Left label (Gender, Date of Birth) |
| 1 | 28 | Left value (Male, 25.10.2026) |
| 2 | 22 | Right label (S/o, Birth Time) |
| 3 | 28 | Right value |

Char percent ka jod 100 rehna chahiye. Value kat raha ho to 1 aur 3 badhao, 0 aur 2 kam karo. Example: `18, 32, 18, 32`.

`ReportSplit` birth data aur calendar terms ko 50–50 deta hai (`ReportSplit.vb`, `SizeType.Percent, 50`). Window 1100 px se patli ho to calendar terms neeche aa jata hai. Text phir bhi kate to `SetQuad` ke value percent badhao, `50` ko nahi.

### Enlarge window

`NorthIndianChart.Enlarge`: `ClientSize = New Size(640, 680)`. Pehla number width, doosra height. Example `New Size(800, 840)`. Yeh sirf Enlarge dialog hai.

### Section title "Lagna Kundli"

`HoroscopeBoardView.ChartColumn`: `New ReportSection("Lagna Kundli")`. Sirf caption. Size nahi.

Title ka font `Theme.SectionTitle` (Segoe UI Semibold 16) `ReportSection` mein. Font badloge to **saare** report titles badlenge.

## Kya nahi karna

- `NorthKundli.vb` ke `SignAt` / `BodyAt` points mat hilaana. Woh ghar ki position hai. Size `side` se aati hai.
- Designer file nahi hai. Drag-drop se height nahi badhegi.
- `Theme.vb` mein naya colour is kaam ke liye zaroori nahi.
- Calculation, `BoardSnapshot`, SQL — size ke liye mat kholo.

## Test

1. Kundli Generate karo. Diamond pehle se bada ho, houses 1–12 same jagah pattern mein hon.
2. Planet strength ke % aur Good / Average same hon. Sirf bar moti hon agar woh number badla hai.
3. Birth data mein `No value returned` ab bhi dikhe jahan value khaali ho (jaise S/o).
4. Window restore karke 1280×720, phir maximise. Chart column ke bahar na nikle.
5. Enlarge kholo. Popup alag size ho, main page wapas same ho.
6. `dotnet test Nirmala.Tests\Nirmala.Tests.vbproj`  
   `KundliDiagramTests` aur `StrengthTests` tab fail honge jab drawing maths ya percent bands badlo. Sirf layout numbers se yeh tests nahi tootne chahiye.
