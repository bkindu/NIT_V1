# 06 — Code modification guide

Build after every change:

```
dotnet build NirmalaAstro.slnx
```

Run:

```
dotnet run --project Nirmala\Nirmala.vbproj
```

Tests:

```
dotnet test Nirmala.Tests\Nirmala.Tests.vbproj
```

Set the startup project to `Nirmala` inside Visual Studio so F5 hits `Nirmala\Program.vb`.

Roll back a bad edit with git: `git checkout -- path\to\file` if the file was committed. If it was not committed, use the editor undo. Do not `git reset --hard` unless you mean to drop every uncommitted file.

## Change a button's behaviour

Example: Generate on the shared sheet.

1. Find `RunGenerate` in `SharedHoroscopeEntryView.vb`.
2. See which `RunRequest` it builds and the event it raises.
3. Follow `MainShell.Forward` → `Program.vb` → `ShellBridge.Run` → `aData_Entry.RunFromShell` → `Cmd_OK_Click` → `Control_Panel`.
4. Change the step that is actually wrong. A label change stays in the view. A planet change stays in a module.
5. Do not change `zVariables` names.
6. Build, generate one chart, and run the test project.

## Add a validation rule

1. Prefer the view, next to the existing `_error` or `_message` label, so the user sees the text on the form.
2. If the old form also checks the same field (`Chk_Validity_Dt`, or a `MsgBox` in `Cmd_OK_Click`), update that too. Otherwise the hidden form still rejects a value the new form accepted.
3. Keep the old message text if you are replacing a `MsgBox`, so users who know the VB6 program recognise it.
4. Test empty, valid, and one invalid value.

## Modify a database query

1. Search the table name in `Nirmala` and `Nirmala.Ui`.
2. Chart tables use SQL text and `modDB` parameters. Panchang uses stored procedures.
3. Change the SQL and the columns the code reads together.
4. Do not put the new SQL in a view.
5. Test with the database you named in `App.config`. A query that works on an empty database can still be the wrong one.

## Add a database column

1. Add the column in a new script. Do not rely on re-running `01_schema.sql` to alter an existing table. That script only creates a table when it is missing.
2. Update the `INSERT` and `SELECT` that touch the table.
3. Update `ShellBridge` if the value comes from the screen.
4. Leave unrelated tables alone. There are no foreign keys in pass-1, so the database will not warn you about a missed table.

## Change a stored procedure

Only panchang procedures exist, and `SQL\05_panchang.sql` is damaged in the middle. Edit a procedure in SSMS only after you have a clean `CREATE OR ALTER` script. Then update the matching repository method in `PanchangRepositories.vb` if the parameters change. Test import, history, and undo.

## Add a form

1. Add a class under `Nirmala.Ui\Views` that inherits `UserControl`.
2. Build it from `ReportPage` or `FormGrid` and `Theme`.
3. Add a key in `AppMenus.TopOrder` if it is a new module. That changes the 15-item rule. If the owner still wants exactly those 15, do not add a sixteenth without agreement.
4. Handle the key in `MainShell.OnMenu`.
5. If it calculates, add a `RunRequest.Kind` and a `ShellBridge` case.
6. Do not copy `DetailedHoroscopeEntryView`.

## Add a menu item that is not a module

`MainShell.BuildMainMenu`. Keep Settings disabled unless you also build a settings screen. There is no settings form now.

## Modify a report sentence

Edit the `tt "..."` call in the module named in [03_Module_Reference.md](03_Module_Reference.md). Generate, then diff `Text_Ganit.Txt` against a copy you saved first. The preview should show the same characters.

## Change printing

`PrintSettings` for margins and point size. `ReportPageRenderer` for fit behaviour. `a4Functions_Print_RTF.vb` for the old printer path. Test with `TextGanitPreviewTests` and one on-screen preview. See [Forms/F06_TextGanitPreview.md](Forms/F06_TextGanitPreview.md).

## Change application settings

`Nirmala\App.config` connection string. Rebuild so `Nirmala.dll.config` is copied (`CopyToOutputDirectory` is `PreserveNewest`). If you edit the file in `bin` only, the next build overwrites it.

## Modify authentication

There is nothing to modify. Adding login means a new form, a user store, and a check in `Program.Main` before `Application.Run`. That is new work, not a setting.

## Add an API integration

There is no HTTP client in the project files. Adding one needs a package decision (the project rule is to ask before new NuGet packages) and a place that is not `Theme.vb`. Do not call the network from a paint method.

## Fix a bug

1. Write the steps that fail.
2. Find the feature in [14_Feature_to_Code_Mapping.md](14_Feature_to_Code_Mapping.md).
3. Breakpoint the method in [08_Testing_and_Debugging_Guide.md](08_Testing_and_Debugging_Guide.md).
4. Fix that method.
5. Run the matching test class and the manual case.
6. If the bug is a wrong planet, do not "fix" it in the view by replacing the label.

## What should not be changed together

Do not change calculation and theme in one edit. You will not know which one broke the screen.

Do not rename `sChoice` values (`DETAILED`, `KUNDALI`, `MATCH_MAKING`, and the rest). `Control_Panel` compares those strings.

Do not rename public methods that the VB6 comment marks (`' VB6: Control_Panel`). Other modules call them by name.
