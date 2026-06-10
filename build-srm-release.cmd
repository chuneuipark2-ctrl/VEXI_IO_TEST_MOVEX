@echo off
cd /d "%~dp0"
msbuild VEXI.sln /t:Rebuild /p:Configuration=Release /p:VEXI_CLIENT=SRM /v:m
if errorlevel 1 exit /b 1
echo OK: ..\wbin\Release_SRM\VEXI_SRM.exe
