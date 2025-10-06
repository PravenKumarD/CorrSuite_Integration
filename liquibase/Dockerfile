# Start with the latest version of the Liquibase Docker image
FROM liquibase/liquibase:latest

# Copy all files in the current directory to the container
COPY ./liquibase ./

# Copy the docker-entrypoint.sh file to the /liquibase/ directory in the container and change ownership to the liquibase user
COPY --chown=liquibase:liquibase docker-entrypoint.sh /liquibase/

# Copy the liquibase.docker.properties file to the /liquibase/ directory in the container and change ownership to the liquibase user
COPY --chown=liquibase:liquibase liquibase.docker.properties /liquibase/

# Make the docker-entrypoint.sh file executable
RUN chmod +x /liquibase/docker-entrypoint.sh

# Set the entrypoint command to run the docker-entrypoint.sh file
ENTRYPOINT ["/liquibase/docker-entrypoint.sh"]
