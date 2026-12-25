@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1
if errorlevel 1 goto sdkerror
dotnet --list-sdks | findstr /B /L "10." >nul
if errorlevel 1 goto sdkerror
if not defined NINAH_GAME_DIR set /p "NINAH_GAME_DIR=Enter full game folder path (without quotes): "
if not exist "%NINAH_GAME_DIR%\MelonLoader\net6\MelonLoader.dll" goto patherror
if not exist "%NINAH_GAME_DIR%\MelonLoader\Il2CppAssemblies\Assembly-CSharp.dll" goto patherror
dotnet build GuestMultiplier.csproj -c Release -o Compiled
if errorlevel 1 goto builderror
echo Build succeeded. Copy ONLY Compiled\GuestMultiplier.dll into the game's Mods folder.
pause
exit /b 0
:sdkerror
echo .NET 10 SDK x64 is required to build. Install it from https://dotnet.microsoft.com/download/dotnet/10.0
pause
exit /b 1
:patherror
echo Game directory or generated MelonLoader assemblies not found.
echo Install MelonLoader and launch the game once, then try again.
pause
exit /b 1
:builderror
echo Build failed. Do not install an old or incomplete DLL. Save the full console output.
pause
exit /b 1
