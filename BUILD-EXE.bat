@echo off
setlocal
cd /d "%~dp0"
REM Find the .NET CLI even when the installer did not refresh PATH.
set "DOTNET_EXE="
where dotnet >nul 2>nul
if not errorlevel 1 for /f "delims=" %%D in ('where dotnet') do if not defined DOTNET_EXE set "DOTNET_EXE=%%D"
if not defined DOTNET_EXE if exist "%ProgramFiles%\dotnet\dotnet.exe" set "DOTNET_EXE=%ProgramFiles%\dotnet\dotnet.exe"
if not defined DOTNET_EXE if exist "%ProgramFiles(x86)%\dotnet\dotnet.exe" set "DOTNET_EXE=%ProgramFiles(x86)%\dotnet\dotnet.exe"
if not defined DOTNET_EXE (
  echo Could not locate dotnet.exe.
  echo If you installed the SDK just now, restart Windows and try again.
  pause
  exit /b 1
)
echo Using .NET CLI: "%DOTNET_EXE%"
echo Installed SDKs:
"%DOTNET_EXE%" --list-sdks
"%DOTNET_EXE%" --list-sdks | findstr /b "10." >nul
if errorlevel 1 (
  echo .NET 10 SDK was not found by this installation.
  echo Install the Windows x64 SDK from https://dotnet.microsoft.com/download/dotnet/10.0
  pause
  exit /b 1
)
powershell -NoProfile -ExecutionPolicy Bypass -Command "$env:PATH = Split-Path -Parent '%DOTNET_EXE%' + ';' + $env:PATH; & '%DOTNET_EXE%' publish '%~dp0src\CampusConnectX\CampusConnectX.csproj' -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o '%~dp0dist\win-x64'; if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }"
if errorlevel 1 (
  echo Build failed. Copy the full error above and send it to ChatGPT.
  pause
  exit /b 1
)
echo BUILD COMPLETE.
echo EXE: "%~dp0dist\win-x64\CampusConnectX.exe"
pause
