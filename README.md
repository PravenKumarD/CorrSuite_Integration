# CorrSuiteIntegration

Code for Corrugated suite integration platform

## Setup the local environment

Follow the steps given below to get the development environmen

* If you have Docker Desktop license, well and good.
* Otherwise please install WSL with ubuntu

  `wsl --install Ubuntu-22.04`
* Pull the source code into windows or WSL environment based on which one you are using
* From the workspace root run the following command

  Windows: `docker compose up -d`

  Wsl: `sudo docker compose up -d`

  To shutdown the environment, issue command `docker compose down`
* This should create the images locally and deploy on docker. Services started will include,

  * A Postgres DB
  * Integration Api
  * Data Scanner Service
  * Prometheus Service
  * Graphana Service

    Liquibase-update will be started, but will stop after completing it's task of upgrading the database if needed.
* Most of our code would be in Integration APi and Data Scanner service. So you can run them from Visual studio code also for development and debuging purpose.
* When run from VS code, it will use appsetting.json file, While running from docker environment, it will be using appsettings.prod.json file.
