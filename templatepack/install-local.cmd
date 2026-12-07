@echo off
rem Packs this repository as a template and installs it from the local package.
rem Use it to try changes before publishing. Afterwards: dotnet new pulse-api -n YourProject
setlocal
set "ROOT=%~dp0.."
set "OUT=%ROOT%\nupkg"

if exist "%OUT%" rd /s /q "%OUT%"

dotnet pack "%~dp0Pulse.CleanArchitecture.Templates.csproj" -c Release -o "%OUT%" || exit /b 1

dotnet new uninstall Pulse.CleanArchitecture.Templates >nul 2>&1
for %%F in ("%OUT%\Pulse.CleanArchitecture.Templates.*.nupkg") do dotnet new install "%%F" || exit /b 1

echo.
echo Installed. Create a project with:  dotnet new pulse-api -n YourProject
