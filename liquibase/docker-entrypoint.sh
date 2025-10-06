#!/bin/bash
# Check if the first argument is a Liquibase command
if [[ "$1" == "update" || "$1" == "rollback" || "$1" == "status" ]]; then
  # If it is a Liquibase command, run Liquibase with the provided arguments
  exec liquibase "$@"
else
  # If it is not a Liquibase command, run the provided command
  exec "$@"
fi