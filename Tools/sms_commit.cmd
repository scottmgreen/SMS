@echo off
setlocal

set "REPO=C:\Projects\PDXSMS_V2"
set "BRANCH=Phase1.5-R3"

cd /d "%REPO%" || exit /b 1

git switch "%BRANCH%" || exit /b 1
git add -A || exit /b 1

git diff --cached --quiet
if not errorlevel 1 goto push

set /p "MSG=Commit message: "
if not defined MSG (
    echo Commit message is required.
    exit /b 1
)

git commit -m "%MSG%" || exit /b 1

:push
git push origin "%BRANCH%" || exit /b 1
git push pop "%BRANCH%" || exit /b 1

echo.
echo Local %BRANCH% synchronized with origin and pop.
git status
