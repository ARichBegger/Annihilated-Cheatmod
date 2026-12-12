@echo off
chcp 65001 >nul
setlocal EnableDelayedExpansion
title Install Annihilated Dreak Tweaks

echo ============================================================
echo   Annihilated Dreak Tweaks - One-click Installer
echo   (Dreak / kick damage + slot limit + back-row fix)
echo ============================================================
echo.

set "MODDLL=AnnihilatedDreakTweaks.dll"
set "GAMEDIR="

echo [1/3] Locating game folder...
rem 1) current folder (if contains Annihilated.exe)
if exist "%~dp0Annihilated.exe" set "GAMEDIR=%~dp0"
rem 2) game folder passed by drag-and-drop onto this .bat
if "%~1" neq "" if exist "%~1\Annihilated.exe" set "GAMEDIR=%~1"
rem 3) Steam default
if not defined GAMEDIR if exist "%ProgramFiles(x86)%\Steam\steamapps\common\Annihilated\Annihilated.exe" set "GAMEDIR=%ProgramFiles(x86)%\Steam\steamapps\common\Annihilated"
if not defined GAMEDIR if exist "%ProgramFiles%\Steam\steamapps\common\Annihilated\Annihilated.exe" set "GAMEDIR=%ProgramFiles%\Steam\steamapps\common\Annihilated"

if not defined GAMEDIR (
    echo   Game folder not found.
    echo   Please drag Annihilated.exe or its folder onto this .bat file.
    echo   Or copy Mods\%MODDLL% into the game's Mods folder manually.
    echo.
    pause
    exit /b 1
)
echo   Found: !GAMEDIR!

echo.
echo [2/3] Checking prerequisites...
if not exist "!GAMEDIR!\MelonLoader" (
    echo   WARNING: MelonLoader folder not found. Please install MelonLoader 0.7.3 first.
    echo   Download: https://github.com/LavaGang/MelonLoader
    echo.
    pause
    exit /b 1
)
if not exist "!GAMEDIR!\Mods" mkdir "!GAMEDIR!\Mods"

echo.
echo [3/3] Installing...
if exist "!GAMEDIR!\Mods\%MODDLL%" (
    copy /Y "!GAMEDIR!\Mods\%MODDLL%" "!GAMEDIR!\Mods\%MODDLL%.bak" >nul
    echo   Backed up old DLL to %MODDLL%.bak
)
copy /Y "%~dp0Mods\%MODDLL%" "!GAMEDIR!\Mods\%MODDLL%" >nul
if errorlevel 1 (
    echo   ERROR: failed to copy DLL.
    pause
    exit /b 1
)

echo.
echo ============================================================
echo   DONE. %MODDLL% installed.
echo   Start the game. Check MelonLoader\Latest.log for [DreakTweaks].
echo ============================================================
echo.
pause
