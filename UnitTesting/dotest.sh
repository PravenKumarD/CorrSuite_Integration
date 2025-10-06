# rm -rf TestResults
# rm -rf coveragereport
# dotnet test --logger "trx;LogFileName=results.trx" --settings ../coverage.runsettings
# reportgenerator -reports:"TestResults/*/coverage.cobertura.xml" -targetdir:"coveragereport" -reporttypes:"Html"
# open coveragereport/index.html


#!/bin/bash

# Remove directories and their contents
rm -rf CoverageReport
rm -r **/TestResults/*

# Create a new directory
mkdir -p CoverageReport

# Note: Add dotnet test <project name> for each new project whenever a unit testing project is created.
dotnet test ../CorrSuite.sln --settings ../coverage.runsettings /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:CoverletOutput=./CoverageReport /p:Exclude="[eFlowClient.*]*"

# Merge coverage reports
dotnet-coverage merge ./*/TestResults/*/* -o ./CoverageReport/merged-coverage.cobertura.xml -f cobertura

# Generate the coverage report
reportgenerator -reports:"CoverageReport/merged-coverage.cobertura.xml" -targetdir:"CoverageReport" -reporttypes:"Html"

# Open the coverage report in the default web browser (optional)
open CoverageReport/index.html
