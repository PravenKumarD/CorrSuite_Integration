FROM postgres:latest

COPY initdb.sql /docker-entrypoint-initdb.d/init_pg_stat_statements.sql
# Add a custom postgresql.conf if needed
COPY postgresql.conf /etc/postgresql/postgresql.conf

ENTRYPOINT ["docker-entrypoint.sh", "postgres", "-c", "config_file=/etc/postgresql/postgresql.conf"]