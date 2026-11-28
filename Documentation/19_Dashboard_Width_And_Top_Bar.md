# 19 — Dashboard width aur upar ka module bar

Token ka naam (`Primary`, `Window`, `ReportMaxWidth`) mat badlo. Sirf neeche likhi file mein likha number badlo. `Theme.vb` is kaam ke liye mat kholo.

`Theme.ReportMaxWidth` (980) report sheet use nahi karti. Use badalne se width nahi badlegi.

## 1. Upar wale module buttons hatane hain

Yeh Detailed / Kundli / Muhurat wali button row hai. Left sidebar se module change hota rahega. File menu mat hatao.

File: `Nirmala.Ui\Shell\MainShell.vb`  
Method: `PlaceChrome`

```vb
Dim nav = 0
```

`0` ka matlab us row ki height zero hai. Wapas lane ke liye `0` ki jagah `Theme.Px(Me, 76)` likho, aur `New` mein `_nav.Visible = False` hata kar `_nav.Visible = True` karo.

`SetBounds` wali lines mat hatao. Woh title bar aur menu ko sahi jagah rakhte hain.

## 2. Report sheet ko window jitna chauda karna

Yeh ek jagah Numerology, Kundli board, Panchang, Lal Kitab, aur Varsh Phal sab par lagti hai.

File: `Nirmala.Ui\UI\Report\ReportPage.vb`  
`New` mein sheet ka dock:

```vb
_sheet.Dock = DockStyle.Top
```

`DockStyle.None` mat likho. `FitWidth` mein `_sheet.Width` ya `MaximumSize` mat lagao. Width scroll area se aati hai.

## 3. Lambi line kitni chaudi ho

| Kya | File | Abhi | Kya karo |
|---|---|---|---|
| Paragraph (reading, remedies) | `Nirmala.Ui\UI\Report\NarrativeBlock.vb` method `Fit` | parent ki poori width | `720` wapas mat likho. `width = Parent.ClientSize.Width` rehne do |
| Numerology "Joined: NATIVE..." line | `Views\NumerologyDashboardView.vb` `LettersSection` | koi max width nahi | `MaximumSize = New Size(Theme.Px(Me, 460), 0)` mat jodo |
| Note box | `UI\Report\NoteBox.vb` | koi 860 cap nahi | `New Size(860, 0)` mat jodo |

## 4. Jo abhi bhi apni width rakhte hain

In par `ReportPage` nahi hai. Inka number badloge to sirf wahi screen badlegi.

| Screen | File | Number | Matlab |
|---|---|---|---|
| Match Making text | `Views\MatchMakingDashboardView.vb` | `360`, `420`, `280` | Us paragraph ki wrap width. Page ki width nahi |
| Palmistry reading | `Views\PalmistryResultView.vb` | `640`, `680` | Reading line ki wrap width |
| 12 divisions ka naam | `UI\Report\ProgressMeter.vb` | `Theme.Px(Me, 450)` | Naam wala sub-column. Bar is se nahi badhta |
| Kundli + 12 divisions columns | `Views\HoroscopeBoardView.vb` `TopBand` | `30` aur `70` | Dono ka jod 100 |

## 5. Check

App band karke:

```
dotnet build NirmalaAstro.slnx
dotnet run --project Nirmala\Nirmala.vbproj
```

Numerology Generate karo. Summary strip daayi kinare tak jaye. Upar module button row na dikhe. Left menu se Kundli aur Panchang kholo. Unki sheet bhi window jitni chaudi ho.
