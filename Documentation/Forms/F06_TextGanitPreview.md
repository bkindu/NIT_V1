# F06 — Text Ganit preview

## Form details

| Item | Value |
|---|---|
| Class | `TextGanitPreviewForm` |
| File | `Nirmala.Ui\Views\TextGanitPreviewForm.vb` |
| Opened by | `Nirmala\Program.vb` `ShowPreview`, `ShowDialog(owner)` |
| Closed by | the dialog close button. It does not close the main window |
| Data | `PrintJobContext` plus `TextGanitViewModel` |
| Related | `Preview\PrintSettings.vb`, `Preview\ReportPageRenderer.vb`, `Preview\PagePreviewControl.vb`, `Preview\PreviewControls.vb`, `Preview\GanitPrintService.vb` |

There is no designer file.

## Layout

```
TextGanitPreviewForm
 ├── toolbar: _back, _forward, _search, _searchHint, _pageBox, _pageTotal, _zoom
 ├── _preview (PagePreviewControl) the paper
 ├── side or lower options (see _middle TableLayoutPanel)
 │    ├── _paper, _pagesBox, _rangeError
 │    ├── _allPages, _currentPage
 │    ├── _portrait, _landscape
 │    ├── _bold
 │    ├── _red, _blue, _magenta, _black
 │    ├── _marginLeft, _marginRight, _marginTop, _marginBottom
 │    └── _match, _matchOne
 ├── _statusZoom, _statusPage, _message
 └── _debounce timer (rebuilds the page after edits)
```

`ToolbarButton`, `ColorRadio`, `OrientationRadio`, and `MarginUpDown` are in `Preview\PreviewControls.vb`.

## What the preview is allowed to change

It may change paper, colour, bold, margins, zoom, and which page you look at. It must not rewrite the horoscope sentences. `DrawnText_MatchesTheBuilderCharacterForCharacter` in the tests locks that.

Default margins and the 9 pt / 6.75 pt sizes are in `PrintSettings`, documented in [Modules/M06_Print.md](../Modules/M06_Print.md).

## Manual changes

### Change the default margin

File `Nirmala.Ui\Preview\PrintSettings.vb`. Properties `MarginLeft`, `MarginRight`, `MarginTop`, `MarginBottom`. They are millimetres. The test `Margins_ClampToZeroAndFifty` rejects values outside 0–50, so a 60 mm margin will not stick if the view model clamps.

Side effect: every report preview, not one module.

### Change the font size

`PaperPoint` (9) and `NarrowPoint` (6.75). The fitter may still shrink `PaperPoint` when a line is wider than the margins. Set a larger size only if you accept smaller text on wide kundli lines.

### Add a toolbar button

Add a `ToolbarButton` next to `_back` in the form's build method. Do not add it on `MainShell`. Test next/previous still stop at the ends (`Navigation_StopsAtTheEnds`).

## Test

| ID | Steps | Expected |
|---|---|---|
| PV-1 | Generate Detailed, Print | Dialog. Courier, bold, black, page 1 of many |
| PV-2 | Page box `1-2, 4` | Those pages. `PageRange_ParsesSingleListRangeSpacesAndReverse` |
| PV-3 | Page `999` | `_rangeError`. Out of range rejected |
| PV-4 | Zoom in and out | `_preview` redraws. Status zoom changes |
| PV-5 | Search a word that exists, then Next | Stays inside the report |
| PV-6 | Landscape | Paper orientation flips. Lines still do not wrap mid-word |
| PV-7 | Close the dialog | Main window still on the same module |

Physical printing and PDF writing were not executed while this guide was written. Use PV-1 on screen first. Then use the preview's print or PDF command once, and compare one page to the text file.
