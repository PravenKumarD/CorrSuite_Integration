#!/bin/bash
set -e

# Function to check if a database exists
database_exists() {
  psql -U "$POSTGRES_USER" --dbname "$POSTGRES_DB" -lqt | cut -d \| -f 1 | grep -qw "$1"
}

# Function to check if a user exists
user_exists() {
  psql -U "$POSTGRES_USER" --dbname "$POSTGRES_DB" -tc "SELECT 1 FROM pg_roles WHERE rolname='$1'" | grep -q 1
}

# Create the database if it does not exist
# if ! database_exists "$KEYCLOAK_DB"; then
#   psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<-EOSQL
#     CREATE DATABASE "$KEYCLOAK_DB";
# EOSQL
# fi

# # Create the user if it does not exist
# if ! user_exists "$KEYCLOAK_DB_USERNAME"; then
#   psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<-EOSQL
#     CREATE USER "$KEYCLOAK_DB_USERNAME" WITH PASSWORD '$KEYCLOAK_DB_PASSWORD';
# EOSQL
# fi

# # Grant all privileges on the database to the user
# psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<-EOSQL
#   GRANT ALL PRIVILEGES ON DATABASE "$KEYCLOAK_DB" TO "$KEYCLOAK_DB_USERNAME";
# EOSQL

# # Grant privileges on the public schema in the new database
# psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$KEYCLOAK_DB" <<-EOSQL
#   GRANT ALL ON SCHEMA public TO "$KEYCLOAK_DB_USERNAME";
#   ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT ALL ON TABLES TO "$KEYCLOAK_DB_USERNAME";
# EOSQL