# 13 — Troubleshooting

## The window opens and Generate does nothing

You started `Nirmala.Ui`. Its `Program.Main` does not attach `RunRequested`. Start `Nirmala\bin\Debug\net10.0-windows\Nirmala.exe` or set startup project `Nirmala`.

## Status says "Open a data entry screen first."

File → Save, Refill, or Clear ran while the page was not `SharedHoroscopeEntryView`. Bio-rhythms, graphology, panchang, palmistry, and the report boards do not implement those menu commands. Open Detailed Horoscope first, or use the button on the page you are on.

## Status says "Generate a report first."

Print or Export PDF ran before `ReportKind` was set. Generate, wait until status is Ready, then print.

## Status shows "Section … failed"

Open `%TEMP%\nirmala-report.log`. The section name matches `RunReportSection` in `a1Action_Plan.vb`. Fix that module. The outer message is intentional. The real exception is the inner one in the log.

## A crash with no message box

`%TEMP%\nirmala-run.log`. `Program.OnThreadException` writes it and calls `ShowStatus`. If the shell is already gone, only the log exists.

## "Connection string NirmalaDB is missing"

`Nirmala.dll.config` is not beside the exe, or the `<add name="NirmalaDB">` entry was removed. Rebuild so the copy from `App.config` is refreshed. Do not only edit `bin\...\Nirmala.dll.config` if you are about to build again.

## "Cannot open database NirmalaDB"

LocalDB is installed but the script was not run. Run `SQL\01_schema.sql` in SSMS against `(localdb)\MSSQLLocalDB`.

## Panchang throws on a procedure name

`SQL\05_panchang.sql` was not applied, or it stopped at `CREATE OR ALTER PROCEDURE dbo.ROLE`. Create the procedures by hand from the valid `CREATE OR ALTER PROCEDURE dbo.usp_*` blocks. Skip the English prompt in the middle of the file.

## Place list is empty

`MainShell.New` swallows the load error and uses an empty list. Check the log and the `Place` table. Atlas can still add a place if the database is up.

## Generate works but the new field is ignored

`ShellBridge.RunEntry` does not copy it, or `RunGenerate` does not put it on `RunRequest`. The screen and the hidden `aData_Entry` are different objects.

## Two muhurat windows

`MuhuratView` is the page. `Control_Panel` also `Show`s `Nirmala\Forms\Muhurat.vb` when `sChoice` is `MUHURAT`. That is current behaviour, not a random popup.

## Print uses the wrong report

`ReportShelf` key does not match the button's kind. Compare the string in `ForwardPrint` with the string passed to `ReportShelf.Keep`.

## Hindi or Punjabi looks like boxes

The face `Kundli` or `Asees` is not installed. `sFontName` still says that name. Install the font, or switch language to English (`Opt_Font_E`, language value 2).

## Chart drawing disagrees with the text

The drawing reads the text (`KundliDiagram`, `MatchReport`, `LalKitabReport`). Fix the text module if both are wrong. Fix the reader if only the drawing is wrong.

## Save does not insert

`Record_F_Natives.SN` is required. Save yes must send a serial. A duplicate `SN` fails the primary key. The error should reach the status bar or a `MsgBox` in `aData_Entry`.

## Atlas update changes nothing

The update matches the old place name. Renaming in the text box does not update the row. This matches the VB6 form.

## Build error about net10

The installed SDK is older than `net10.0-windows`. Install the .NET 10 SDK. The project files do not target `net8` anymore, even though old `bin\Debug\net8.0-windows` folders may still be on disk. Those folders are stale output.

## Tests fail only on DetailedGoldenGenerate

That test writes a full report and may need the database and the golden file. Read `DetailedGoldenGenerate.vb` before changing calculation code to satisfy it.

## You edited Theme and Atlas did not change

Atlas uses the theme under `Nirmala\UI`, not `Nirmala.Ui\UI\Theme.vb`.

## You edited DetailedHoroscopeEntryView and the screen did not change

That class is not opened. Edit `SharedHoroscopeEntryView.vb`.

## File in use

Stop the running `Nirmala.exe` before building. The exe locks `Nirmala.Ui.dll`.
