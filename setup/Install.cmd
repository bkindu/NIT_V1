@echo off
setlocal
cd /d "%~dp0"

echo Installing NirmalaAstro for %USERNAME% ...
echo (Administrator is requested only if SQL LocalDB must be installed.)
echo.

powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install-Nirmala.ps1"
set ERR=%ERRORLEVEL%
if not %ERR%==0 (
  echo.
  echo Install failed with exit code %ERR%.
  pause
  exit /b %ERR%
)

echo.
pause
exit /b 0
