#!/bin/bash

print_color() {
  local color_code=$1
  local back_color=$2
  shift
  shift
  echo ""
  echo -e "\e[${color_code};${back_color}m$@\e[0m"
  echo ""
}

BASE_DIR="./data"
GRAFANA_DIR="$BASE_DIR/grafana_data"

# Step 1: Create base directory if it doesn't exist
if [ ! -d "$BASE_DIR" ]; then
  echo "Creating $BASE_DIR"
  mkdir "$BASE_DIR"
else
  echo "$BASE_DIR already exists"
fi

# Step 2: Create Grafana data directory if it doesn't exist
if [ ! -d "$GRAFANA_DIR" ]; then
  echo "Creating $GRAFANA_DIR"
  mkdir "$GRAFANA_DIR"
else
  echo "$GRAFANA_DIR already exists"
fi

# Step 3: Check ownership and set if not already 472:472
CURRENT_OWNER=$(stat -c "%u:%g" "$GRAFANA_DIR")
if [ "$CURRENT_OWNER" != "472:472" ]; then
  echo "Changing ownership of $GRAFANA_DIR to 472:472"
  chown -R 472:472 "$GRAFANA_DIR"
else
  echo "Ownership of $GRAFANA_DIR is already 472:472"
fi

# Check prerequisites
if ! command -v docker &>/dev/null; then
  print_color 31 41 "Docker is not installed. Please install Docker and try again."
  exit 1
fi


# Start the application
print_color 31 43 "Starting the monitoring components..."
if ! docker compose --profile monitoring up -d; then
  print_color 31 41 "Failed to start the monitoring. Please check the logs."
  exit 1
fi

# Verify services
if docker compose ps | grep -q "Up"; then
  print_color 31 43 "Monitoring started successfully"
else
  print_color 31 41 "Some services failed to start. Please check the logs for details."
fi
