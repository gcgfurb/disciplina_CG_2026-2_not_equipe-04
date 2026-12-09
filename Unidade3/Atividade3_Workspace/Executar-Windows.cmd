@echo off
setlocal
pushd "%~dp0" || exit /b 1

if exist "Windows-x64\CG_N3.exe" (
  "Windows-x64\CG_N3.exe"
  goto :finish
)

set "CG_DOTNET="
for /f "delims=" %%D in ('where.exe dotnet.exe 2^>nul') do call :findSdk "%%D"
if not defined CG_DOTNET call :findSdk "%USERPROFILE%\.dotnet\dotnet.exe"
if not defined CG_DOTNET (
  echo Instale o SDK .NET 10 para executar o projeto a partir do codigo-fonte.
  pause
  popd
  exit /b 1
)

"%CG_DOTNET%" run --project "CG_N3-2\CG_N3.csproj" --configuration Release

:finish
set "CG_EXIT=%ERRORLEVEL%"
if not "%CG_EXIT%"=="0" pause
popd
exit /b %CG_EXIT%

:findSdk
if defined CG_DOTNET exit /b 0
if not exist "%~1" exit /b 0
"%~1" --list-sdks | findstr /b /l /c:"10." >nul
if not errorlevel 1 set "CG_DOTNET=%~1"
exit /b 0
