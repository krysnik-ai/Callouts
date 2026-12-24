@echo off
rem Builds Eplan.EplAddIn.CalloutsT.dll with the C# compiler that ships with Windows.
rem Usage: build.bat [path to the EPLAN Platform Bin folder] [public key .snk, only for API Runtime]
setlocal

set "HERE=%~dp0"
set "OUT=%HERE%Eplan.EplAddIn.CalloutsT.dll"
set "LOG=%HERE%build.log"
set "BIN=%~1"
set "KEY=%~2"
set "PF=%ProgramFiles%"
if defined ProgramW6432 set "PF=%ProgramW6432%"

if not exist "%HERE%AddIn.cs" goto nosrc
if not exist "%HERE%Properties\AssemblyInfo.cs" goto nosrc

if not defined BIN call :find 2026
if not defined BIN call :find 2025
if not defined BIN set /p "BIN=EPLAN not found. Paste the full path to its Bin folder: "
if not defined BIN goto nobin
set "BIN=%BIN:"=%"
if not exist "%BIN%\Eplan.EplApi.AFu.dll" goto nobin

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" goto nocsc

set "REFS="
for %%A in (AFu Baseu DataModelu EServicesu Guiu HEServicesu MasterDatau Starteru Systemu) do if exist "%BIN%\Eplan.EplApi.%%A.dll" call :ref %%A

set "SIGN="
if not defined KEY goto compile
if not exist "%KEY%" goto nokey
set SIGN=/delaysign+ /keyfile:"%KEY%" /define:EPLAN_SIGNED

:compile
echo EPLAN: %BIN%
if exist "%OUT%" del /q "%OUT%" >nul 2>&1
if exist "%OUT%" goto locked

"%CSC%" /nologo /utf8output /target:library /platform:x64 /codepage:65001 /optimize+ /debug:pdbonly ^
  %REFS% ^
  /r:System.dll /r:System.Core.dll /r:System.Configuration.dll /r:System.Web.Extensions.dll ^
  /r:System.Windows.Forms.dll /r:System.Drawing.dll %SIGN% ^
  /out:"%OUT%" ^
  "%HERE%*.cs" ^
  "%HERE%Properties\*.cs" > "%LOG%" 2>&1
if errorlevel 1 goto failed
if not exist "%OUT%" goto failed

echo.
echo OK: %OUT%
if defined KEY echo The DLL is delay-signed. Sign it in the EPLAN EADN Signing service before loading.
echo Version: 1.1.0.0
echo.
echo EPLAN keeps starting the DLL from the folder it was loaded from before.
echo 1. File ^> Extras ^> Interfaces ^> API ^> Manage: select the old add-in, press Unload
echo 2. Restart EPLAN
echo 3. Open the same window, press Load and choose the DLL shown above
goto end

:nosrc
echo ERROR: source files not found next to build.bat.
echo Extract the whole ZIP archive to a folder and run build.bat from there.
goto end

:nobin
echo ERROR: Eplan.EplApi.AFu.dll not found in "%BIN%"
goto end

:nocsc
echo ERROR: C# compiler not found: %CSC%
goto end

:nokey
echo ERROR: key file not found: %KEY%
goto end

:locked
echo ERROR: cannot overwrite %OUT%
echo Close EPLAN, then run build.bat again.
goto end

:failed
chcp 65001 >nul
if exist "%LOG%" type "%LOG%"
echo.
echo BUILD FAILED. Please send the file build.log

:end
echo.
pause
exit /b

rem Looks for EPLAN of the given year in every folder of Program Files.
:find
for /f "delims=" %%R in ('dir /b /ad "%PF%" 2^>nul') do call :look "%PF%\%%R\Platform" %1
for /f "delims=" %%R in ('dir /b /ad "%PF%" 2^>nul') do call :look "%PF%\%%R\EPLAN\Platform" %1
exit /b

rem Looks for <folder>\<year>*\Bin and keeps the last (newest) one found.
:look
if not exist "%~1\" exit /b
for /f "delims=" %%D in ('dir /b /ad /on "%~1\%2*" 2^>nul') do if exist "%~1\%%D\Bin\Eplan.EplApi.AFu.dll" set "BIN=%~1\%%D\Bin"
exit /b

:ref
set REFS=%REFS% /r:"%BIN%\Eplan.EplApi.%1.dll"
exit /b
