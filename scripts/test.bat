@echo off
REM Test script for skky-libs.NET
REM Runs all unit tests

setlocal enabledelayedexpansion

echo.
echo Running skky-libs.NET Tests
echo.

REM Build tests
echo Building test projects...
msbuild skky.sln /restore /p:Configuration=Debug /p:Platform="Any CPU" /v:minimal

if %ERRORLEVEL% NEQ 0 (
    echo Test build FAILED!
    exit /b 1
)

REM Run tests
echo Running tests...
dotnet test skky-libs.Tests\skky-libs.Tests.csproj --no-build --configuration Debug

if %ERRORLEVEL% EQU 0 (
    echo.
    echo All tests passed!
    echo.
) else (
    echo.
    echo Tests FAILED!
    echo.
    exit /b 1
)
