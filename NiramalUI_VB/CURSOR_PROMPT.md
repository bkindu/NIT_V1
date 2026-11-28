\xEF\xBB\xBF# Paste this into Cursor (Agent mode)

You are a senior VB.NET WinForms engineer modernizing the desktop app "Niramal V2" (VB.NET, WinForms).
Give EVERY form the same modern LIGHT theme and better UX without changing business logic, database code,
calculations, report generation, or control Names used by existing event handlers.
All code you write must be VB.NET (never C#) and use conservative syntax that compiles on VB 10 / .NET Framework 4.0+
(no `$""`, no `?.`, no Async/Await, no NameOf, no tuples). Follow the rules in `.cursor/rules/ui-theme.mdc`.

## Reference files (read first)
@UI/Theme.vb  @UI/ThemedForm.vb  @UI/Controls.vb  @UI/PersonCard.vb  @MatchMakingForm.vb  @.cursor/rules/ui-theme.mdc
The attached screenshot is the OLD UI I am replacing. MatchMakingForm.vb is the target look; copy its pattern for every form.

## Step 1 – Audit (then STOP and wait for my "go")
1. Add the UI folder files to the project (Add > Existing Item) and confirm the project builds.
2. List every Form/UserControl: path, base class, whether it has a Designer file, control count, custom drawing,
   event handlers that must be kept. Propose a migration order (Data Entry Sheet / Match Making first).
3. Tell me the project's target framework and Visual Basic language version.

## Step 2 – Foundation
1. In each form's `*.Designer.vb`, change `Inherits System.Windows.Forms.Form` to `Inherits ThemedForm`
   (only that line). Build. Forms not yet migrated are auto-restyled by ThemeApplier.
2. If the app's startup form is set in My Project > Application, keep it. Do not change startup logic.

## Step 3 – Migrate each form (one at a time, build after each)
A. Layout: left Sidebar (same on all forms, remove "Future use" buttons from UI), top title + subtitle,
   center Cards, bottom action bar (secondary left, primary right). Use TableLayoutPanel/FlowLayoutPanel + Dock/Anchor.
   Must scale cleanly at 100–200% DPI.
B. Controls (keep control Names): TextBox → ThemedTextBox, radio pairs → SegmentedControl, on/off CheckBox → ToggleSwitch,
   place ComboBox → PlaceCombo (keep existing place list and Add/Del/Edit logic), Button → RoundButton,
   Panel/GroupBox → Card, DataGridView → ThemeApplier.StyleGrid, info/error MessageBox → Toast.
C. Wording: "OK" → the real action ("Create match report"), "Refresh" → "Clear form", "Refill Previous" → "Restore previous entries".
D. UX: logical Tab order, AcceptButton/CancelButton, visible focus, inline validation (red border, no popup),
   tooltips on icon-only buttons, no long work on the UI thread in new code.
E. Verify: zero new warnings, every original field/button/handler still present and wired; give me a click-test checklist.

## Rules
- No hard-coded colors/fonts outside Theme.vb. Spacing 4/8/12/16/24. Card radius 16, input/button radius 10.
- Never rename/delete existing public members, tables, config keys, report templates. Ask before deleting any file.
- One form per step; stop and summarize. If something is ambiguous, ask one short question.

## Deliverables
Audit list → migrated forms one by one → CHANGELOG.md per form → final consistency pass
(search for remaining hard-coded Color./Font usage, default Windows buttons, and forms not inheriting ThemedForm).

Start with Step 1.
