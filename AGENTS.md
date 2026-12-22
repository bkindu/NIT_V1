# AGENTS.md — Nirmala.NET (VB6 → VB.NET, Access → SQL Server)

> Read this file first. Do NOT re-read the whole legacy project. Use `docs/LEGACY_INDEX.md` and open only the one file you are converting.
> UI work: also read `.cursor/skills/niraml-ui-ux/SKILL.md` (tokens, templates, display formats, snippets). Target images: `docs/ui-reference/` (`01`, `03`, `04`, `05`, `06`).

## 1. Project
- Solution: `Nirmala.NET` | Project/namespace: `Nirmala` | DB: `NirmalaDB`
- Target: VB.NET, WinForms, .NET 8 (switch to C# only if owner says so)
- Legacy (read-only, never edit): `d:\NirmlaV2` — VB6 project `NirmlaV2.vbp` (internal name `Indu`), data file `Indu.mdb`
- Startup form: `aData_Entry` (`Data_Entry.frm`). There is no login form.
- Owner is a senior dev: be concise, code first, no tutorials.

## 2. Hard Rules
1. Keep ALL legacy names unchanged for converted VB6 forms: forms, controls (`txtName`, `cmdSave`, `grdItems`), subs, functions, variables, events. Shared UI parts (section 5) are new classes with their own names.
2. Simple code only. No DI, MVVM, repository/generic patterns, async, or extra NuGet packages (ask first). Shared UI parts are plain WinForms controls, no frameworks.
3. Same logic, calculations, validations, and message text as VB6. UI work never changes calculation, database/repository, licence or report-text code.
4. Plain ADO.NET with parameterized queries via `modDB` (and the existing Panchang repositories). UI code never writes SQL.
5. Each converted function gets a comment: `' VB6: <original name>`.
6. Full compilable code. No "rest remains same" placeholders.
7. If unclear, ask ONE precise question. Do not guess.

## 3. Folder Layout
```
Nirmala.NET/
  Nirmala/
    Forms/        one .vb + .Designer.vb per legacy form (shells and dialogs)
    Views/        screens built from shared UI parts (entry views, report views)
    UI/Shell/     ChromeForm, AppTitleBar, MasterShell (menu bar, tab strip, sidebar, status bar)
    UI/Forms/     CommandBar, FormCard, FormGrid, FieldBlock, field controls, ActionBar, FieldValidator, ConfirmDialog
    UI/Report/    ReportPage, ReportHeader, SummaryStrip, ReportSection, KeyValueTable, ThemedGrid, ProgressMeter, ChartPanel, NorthKundli
    Modules/      modDB.vb, other legacy .bas
    Theme.vb      single source of colours, fonts, spacing (plus ReportInk for legacy print colours)
    Resources/    logo, icons
  SQL/            01_schema.sql, 02_migrate.sql, 03_verify.sql
  docs/           LEGACY_INDEX.md, PROGRESS.md, ui-migration.md, ui-reference/
  tools/          check-ui.ps1, ui-baseline.txt
  AGENTS.md
```

## 4. Shared Modules (use, never duplicate)
**modDB**: `GetConnection`, `ExecuteQuery(sql, params) As DataTable`, `ExecuteNonQuery(sql, params)`, `ExecuteScalar(sql, params)`. Connection string in app config. Existing Panchang data layer (`PanchangDb`, `*Repository`, `FileImportService`, `ImportParsers`) is used as is.

**Theme.vb**: the only place for colours, fonts, spacing (`Theme.Px` for DPI). Replaces the old `modTheme.ApplyTheme(form)`. If `modTheme.vb` still exists, make it delegate to `Theme` and delete it when its usage is 0. Never style controls individually and never inline a colour, font or pixel value.

## 5. UI Standard (replaces the old business-card theme; applies to every form, old and new)
Details live in the skill. Summary:

| Role | Token | Hex |
|---|---|---|
| App background, table header | Window | `#F8F0DF` |
| Report sheet, cards | Card | `#FFFCF5` |
| Borders, row lines | CardBorder | `#E6DAC2` |
| Sidebar, tab strip | Sidebar | `#FBF3E2` |
| Active/selected fill | ActiveFill | `#FBE6BD` |
| Buttons, label cells, active tab, focus ring | Primary | `#8C1C1C` |
| Title bar, status bar | DeepMaroon | `#841A2B` |
| Titles only | Heading | `#1F3A6E` |
| Body text, values | BodyText | `#2A3140` |
| Hints, captions | TextMuted | `#6E675A` |
| Error / Good / Warning text | Error / Success / WarningText | `#B3261E` / `#17834B` / `#9A5B00` |
| White text on maroon | OnPrimary | `#FFFFFF` |

- Fonts: Segoe UI only (body 10.5, labels 10 semibold, card title 14, page title 18, report title 28). `Theme.Mono` (Courier New) only for source text and legacy report text. No serif title. Language fonts "Kundli"/"Asees" only through `Theme.ReadingFont`.
- Layout: control height 36, 8 px grid, page padding 24, report max width 980, form max width 900, radius 6/8, focus ring 2 px Primary. Dock/Anchor/TableLayoutPanel/FlowLayoutPanel with AutoSize only; DPI-aware (100/125/150%), usable at 1280x720. The page scrolls once; no scrollbars inside cards; no clipped text.
- Shell on every screen: title bar, menu bar (File, Edit, View, Tools, Help), module tab strip and sidebar listing Home then the SAME 15 modules in the SAME order (sidebar collapses to icons: toggle row, Ctrl+B, View > Collapse side menu; state kept in `UiPrefs`), status bar ("Niraml V2 | Astrology Software" left, "Ready" right). No gold line, no decorative painting, no taglines, no underline under titles, no emoji/glyph icons.
- Entry forms: `FormSchema` + `CommandBar` + `FormCard`(s) + sticky `ActionBar` (Exit left; Print, Generate (OK) right; Print `Enabled=False` + tooltip "Generate a report first"). Label above control, 12-column grid, inline validation. Keyboard: Enter = next field (legacy), Ctrl+Enter = Generate when valid, Esc = close (confirm only if changed), F5 = Refresh, keep legacy F-keys, correct TabIndex.
- Reports: `ReportPage` + `ReportHeader` + `SummaryStrip` + stacked full-width `ReportSection`s (`KeyValueTable` with maroon label cells, `ThemedGrid` tables, `ProgressMeter`, `ChartPanel`/`NorthKundli` with Enlarge and Source text tabs). Empty value = muted italic "No value returned".
- Grids: `ThemedGrid.Apply(grid)` for every DataGridView (header Window fill + muted text, selection ActiveFill, horizontal lines only, no row headers). Graha Spasta table uses a Primary header.
- No `MessageBox` (use inline validation or `ConfirmDialog`), no raw `Button/TextBox/ComboBox/CheckBox/RadioButton/ListBox`, no `FlatStyle`, no `BorderStyle.FixedSingle`.

## 6. Database Rules (Access had no keys/indexes)
- Types: Text→NVARCHAR(n), Long→INT, Integer→SMALLINT, Byte→TINYINT, Double→FLOAT, Currency→DECIMAL(18,2), Date→DATETIME2, Yes/No→BIT, Memo→NVARCHAR(MAX).
- Every table: PRIMARY KEY, NOT NULL where required, DEFAULTs, CHECKs, UNIQUEs.
- FKs with explicit ON DELETE; nonclustered indexes on FK and WHERE/JOIN/ORDER BY columns.
- Normalize to 3NF only after owner approves each change. Keep an old→new column map.
- Keep legacy table/column names unless owner approves a rename.
- Clean dirty data first (duplicates, orphans, bad dates, NULLs, trailing spaces).
- Access SQL → T-SQL: `IIf→IIF/CASE`, `&→+`, `Nz→ISNULL`, `#date#→parameter`, `Format→FORMAT/CONVERT`, `* ?→% _`.
- No audit columns unless approved.

## 7. Token-Saving Rules for the Agent
- Read `docs/LEGACY_INDEX.md` first. Open a legacy file only when converting it.
- Convert ONE form/module per session. Do not load other forms unless it calls them.
- Read only needed line ranges of large `.frm`/`.bas` files; skip designer-only blocks (`Begin VB.* ... End` property lists) and use the control list in the index.
- `grep` for a member before opening a file; open `Theme.vb` once per session; do not re-read files you just edited.
- Do not repeat legacy code in replies. Output only the new code and the mapping table.
- Do not re-explain rules or theme. Refer to this file and the skill.
- After each task, update `docs/PROGRESS.md` (a few lines only) and, for UI work, the row in `docs/ui-migration.md`.
- Never paste whole schema or whole files back to the owner.

## 8. Workflow
1. Schema proposal → owner approval → `01_schema.sql`
2. Migration + verification scripts (`02`, `03`: row counts + checksums)
3. Create solution, `modDB`, `Theme.vb`, shared UI parts (`UI/Shell`, `UI/Forms`, `UI/Report`)
4. Convert forms one by one (startup `aData_Entry` first), each built from the shared parts
5. Final test checklist: data, calculations, reports/printing, old-vs-new output comparison, UI gate passed

## 9. Per-Form Output Format
1. Layout summary (3–6 lines, parts used and docking)
2. Code-behind (full)
3. Mapping table: `Old item | New item | Notes`
4. Behavior differences (Variant, Null, Format(), dates, control arrays, ByRef, Recordset navigation)
5. UI gate line: `check-ui before → after` (counts)

## 10. VB6 Features Needing Replacement (flag, propose simplest option)
| VB6 | Replacement |
|---|---|
| ADODB Recordset | DataTable / SqlDataAdapter |
| MSFlexGrid / DBGrid | DataGridView styled by `ThemedGrid` |
| Data control / DataEnvironment | Plain ADO.NET binding |
| Data Report / Crystal | RDLC or simple PrintDocument (ask owner) |
| Control arrays | Event handler with `Handles` list or `Tag` index (mark clearly) |
| RichTextLib.RichTextBox (RICHTX32.OCX) | WinForms RichTextBox (text preview only, `Theme.Mono`) |
| API calls (`GetDeviceCaps`, `SendMessage` in `a4Functions_Print_RTF.bas`) | P/Invoke |
| VB6 `MsgBox` | inline validation or `ConfirmDialog` (keep the VB6 message text) |

## 11. Automatic UI rule: touch it, migrate it
1. Before editing any `*View.vb`, `*Form.vb`, `*Control.vb` or `*.Designer.vb`, run `powershell -File tools/check-ui.ps1` and look the file up in `tools/ui-baseline.txt`.
2. If listed (legacy styling): migrate THE WHOLE SCREEN to the shared parts in the same change, even for a small fix. Skip only if the owner says "do not migrate".
3. New forms/views start from the skill templates, never from a copy of an old form.
4. After migrating: `check-ui.ps1 -UpdateBaseline`, update the row in `docs/ui-migration.md`.
5. A file not in the baseline must have zero violations. Listed files may only go down.
6. "continue migration" = take the first `todo` row in `docs/ui-migration.md`, one screen per turn.
7. Old → new: `Color.FromArgb`/`Color.*` → `Theme.<token>`; `New Font(...)` → `Theme.*`; `.Location`/`SetBounds`/`SizeType.Absolute` → layout panels + `Theme.Px`; per-view `Header()/Footer()/FieldBlock()/StyleGrid()` → `CommandBar/ActionBar/FieldBlock/ThemedGrid`; `Theme.TextPrimary` → `Heading` (titles) or `BodyText`; hidden Print → disabled + tooltip; blank value → "No value returned".
8. Allowed exceptions: `Theme.vb`, `ReportInk` (legacy print colours in `TextGanitPreviewForm`).
9. Install once: `.git/hooks/pre-commit` containing `#!/bin/sh` newline `powershell -NoProfile -File tools/check-ui.ps1 || exit 1`.

Index of files: `docs/LEGACY_INDEX.md`. UI queue: `docs/ui-migration.md`.

## DECISIONS (owner-approved, do not revisit)
- Language: VB.NET
- Target database name: `NirmalaDB`
- Source data file: `d:\NirmlaV2\Indu.mdb` (do not rename tables/columns until approved)
- 2026-10-11 pass-1 schema: no 3NF, no audit columns, no foreign keys. Keys as in `SQL/01_schema.sql` (`RowId` only on Place, Yogas, Dasa_Lordship_Reading, Uday_Astha, Combustion_4_Uday_Astha).
- NuGet: `Microsoft.Data.SqlClient` only (ADO.NET provider is not in the .NET 8 shared framework).
- 2026-10-25 UI: the business-card theme (`#A63A3F`, `#B5292E`, gold `#F5B800`, `modTheme.ApplyTheme`) is retired. `Theme.vb` + shared UI parts + `tools/check-ui.ps1` are the standard for all forms. Enter = next field (legacy), Ctrl+Enter = Generate.