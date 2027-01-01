@echo off
setlocal DisableDelayedExpansion
rem Resume an existing run. Example: resume-seeker.bat --run-id=seeker-01
call "%~dp0train-seeker.bat" --resume %*
exit /b %errorlevel%
