@echo off
setlocal DisableDelayedExpansion
rem Start a new run. Example: train-seeker.bat --run-id=seeker-01 --seed=42
rem In Unity, open SeekerNavigation and press Play when prompted.
pushd "%~dp0" || exit /b 1
if not exist "venv\Scripts\python.exe" (
    echo ERROR: Project Python not found: venv\Scripts\python.exe 1>&2
    popd
    exit /b 1
)
"venv\Scripts\python.exe" -m mlagents.trainers.learn "config\HaS_config.yaml" --run-id=firstRun %*
set "rc=%errorlevel%"
popd
exit /b %rc%
