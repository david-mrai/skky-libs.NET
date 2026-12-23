@echo off
REM Code formatting script
REM Applies .editorconfig formatting rules

echo.
echo Formatting code...
echo.

msbuild skky.sln /t:Format /v:minimal

echo.
echo Code formatting complete!
echo.
