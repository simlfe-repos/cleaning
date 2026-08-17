@echo off
setlocal
cd /d "%~dp0"

echo Cleaning generated MAUI build files...
if exist bin rmdir /s /q bin
if exist obj rmdir /s /q obj
if exist .vs rmdir /s /q .vs

dotnet workload restore sim_cleaning_manager.slnx
if errorlevel 1 exit /b %errorlevel%

dotnet restore sim_cleaning_manager.slnx
if errorlevel 1 exit /b %errorlevel%

dotnet build sim_cleaning_manager.slnx -f net10.0-windows10.0.19041.0 --configuration Debug
if errorlevel 1 exit /b %errorlevel%

echo Clean build completed successfully.
endlocal
