# 12 — Glossary

| Word | Meaning in this project |
|---|---|
| Niraml V2 | The name on the window. The folder is NirmalaAstro. The code namespace is `Nirmala` or `Nirmala.Ui` |
| VB6 | The old language. Many comments say `' VB6: name` |
| Form | A window. New pages are usually a `UserControl` inside `MainShell`, not a separate `Form`, except preview, search, Atlas, and the old windows |
| View | A class in `Nirmala.Ui\Views` |
| Shell | `MainShell`, the outer window |
| Module (menu) | One of the 15 features |
| Module (code) | A `Public Module` in `Nirmala\Modules`, shared functions with no instance |
| `sChoice` | Text such as `DETAILED` or `KUNDALI` that selects the calculation |
| `Tx` | The report text being built in memory |
| `tt` | The subroutine that appends a line to `Tx` |
| Text Ganit | The printable calculation report |
| Text Phalit | The prediction reading |
| Generate | The action that runs the calculation. File → Save also calls `RunGenerate` |
| `RunRequest` | The bag of field values passed from the screen to the host |
| `ShellBridge` | The class that copies `RunRequest` onto the hidden old form |
| `ReportShelf` | Memory copy of a report so print does not mix modules |
| Kundli | Birth chart. North Indian style in the new drawings |
| Lagna | Ascendant. Often `ASC` in the text |
| Graha | Planet |
| Rashi | Sign |
| Nakshatra | Lunar mansion |
| Panchang | The five limbs of the day, plus sun times |
| Muhurat | An elected time |
| Dasha | Planetary period. Vimshottari is the main one |
| Varga | A divisional chart. Shodasha varga means sixteen of them |
| Shadbala | Sixfold planetary strength |
| Ashtakavarga | A sign-strength system |
| Varsh Phal | The yearly chart. Tajik methods in `qVarshPhal` |
| Prashan | A horary chart. Question text is not saved |
| Match / guna | Compatibility of two charts |
| Lal Kitab | A separate reading system in `rLalKitab` |
| Ayanamsa | The offset from tropical to sidereal longitude |
| Julian day | A continuous day count. `DT2JD` and `DT2JDF` |
| LocalDB | The free SQL Server instance `(localdb)\MSSQLLocalDB` |
| `modDB` | The four functions that run SQL |
| Designer file | `*.Designer.vb`. Visual Studio generates parts of it. New screens do not have one |
| Token | A named colour or font in `Theme`, such as `Primary` |
| DPI | Screen scale. 150% means fonts and `Theme.Px` sizes grow |
| Golden file | `Nirmala.Tests\Golden\Text_Ganit.TXT`, a known-good report |
| Windows-1252 | The character set used for `Text_Ganit.Txt` |
| Option Strict | `Nirmala.Ui` turns this on. Types must match. `Nirmala` does not set it in the project file that was read |
| MDI | Multiple document interface. `mdi_Nirmala` is the old host. The new UI is one page at a time |
| Identity | A SQL column that numbers itself. `Record_F_Natives.SN` is not an identity |
| Stored procedure | A named SQL command stored in the database. Used for panchang, not for the 29 chart tables |
