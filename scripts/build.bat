@echo off
REM Build script for skky-libs.NET
REM Usage: build.bat [Debug|Release]

setlocal enabledelayedexpansion

set Configuration=%1
if "%Configuration%"=="" set Configuration=Debug

echo Building skky-libs.NET Solution
echo Configuration: %Configuration%
echo.

REM Clean
echo Cleaning build artifacts...
msbuild skky.sln /t:Clean /p:Configuration=%Configuration% /p:Platform="Any CPU" /v:minimal

REM Restore
echo Restoring NuGet packages...
nuget restore skky.sln

REM Build
echo Building solution...
msbuild skky.sln /p:Configuration=%Configuration% /p:Platform="Any CPU" /v:minimal

if %ERRORLEVEL% EQU 0 (
    echo.
    echo Build completed successfully!
    echo.
) else (
    echo.
    echo Build FAILED!
    echo.
    exit /b 1
)
