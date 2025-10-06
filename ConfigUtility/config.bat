@echo off

:: Check for administrator privileges
net session >nul 2>&1
if %errorlevel% neq 0 (
    echo This script must be run as Administrator.
    pause
    exit /b 1
)

set "CurrentDir=%~dp0"
for %%a in ("%CurrentDir%\..") do set "ParentDir=%%~fa"


echo "-------------------------------------------------------------------------------------------------------"
echo "Please make sure you have the URL to automator and the credentials ready. Hit Enter when you are ready."
echo "-------------------------------------------------------------------------------------------------------"
set /p UserInput=Hit enter when you are ready.


:eflow_prompt
set /p eFlowAutomator=Please enter eFlow Automator URL (e.g http://localhost:8081): 
if "%eFlowAutomator%"=="" (
    echo Input cannot be empty. Please try again.
    goto eflow_prompt
)
:eflow_user_prompt
set /p eFlowUser=Please enter eFlow User (e.g admin):
if "%eFlowUser%"=="" (
    echo Input cannot be empty. Please try again.
    goto eflow_user_prompt
)
:eflow_pass_prompt
set /p eFlowPass=Please enter eFlow Password:
if "%eFlowPass%"=="" (
    echo Input cannot be empty. Please try again.
    goto eflow_pass_prompt
)

echo "Configuring Automator Now"
ConfigUtility.exe automator "%eFlowAutomator%" "%eFlowUser%" "%eFlowPass%"
echo "-----------------------------------------------------------------------------------------------"
echo "Automator setup completed successfully."
pause
