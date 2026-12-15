@echo off
setlocal
cd /d "%~dp0"
dotnet publish src\Win2Pad.App\Win2Pad.App.csproj -c Release -r win-x64 --self-contained true -p:Version=0.2.0-touchpad.1 -p:DebugType=none -o portable
if errorlevel 1 (
  echo Build failed.
  pause
  exit /b 1
)
if not exist portable\Win2Pad.exe (
  echo Executable not found.
  pause
  exit /b 1
)
copy /y LICENSE portable\LICENSE >nul
copy /y NOTICE.md portable\NOTICE.md >nul
copy /y docs\portable-touchpad.md portable\README.md >nul
echo Build complete. Open portable\Win2Pad.exe to start.
explorer "%~dp0portable"
pause
