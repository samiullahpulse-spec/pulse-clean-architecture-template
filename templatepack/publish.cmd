@echo off
rem Publishes the template package to nuget.org.
rem Usage:  templatepack\publish.cmd <NUGET_API_KEY>
rem Create a key at https://www.nuget.org/account/apikeys (scope: Push, glob: Pulse.CleanArchitecture.Templates).
rem Bump <Version> in Pulse.CleanArchitecture.Templates.csproj before each release.
setlocal
if "%~1"=="" (
  echo Usage: %~nx0 ^<NUGET_API_KEY^>
  exit /b 1
)
set "ROOT=%~dp0.."
set "OUT=%ROOT%\nupkg"

if exist "%OUT%" rd /s /q "%OUT%"
dotnet pack "%~dp0Pulse.CleanArchitecture.Templates.csproj" -c Release -o "%OUT%" || exit /b 1

for %%F in ("%OUT%\Pulse.CleanArchitecture.Templates.*.nupkg") do (
  dotnet nuget push "%%F" --api-key "%~1" --source https://api.nuget.org/v3/index.json || exit /b 1
)

echo.
echo Published. It appears on nuget.org after validation (usually a few minutes). Then anyone can run:
echo   dotnet new install Pulse.CleanArchitecture.Templates
