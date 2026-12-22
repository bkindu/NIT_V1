# NirmalaAstro setup (any Windows PC)

Installs:

1. **SQL Server LocalDB** (lightweight SQL Server engine)
2. **NirmalaDB** restored from backup (**schema + data**)
3. **NirmalaAstro** desktop app (self-contained — no separate .NET install)

Connection string used on the target PC:

`Server=(localdb)\MSSQLLocalDB;Database=NirmalaDB;Integrated Security=True;TrustServerCertificate=True;`

## On a target PC (install)

1. Copy `NirmalaAstro-Setup-YYYYMMDD.zip` to the PC and unzip.
2. Double-click **`Install.cmd`** (run as the user who will use the app).
3. Approve the Administrator prompt **only if** SQL LocalDB is not already installed.
4. Wait for database restore + app copy.
5. Start **NirmalaAstro** from the Desktop shortcut.

Requirements: Windows 10/11 **64-bit**. App installs under `%LOCALAPPDATA%\Programs\NirmalaAstro`. Database files under `%LOCALAPPDATA%\NirmalaAstro\Data`.

### Re-install / replace database

```powershell
powershell -ExecutionPolicy Bypass -File .\Install-Nirmala.ps1 -ForceRestore
```

### Uninstall app (keep LocalDB)

```powershell
powershell -ExecutionPolicy Bypass -File .\Uninstall-Nirmala.ps1
```

Drop the database too:

```powershell
powershell -ExecutionPolicy Bypass -File .\Uninstall-Nirmala.ps1 -RemoveDatabase
```

## On the build PC (create the zip)

From the repo:

```powershell
powershell -ExecutionPolicy Bypass -File .\setup\Build-Setup.ps1
```

That script:

- backs up your current LocalDB `NirmalaDB` → `setup\assets\NirmalaDB.bak`
- publishes the app self-contained → `setup\assets\app`
- downloads `SqlLocalDB.msi` into `setup\redist` (if missing)
- writes `NirmalaAstro-Setup-YYYYMMDD.zip` at the repo root

### Folder layout inside the zip

```
Install.cmd
Install-Nirmala.ps1
Uninstall-Nirmala.ps1
README.md
assets\
  NirmalaDB.bak
  app\                 (published Nirmala.exe + runtime)
redist\
  SqlLocalDB.msi
```

## Notes

- LocalDB is enough for single-PC use and matches the checked-in `App.config`.
- Fresh schema-only installs (empty tables) are **not** what this package does; it restores the full backup with data.
- If `SqlLocalDB.msi` download fails during build, download **SQL Server 2022 Express LocalDB** from Microsoft and place `SqlLocalDB.msi` in `setup\redist` yourself, then re-run `Build-Setup.ps1 -SkipPublish -SkipBackup`.
