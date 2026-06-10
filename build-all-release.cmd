@echo off
cd /d "%~dp0"
call build-rtv-release.cmd
if errorlevel 1 exit /b 1
call build-ems-release.cmd
if errorlevel 1 exit /b 1
call build-srm-release.cmd
if errorlevel 1 exit /b 1
echo.
echo All release builds completed:
echo   ..\wbin\Release_RTV\VEXI_RTV.exe
echo   ..\wbin\Release_EMS\VEXI_EMS.exe
echo   ..\wbin\Release_SRM\VEXI_SRM.exe
