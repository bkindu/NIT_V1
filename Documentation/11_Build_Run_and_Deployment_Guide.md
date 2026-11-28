# 11 — Build, run, and deployment

## Build

From `D:\Projects\NirmalaAstro`:

```
dotnet build NirmalaAstro.slnx -c Debug
dotnet build NirmalaAstro.slnx -c Release
```

Output:

- `Nirmala\bin\Debug\net10.0-windows\Nirmala.exe`
- `Nirmala.Ui.dll` is copied beside it because Nirmala references Nirmala.Ui
- `Nirmala.dll.config` is copied from `App.config`

The UI project can also build an exe, because its project file says `OutputType` WinExe. That exe is the layout-only entry. Deploy `Nirmala.exe`.

Warnings: both WinForms projects suppress `WFO1000`. A clean build can still show that warning suppressed. Other warnings should be read.

## Run on a developer PC

1. Install the .NET 10 desktop runtime, or the SDK if you build from source.
2. Install SQL Server Express LocalDB, or point `App.config` at another SQL Server.
3. Create the database with `SQL\01_schema.sql`.
4. Load data from `Indu.mdb` using `SQL\02_migrate.sql`. That script was not re-validated line by line for this guide. Read it before you run it on a database that already has rows.
5. Repair and run `SQL\05_panchang.sql` if you need the Panchang menu to read stored days.
6. Start `Nirmala.exe` from its output folder so `.\Text_Ganit.Txt` and `.\PalmIndex.Txt` resolve beside the exe. If you start it from another working directory, those relative paths follow the working directory, not the exe folder. `modDB` reads the config from `AppContext.BaseDirectory`, which is the exe folder. The text file does not.

## Deploy to another PC

Copy the whole `net10.0-windows` output folder, including:

- `Nirmala.exe`
- `Nirmala.dll` and `Nirmala.Ui.dll`
- `Nirmala.dll.config`
- `Microsoft.Data.SqlClient` and its native dependencies (the build output already contains them)
- `Nirmala.ico` is embedded. You do not copy it separately
- `PalmIndex.Txt` if palmistry needs the old list
- any `Assets\Branding` files you rely on

Install the .NET 10 desktop runtime on that PC if you did not publish a self-contained build. The project file does not set `SelfContained`.

There is no installer project in the solution. There is no ClickOnce profile in the `.vbproj` files that were read.

Change the connection string on that PC in `Nirmala.dll.config`. Use Windows authentication only if that Windows user can open the database. Otherwise use a SQL login in the config on that machine and do not commit the password.

## Publish (optional)

```
dotnet publish Nirmala\Nirmala.vbproj -c Release -o D:\Publish\Nirmala
```

Review the folder before you zip it. Do not publish `Nirmala.Tests`.

## Fonts the other PC needs

Segoe UI is standard on Windows. Courier New is standard. `Kundli` and `Asees` are not. Palm and some report lines look wrong without them. Segoe Fluent Icons is optional. `Theme.IconFamily` falls back to Segoe MDL2 Assets.

## What is not a deployment step

- `docs\` and `Documentation\` are not required to run.
- `NiramalUI_VB` is not part of the build.
- `d:\NirmlaV2` is the old source. The new exe does not read the VB6 project. It can still read `Indu.mdb` only if you migrate it.

## After deployment, check

1. The window opens on Detailed Horoscope.
2. The place list is not empty.
3. Generate writes `Text_Ganit.Txt` in the working directory.
4. Panchang either shows a day or a clear database error.
5. Print opens the preview.
