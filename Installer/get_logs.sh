#!/bin/bash
 
# List of container IDs/names
CONTAINERS=(
  "corr-intg-web"
  "corr-intg-db"
  "corr-intg-grafana"
  "corr-intg-appconfi"
  "corr-intg-api"
  "corr-intg-datascanner"
  "corr-intg-dbmgr"
)
 
# Current timestamp in YYYYMMDDHHMMSS format
TIMESTAMP=$(date +"%Y%m%d%H%M%S")
 
# Loop through containers and save logs
for CONTAINER in "${CONTAINERS[@]}"; do
  FILENAME="${TIMESTAMP}-${CONTAINER}.txt"
  docker logs "$CONTAINER" &> "$FILENAME"
  echo "Logs for $CONTAINER saved to $FILENAME"
done