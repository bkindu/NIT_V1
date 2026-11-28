# M06 — Printing and the text report

## Where the words are stored

1. Modules call `tt(text)`, which appends to the global `Tx`.
2. `Control_Panel` also `FileOpen`s `.\Text_Ganit.Txt` on channel 1 while it runs, then `FileClose`.
3. `WriteTextGanit(Tx)` in `a4Functions_Print_RTF.vb` writes the body again.
4. `ReportShelf.Keep` / `Store` keeps the bytes for the screen that just ran, so a later numerology print does not replace a horoscope print.
5. Encoding used when the host turns bytes back into text: `Encoding.GetEncoding(1252)` (Windows-1252).

The file is always `.\Text_Ganit.Txt` relative to the process current directory. Running from Visual Studio, that is usually `bin\Debug\net10.0-windows\`.

## Reference layout (A4)

Constants live at the top of `Nirmala.Ui\Preview\PrintSettings.vb`:

| Constant | Value | Role |
|---|---|---|
| `ReportFontName` | Courier New | Monospace only |
| `PaperPoint` | 9 pt | Normal sheets |
| `BodyPitchPt` | 10.2 pt | Fixed line advance at 9 pt |
| `NarrowPoint` | 6.5 pt | Dual-chart / `#` kundli sheets |
| `ChartPitchPt` | 7.2 pt | Fixed line advance at 6.5 pt |
| `MarginLeftPt` | 21.6 pt (0.3 in) | From physical page edge |
| `MarginTopPt` / `MarginBottomPt` | 42 pt | From physical page edge |
| `MarginRightPt` | 20 pt | Minimum; never clip |
| `CourierEmWidth` | 0.6 | Char width ≈ 0.6 × point size |
| `FitStrategy` | `NoWrapShrink` | Long line → shrink font, never wrap |

A4 content box → `LinesPerPage` / `CharsPerLine` are computed from printable height/width and pitch (not hard-coded). On A4 with these margins, body text yields ≥ 58 lines and ≥ 80 characters at 9 pt.

`ReportPageRenderer` draws with `StringFormat.GenericTypographic` + `NoWrap`, expands tabs to spaces, and advances by fixed pitch (not `Font.GetHeight`). `GanitPrintService` sets soft margins to 0 and offsets by `HardMarginX/Y` so the pt margins are from the paper edge.

## Preview / Print / PDF

`Program.ShowPreview` → `TextGanitPreviewForm` (preview). Print and **Print to PDF** (Microsoft Print to PDF) both call `GanitPrintService`, which uses the same `ReportPageRenderer.Draw` path as the on-screen preview.

## Root causes of distortion vs reference

1. Soft margins of 25/13 mm instead of 21.6/20 pt from the page edge.  
2. `Font.GetHeight` line spacing instead of fixed 10.2 / 7.2 pt pitch.  
3. Word-wrap on prose (and proportional measure) breaking ASCII `#` columns.  
4. Ignoring printer hard margins so left/top drift by PHYSICALOFFSET.  
5. Driver “Fit to page” / wrong paper size (Letter vs A4).

## Test checklist

- [ ] Paper = **A4**, orientation **Portrait**, scale **100%**
- [ ] Printer / PDF driver: **Fit to page OFF**, no “shrink to fit”
- [ ] Preview matches PDF page-for-page (same Courier, margins, pitch)
- [ ] Chart pages (DETAILED 14–16) stay 6.5 pt; `#` lines never wrap
- [ ] “Page No. :N” sits on each sheet; no blank trailing page
- [ ] Compare PDF to reference: overlay or measure left ≥ 21.6 pt, top ≥ 42 pt

## Troubleshooting (driver differences)

| Symptom | Likely cause | Fix |
|---|---|---|
| Whole page slightly smaller | Fit to page / scaling | Driver: 100%, Fit OFF |
| Left/top clipped or shifted | Hard margin ignored | Keep `GanitPrintService` HardMargin offset |
| Chart `#` skewed | Wrap or proportional font | Courier New only; NoWrapShrink |
| Fewer lines than preview | Auto line spacing | Fixed `BodyPitchPt` / `ChartPitchPt` |
| Letter crop on A4 PDF | Wrong PaperSize | `ApplyPaper` forces A4 hundredths |

`TextGanitPreviewTests` covers defaults, pagination, shrink-not-wrap, tab expand, and wide chart lines. Physical printers are not hit in CI.
