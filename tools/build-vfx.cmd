@echo off
rem Runs build-vfx.ps1 without changing the PowerShell execution policy (bypass for this call only).
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build-vfx.ps1" %*
