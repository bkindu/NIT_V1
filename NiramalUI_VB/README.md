# Niramal V2 – modern light UI (VB.NET WinForms)

Works with VB 10 / .NET Framework 4.0 and newer (also .NET 8/10 WinForms).

## Use in your existing project
1. In Visual Studio: Project > Add > Existing Item... and add all files from the `UI` folder.
   (Optional: add `MatchMakingForm.vb` as the example/new screen.)
2. In each form's `*.Designer.vb`, change `Inherits System.Windows.Forms.Form` to `Inherits ThemedForm`.
   Old buttons, textboxes, combos, labels and grids are restyled automatically.
3. Replace old controls form by form (keep control Names so `Handles` clauses keep working).
4. Change colors/fonts only in `UI/Theme.vb`.
5. Wire your real logic in `MatchMakingForm.vb` (`OnCreate`, `OnAddPlace`, `OnRestore`).
6. If a class name clashes with yours (Card, Toast, Place, Sidebar, Theme), rename it or wrap the UI files in `Namespace UI`.

## Demo only
`Niramal.vbproj` + `Program.vb` run the sample screen: `dotnet run` (Windows).
