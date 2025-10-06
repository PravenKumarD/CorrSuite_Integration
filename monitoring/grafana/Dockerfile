# Use the official Grafana image as the base image
FROM grafana/grafana:latest

# Set the working directory to Grafana's provisioning folder
WORKDIR /etc/grafana

# Copy provisioning files for datasources and dashboards
COPY ./provisioning/datasources /etc/grafana/provisioning/datasources
COPY ./provisioning/dashboards /etc/grafana/provisioning/dashboards

# Expose Grafana port
EXPOSE 3000

# Health check to ensure Grafana is running and reachable
HEALTHCHECK --interval=30s --timeout=10s --retries=3 \
  CMD curl --fail http://localhost:3000/api/health || exit 1

# Run Grafana as a non-root user for security
# Commenting temporarily. It is having permission issues on Ubuntu
# USER grafana

# Start the Grafana server
CMD ["/run.sh"]
