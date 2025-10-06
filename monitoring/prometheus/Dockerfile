# Use the official Prometheus image as the base image
FROM prom/prometheus:latest

# Set the working directory
WORKDIR /etc/prometheus

# Copy the configuration file into the container
COPY prometheus.yml /etc/prometheus/prometheus.yml

# Expose the Prometheus port
EXPOSE 9090

# Add a health check to ensure the Prometheus service is running
HEALTHCHECK --interval=30s --timeout=10s --retries=3 \
  CMD wget --spider http://localhost:9090/metrics || exit 1

# Run Prometheus as a non-root user for security
USER nobody

# Specify the command to start Prometheus
CMD ["--config.file=/etc/prometheus/prometheus.yml"]
