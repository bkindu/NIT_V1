# 15 — Regression checklist

Run this after a change that touches a screen, a report, or SQL. Mark each line pass or fail in your own notes. Nothing here was executed as a pass while the documentation was written.

## Build

- [ ] `dotnet build NirmalaAstro.slnx` succeeds.
- [ ] `dotnet test Nirmala.Tests\Nirmala.Tests.vbproj` succeeds, or you can explain a failure in `DetailedGoldenGenerate` from that file.

## Startup

- [ ] Startup project is Nirmala.
- [ ] Window opens maximised on Detailed Horoscope.
- [ ] Status left text is `Niraml V2 | Astrology Software`.
- [ ] Status right text is `Ready`.
- [ ] Top strip and left list show the same 15 names in the same order.

## Entry and calculation

- [ ] Detailed Generate with Save no writes `Text_Ganit.Txt`.
- [ ] Print stays disabled before that, and explains why.
- [ ] Print opens `TextGanitPreviewForm`.
- [ ] The preview text matches the file. Lines are not rewrapped.
- [ ] Kundli Generate opens `HoroscopeBoardView`.
- [ ] Medium Generate does not throw `Section ... failed`.
- [ ] Match Generate opens the match dashboard with boy and girl separated.
- [ ] Varsh Phal uses the year box, or this year when the box is empty.
- [ ] Lal Kitab Generate opens `LalKitabVarshView`.
- [ ] Prashan Generate opens the board and Back opens Prashan.
- [ ] Numerology OK opens the dashboard.
- [ ] Palmistry OK opens the result.
- [ ] Research search returns or shows an empty state.
- [ ] Bio-rhythms Generate finishes without a missing-method error.
- [ ] Graphology still reaches the old form.

## Data

- [ ] Place list loads.
- [ ] Atlas add appears in the list after the form closes.
- [ ] Search (Ctrl+O) finds a saved native.
- [ ] Save yes with a new serial inserts one row.
- [ ] Save yes with the same serial does not create a second row.

## Panchang

- [ ] Panchang page loads or shows a database error you can read.
- [ ] Muhurat Finder opens from that page and Back returns to Panchang.
- [ ] Import preview rejects an impossible date.
- [ ] Muhurat menu shows printed text.

## UI

- [ ] F11 toggles full screen.
- [ ] Restore-down at about 1280×720 does not clip the Generate path.
- [ ] Esc behaviour is noted for the screen you changed (the shell does not handle Esc in `New`).
- [ ] Disabled Print cannot be clicked.
- [ ] You did not add a second scrollbar inside a card.

## Safety

- [ ] You did not change a formula while changing a colour.
- [ ] You did not commit a password.
- [ ] `SQL\05_panchang.sql` was not executed as a whole if the `dbo.ROLE` line is still there.
