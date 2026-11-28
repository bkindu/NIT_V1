# Report sheet

Every module screen is a `ReportPage`. The shell keeps the title bar, module tabs, sidebar, and status bar. Only the page scrolls.

## Build a screen

1. `Dim page As New ReportPage()`
2. `Dim header As New ReportHeader("Panchang")` then `header.Subject = "Monday, 16 November 2026 · Patiala, India"`.
3. `header.AddButton(...)` for Back to Entry, Export PDF, and Print. Print uses `ButtonRole.Primary`.
4. `page.SetHeader(header)`.
5. Add sections top to bottom with `page.Add`.

## Section types

| Type | Control | Use |
|---|---|---|
| Key results | `SummaryStrip` | Two to four label + value cells |
| Section | `ReportSection` | Title, rule, then one body |
| Two columns | `ReportSplit` | Short tables of similar height. Stacks below 1100 px |
| Label / value | `KeyValueTable` | Plain labels, or `MaroonLabels = True` for kundli particulars |
| Rows | `ReportDataTable` | Cream header, row rules, right-aligned numbers |
| Paragraph | `NarrativeBlock` | Wrapped body text |
| Tiles | `TokenRow` | Letter or number tiles |
| Bars | `BarChart` | Counts for 1 to 9 |
| Chart | `ChartPanel` + `NorthIndianChart` | One, two, or rows of two diamonds |
| Note | `NoteBox` | Neutral, or warning when `warning` is true |
| Footer | `ReportFooter` | Company line, once |

Colours and fonts come from `Theme`. Do not hard-code them.

## Empty text

`ReportText.Display` shows "No value returned". `ReportText.CleanLines` drops lines made only of `=`, `-`, or `*`, and drops a line that repeats the one before it. `ReportText.SentenceCase` lowers an all-capital heading.

## Print

Print and Export PDF on Panchang still open the existing text preview. The on-screen blocks are the same controls a later print pass can draw.
