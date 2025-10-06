# Use Golang image to build cAdvisor from source (optional)
ARG CADVISOR_VERSION=v0.52.0
FROM gcr.io/cadvisor/cadvisor:${CADVISOR_VERSION}

# Optional: expose port
EXPOSE 8080

# Default command (already set in base image)
CMD ["/usr/bin/cadvisor"]