@echo off
setlocal
set "TARGET=%LOCALAPPDATA%\Programs\CMPLogAnalysis"
if not "%CMP_TARGET%"=="" set "TARGET=%CMP_TARGET%"
set "Q="
if /i "%CMP_QUIET%"=="1" set "Q=-Quiet"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0uninstall.ps1" -Target "%TARGET%" %Q%
exit /b %ERRORLEVEL%
