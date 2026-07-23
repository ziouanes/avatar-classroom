@echo off
REM ============================================================
REM  Lance l'application via la DLL (contourne le blocage
REM  Kaspersky sur g2soir2026.exe). Double-clique ce fichier
REM  ou lance-le depuis un terminal dans ce dossier.
REM ============================================================
cd /d "%~dp0"
set ASPNETCORE_ENVIRONMENT=Development
set ASPNETCORE_URLS=http://localhost:5291

echo.
echo   App demarree -^> ouvre http://localhost:5291
echo   Swagger      -^> http://localhost:5291/swagger
echo   (Ctrl+C pour arreter)
echo.

dotnet "bin\Debug\net8.0\g2soir2026.dll"
pause
