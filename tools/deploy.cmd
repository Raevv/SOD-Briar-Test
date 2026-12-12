@echo off
rem Runs deploy.ps1 without changing the PowerShell execution policy (bypass for this call only).
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0deploy.ps1" %*
