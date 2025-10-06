ARG BALCKBOX_EXPORTER_VERSION=v0.27.0
FROM prom/blackbox-exporter:${BALCKBOX_EXPORTER_VERSION}
COPY config.yml /config/config.yml
CMD [ "--config.file=/config/config.yml" ]