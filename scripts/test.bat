@echo off
REM Test script for skky-libs.NET
REM Runs all unit tests

setlocal enabledelayedexpansion

echo.
echo Running skky-libs.NET Tests
echo.

REM Build tests
echo Building test projects...
msbuild skky-libs.Tests\skky-libs.Tests.csproj /p:Configuration=Debug /p:Platform="Any CPU" /v:minimal

if %ERRORLEVEL% NEQ 0 (
    echo Test build FAILED!
    exit /b 1
)

REM Run tests
echo Running tests...
if exist "packages\xunit.runner.console*" (
    for /f "delims=" %%a in ('dir /b packages\xunit.runner.console*') do (
        set xunitPath=packages\%%a\tools\net472\xunit.console.exe
        if exist "!xunitPath!" (
            "!xunitPath!" skky-libs.Tests\bin\Debug\skky-libs.Tests.dll
            goto done
        )
    )
)

echo xUnit test runner not found!
exit /b 1

:done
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
