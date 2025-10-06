rmdir /s /q CoverageReport
for /d %%x in (*) do (
    rmdir /s /q "%%x\TestResults"
) 
mkdir CoverageReport

@REM we have to add dotnet test <<project name>> for each new project whenever a unit tesing project created.
dotnet test ../CorrSuite.sln --settings ../coverage.runsettings /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:CoverletOutput=./CoverageReport

dotnet-coverage merge ./*/TestResults/*/* -o ./CoverageReport/merged-coverage.cobertura.xml -f cobertura

reportgenerator -reports:"CoverageReport/merged-coverage.cobertura.xml" -targetdir:"CoverageReport" -reporttypes:"Html"
CoverageReport\index.html
