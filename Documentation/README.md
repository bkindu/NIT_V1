# Nirmala / Niraml V2 — Programming Reference

This folder is a maintenance guide for the project in `D:\Projects\NirmalaAstro`. It was written from the source code on 25 October 2026. It does not replace the code. When this text and the code disagree, trust the code.

The application you run is a Windows desktop astrology program. There is no website, no login screen, and no separate API server.

## How to use this folder

| I want to… | Open |
|---|---|
| Understand what the program is | [00_Project_Overview.md](00_Project_Overview.md) |
| See how the pieces connect | [01_Project_Architecture.md](01_Project_Architecture.md) |
| Find a folder or file | [02_Solution_and_Folder_Structure.md](02_Solution_and_Folder_Structure.md) |
| See what a calculation module does | [03_Module_Reference.md](03_Module_Reference.md) and [Modules](Modules) |
| See what a screen does | [04_Form_Wise_UI_UX_Reference.md](04_Form_Wise_UI_UX_Reference.md) and [Forms](Forms) |
| Find a button, box, or event | [05_Control_and_Event_Reference.md](05_Control_and_Event_Reference.md) |
| Change behaviour safely | [06_Code_Modification_Guide.md](06_Code_Modification_Guide.md) |
| Understand the database | [07_Database_Reference.md](07_Database_Reference.md) |
| Build, run, and debug | [08_Testing_and_Debugging_Guide.md](08_Testing_and_Debugging_Guide.md) and [11_Build_Run_and_Deployment_Guide.md](11_Build_Run_and_Deployment_Guide.md) |
| Change colours, fonts, spacing (token list) | [09_UI_UX_Design_System.md](09_UI_UX_Design_System.md) |
| Koi bhi design badalni ho — steps | [18_Design_Change_Steps.md](18_Design_Change_Steps.md) |
| Lagna Kundli ki height, bars, birth-data row | [17_How_To_Resize_Report_Pieces.md](17_How_To_Resize_Report_Pieces.md) |
| See what else a change can break | [10_Dependency_and_Impact_Analysis.md](10_Dependency_and_Impact_Analysis.md) |
| Look up a word | [12_Glossary_for_Beginners.md](12_Glossary_for_Beginners.md) |
| Fix a common failure | [13_Troubleshooting_Guide.md](13_Troubleshooting_Guide.md) |
| Jump from a feature to a file | [14_Feature_to_Code_Mapping.md](14_Feature_to_Code_Mapping.md) |
| Re-test after a change | [15_Regression_Test_Checklist.md](15_Regression_Test_Checklist.md) |
| See what was checked, and what was not | [16_Coverage_Audit.md](16_Coverage_Audit.md) |

## Two layers you must keep separate

1. **Screens** live in `Nirmala.Ui`. They collect birth details and draw the report.
2. **Calculations** live in `Nirmala\Modules`. They are a conversion of the old VB6 program. They write the report text into `.\Text_Ganit.Txt` and into the global string `Tx`.

The file that joins them is `Nirmala\Program.vb`. If you start `Nirmala.Ui` by itself, the screens open, but Generate has nobody listening. Start the `Nirmala` project.

## Older notes

`docs\` already holds conversion notes (`PROGRESS.md`, `LEGACY_INDEX.md`, `ui-migration.md`) and screen pictures. Those files were not overwritten. This `Documentation\` folder is the maintenance reference.

## Secrets

Connection details are in `Nirmala\App.config`. This guide names the setting (`NirmalaDB`) and the server style (`(localdb)\MSSQLLocalDB`, Windows login). It does not copy a password. The checked-in string uses Windows authentication, so there is no SQL password in that file.
