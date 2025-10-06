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


echo "-----------------------------------------------------------------------------------------------"
echo "Please setup a sql server for User Defined Fields and workflows and keep the credentials ready."
echo "-----------------------------------------------------------------------------------------------"
set /p UserInput=Hit enter when you are ready.

:prompt
set /p ConnString=Please enter Connection string (cannot be empty): 
if "%ConnString%"=="" (
    echo Input cannot be empty. Please try again.
    goto prompt
)
echo You entered: %ConnString%

:port_prompt
set /p HttpPort=Please enter Http Port (e.g 5020): 
if "%HttpPort%"=="" (
    echo Input cannot be empty. Please try again.
    goto port_prompt
)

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

echo You entered: %ConnString% and %HttpPort%
echo "Configuring Database Now"
ConfigUtility.exe dbconfig "%ConnString%" "%HttpPort%"
echo "Configuring Automator Now"
ConfigUtility.exe automator "%eFlowAutomator%" "%eFlowUser%" "%eFlowPass%"
echo "-----------------------------------------------------------------------------------------------"

:: Check exit code
if %ERRORLEVEL% neq 0 (
  echo config utility failed with exit code %ERRORLEVEL%.
  exit /b %ERRORLEVEL%
) else (
  echo Config utility completed successfully. Creating windows service now.
  echo "Executable path is %ParentDir%\datascanner\DataScanner.exe"
  sc create CorrDataScannerService binPath= "%ParentDir%\datascanner\DataScanner.exe" DisplayName= "Corr Data Scanner Service" start= auto
  sc description CorrDataScannerService "Corr Data Scanner Service for processing the data"

  sc create CorrDataAppConfigService binPath= "%ParentDir%\appconfig\appconfig.exe" DisplayName= "Corr Data App Config Service" start= auto
  sc description CorrDataAppConfigService "Corr Data Application Config Service"

  sc create CorrDataAPIService binPath= "%ParentDir%\api\api.exe" DisplayName= "Corr Data API Service" start= auto
  sc description CorrDataAPIService "Corr Data API Service"
)
pause
