@echo off
rem Runs log.ps1 without changing the PowerShell execution policy (bypass for this call only).
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0log.ps1" %*
