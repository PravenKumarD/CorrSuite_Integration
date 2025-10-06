CREATE SEQUENCE IF NOT EXISTS acknoledgement_message_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;

CREATE SEQUENCE IF NOT EXISTS app_config_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;

CREATE SEQUENCE IF NOT EXISTS event_listener_config_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;

CREATE SEQUENCE IF NOT EXISTS event_listener_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;

CREATE SEQUENCE IF NOT EXISTS event_listener_query_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;

CREATE SEQUENCE IF NOT EXISTS event_listener_status_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;

CREATE SEQUENCE IF NOT EXISTS event_targets_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;
CREATE SEQUENCE IF NOT EXISTS import_event_handler_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;

CREATE SEQUENCE IF NOT EXISTS import_event_handler_status_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;

CREATE SEQUENCE IF NOT EXISTS import_integration_message_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;

CREATE SEQUENCE IF NOT EXISTS import_event_listener_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;

CREATE SEQUENCE IF NOT EXISTS integration_message_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;

CREATE SEQUENCE IF NOT EXISTS reload_listener_event_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;

CREATE SEQUENCE IF NOT EXISTS topic_map_id_seq
    INCREMENT 1
    START 1
    MINVALUE 1
    MAXVALUE 2147483647
    CACHE 1;

CREATE TABLE IF NOT EXISTS event_listener
(
    id integer NOT NULL DEFAULT nextval('event_listener_id_seq'::regclass),
    event_name character varying(50) COLLATE pg_catalog."default" NOT NULL DEFAULT 'none'::character varying,
    entity_name character varying(50) COLLATE pg_catalog."default" NOT NULL,
    destination character varying(20) COLLATE pg_catalog."default" NOT NULL,
    description character varying(100) COLLATE pg_catalog."default",
    frequency character varying(100) COLLATE pg_catalog."default" NOT NULL,
    batch_size integer NOT NULL DEFAULT 10,
    lastscantime bigint NOT NULL DEFAULT 0,
    status smallint NOT NULL DEFAULT 0,
    is_active boolean NOT NULL DEFAULT true,
    cdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    mdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    groupname character varying(20) COLLATE pg_catalog."default" NOT NULL DEFAULT 'none'::character varying,
    sequence integer NOT NULL DEFAULT 1,
    run_status integer NOT NULL DEFAULT 0,
    nap_time integer NOT NULL DEFAULT 0,
    bulksync boolean NOT NULL DEFAULT false,
    tag character varying(20) COLLATE pg_catalog."default" DEFAULT 'InitialSeed'::character varying,
    color character varying(20) COLLATE pg_catalog."default" DEFAULT '#00DD00'::character varying,
    CONSTRAINT event_listener_pkey PRIMARY KEY (id),
    CONSTRAINT unique_event_entity_destination_1 UNIQUE (event_name, entity_name, destination, tag)
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS event_listener
    OWNER to corrintgdbuser;

CREATE TABLE IF NOT EXISTS event_listener_config
(
    id integer NOT NULL DEFAULT nextval('event_listener_config_id_seq'::regclass),
    event_listener_id integer NOT NULL,
    event_type character varying(50) COLLATE pg_catalog."default" NOT NULL,
    data text COLLATE pg_catalog."default" NOT NULL,
    api_url character varying(200) COLLATE pg_catalog."default",
    api_key character varying(200) COLLATE pg_catalog."default",
    api_secret character varying(200) COLLATE pg_catalog."default",
    other_attributes text COLLATE pg_catalog."default",
    cdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    mdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT event_listener_config_pkey PRIMARY KEY (id),
    CONSTRAINT event_listener_id_fk FOREIGN KEY (event_listener_id)
        REFERENCES event_listener (id) MATCH SIMPLE
        ON UPDATE NO ACTION
        ON DELETE NO ACTION
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS event_listener_config
    OWNER to corrintgdbuser;

CREATE TABLE IF NOT EXISTS event_listener_query
(
    id integer NOT NULL DEFAULT nextval('event_listener_query_id_seq'::regclass),
    event_listener_id integer NOT NULL,
    name character varying(50) COLLATE pg_catalog."default" NOT NULL,
    query text COLLATE pg_catalog."default",
    description character varying(50) COLLATE pg_catalog."default",
    cdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    mdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT event_listener_query_pkey PRIMARY KEY (id),
    CONSTRAINT event_listener_id_fk FOREIGN KEY (event_listener_id)
        REFERENCES event_listener (id) MATCH SIMPLE
        ON UPDATE NO ACTION
        ON DELETE NO ACTION
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS event_listener_query
    OWNER to corrintgdbuser;

CREATE TABLE IF NOT EXISTS event_targets
(
    id integer NOT NULL DEFAULT nextval('event_targets_id_seq'::regclass),
    event_listener_id integer NOT NULL,
    destination character varying(50) COLLATE pg_catalog."default" NOT NULL,
    type character varying(50) COLLATE pg_catalog."default" NOT NULL,
    format character varying(50) COLLATE pg_catalog."default" NOT NULL,
    eventclass character varying(50) COLLATE pg_catalog."default",
    is_active boolean NOT NULL DEFAULT true,
    attributes text COLLATE pg_catalog."default",
    cdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    mdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT event_targets_pkey PRIMARY KEY (id),
    CONSTRAINT event_listener_id_fk FOREIGN KEY (event_listener_id)
        REFERENCES event_listener (id) MATCH SIMPLE
        ON UPDATE NO ACTION
        ON DELETE NO ACTION
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS event_targets
    OWNER to corrintgdbuser;

CREATE TABLE IF NOT EXISTS import_event_listener
(
    id integer NOT NULL DEFAULT nextval('import_event_listener_id_seq'::regclass),
    name character varying(50) COLLATE pg_catalog."default" NOT NULL,
    description character varying(100) COLLATE pg_catalog."default",
    topic_name character varying(50) COLLATE pg_catalog."default" NOT NULL,
    is_acknowledgement boolean NOT NULL DEFAULT false,
    is_active boolean NOT NULL DEFAULT true,
    tag character varying(20) COLLATE pg_catalog."default" DEFAULT 'InitialSeed'::character varying,
    color character varying(20) COLLATE pg_catalog."default" DEFAULT '#00DD00'::character varying,
    cdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    mdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT import_event_listener_pkey PRIMARY KEY (id)
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS import_event_listener
    OWNER to corrintgdbuser;

CREATE TABLE IF NOT EXISTS import_event_handler
(
    id integer NOT NULL DEFAULT nextval('import_event_handler_id_seq'::regclass),
    event_name character varying(50) COLLATE pg_catalog."default" NOT NULL DEFAULT 'none'::character varying,
    entity_name character varying(50) COLLATE pg_catalog."default" NOT NULL,
    source character varying(40) COLLATE pg_catalog."default" NOT NULL,
    description character varying(100) COLLATE pg_catalog."default",
    topic_name character varying(50) COLLATE pg_catalog."default" NOT NULL,
    cdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    mdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    import_event_listener_id integer NOT NULL,
    CONSTRAINT import_event_handler_pkey PRIMARY KEY (id),
    CONSTRAINT import_event_handler_import_event_listener_id_fkey FOREIGN KEY (import_event_listener_id)
        REFERENCES import_event_listener (id) MATCH SIMPLE
        ON UPDATE NO ACTION
        ON DELETE CASCADE
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS import_event_handler
    OWNER to corrintgdbuser;


CREATE TABLE IF NOT EXISTS import_event_handler_status
(
    id integer NOT NULL DEFAULT nextval('import_event_handler_status_id_seq'::regclass),
    import_event_handler_id integer NOT NULL,
    status smallint NOT NULL DEFAULT 0,
    records_processed bigint NOT NULL DEFAULT 0,
    last_msg_received bigint NOT NULL DEFAULT 0,
    error character varying(500) COLLATE pg_catalog."default",
    cdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT import_event_handler_status_pkey PRIMARY KEY (id),
    CONSTRAINT import_event_handler_status_import_event_handler_id_fkey FOREIGN KEY (import_event_handler_id)
        REFERENCES import_event_handler (id) MATCH SIMPLE
        ON UPDATE NO ACTION
        ON DELETE CASCADE
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS import_event_handler_status
    OWNER to corrintgdbuser;

CREATE TABLE IF NOT EXISTS acknoledgement_message
(
    id integer NOT NULL DEFAULT nextval('acknoledgement_message_id_seq'::regclass),
    payload text COLLATE pg_catalog."default",
    source character varying(255) COLLATE pg_catalog."default",
    attributes text COLLATE pg_catalog."default",
    destination character varying(100) COLLATE pg_catalog."default",
    status integer NOT NULL DEFAULT 0,
    msg_type integer NOT NULL DEFAULT 0,
    retry_count integer NOT NULL DEFAULT 0,
    error text COLLATE pg_catalog."default",
    correlationid character varying(60) COLLATE pg_catalog."default",
    bodid character varying(60) COLLATE pg_catalog."default",
    cdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    mdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    import_event_handler_id integer NOT NULL,
    acknowledgestatus integer NOT NULL DEFAULT 0,
    acknowledgeerrormsg text COLLATE pg_catalog."default",
    CONSTRAINT acknoledgement_message_pkey PRIMARY KEY (id),
    CONSTRAINT import_event_handler_id_fk FOREIGN KEY (import_event_handler_id)
        REFERENCES import_event_handler (id) MATCH SIMPLE
        ON UPDATE NO ACTION
        ON DELETE NO ACTION
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS acknoledgement_message
    OWNER to corrintgdbuser;

CREATE TABLE IF NOT EXISTS app_config
(
    id integer NOT NULL DEFAULT nextval('app_config_id_seq'::regclass),
    key character varying(100) COLLATE pg_catalog."default" NOT NULL,
    value text COLLATE pg_catalog."default" NOT NULL,
    secret boolean DEFAULT false,
    "order" integer NOT NULL DEFAULT 1,
    cdate timestamp without time zone NOT NULL DEFAULT now(),
    mdate timestamp without time zone,
    created_by character varying(50) COLLATE pg_catalog."default",
    modified_by character varying(50) COLLATE pg_catalog."default",
    CONSTRAINT app_config_pkey PRIMARY KEY (id)
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS app_config
    OWNER to corrintgdbuser;
-- Index: idx_key

-- DROP INDEX IF EXISTS idx_key;

CREATE UNIQUE INDEX IF NOT EXISTS idx_key
    ON app_config USING btree
    (key COLLATE pg_catalog."default" ASC NULLS LAST)
    TABLESPACE pg_default;

CREATE TABLE IF NOT EXISTS databasechangelog
(
    id character varying(255) COLLATE pg_catalog."default" NOT NULL,
    author character varying(255) COLLATE pg_catalog."default" NOT NULL,
    filename character varying(255) COLLATE pg_catalog."default" NOT NULL,
    dateexecuted timestamp without time zone NOT NULL,
    orderexecuted integer NOT NULL,
    exectype character varying(10) COLLATE pg_catalog."default" NOT NULL,
    md5sum character varying(35) COLLATE pg_catalog."default",
    description character varying(255) COLLATE pg_catalog."default",
    comments character varying(255) COLLATE pg_catalog."default",
    tag character varying(255) COLLATE pg_catalog."default",
    liquibase character varying(20) COLLATE pg_catalog."default",
    contexts character varying(255) COLLATE pg_catalog."default",
    labels character varying(255) COLLATE pg_catalog."default",
    deployment_id character varying(10) COLLATE pg_catalog."default"
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS databasechangelog
    OWNER to corrintgdbuser;

CREATE TABLE IF NOT EXISTS databasechangeloglock
(
    id integer NOT NULL,
    locked boolean NOT NULL,
    lockgranted timestamp without time zone,
    lockedby character varying(255) COLLATE pg_catalog."default",
    CONSTRAINT databasechangeloglock_pkey PRIMARY KEY (id)
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS databasechangeloglock
    OWNER to corrintgdbuser;



CREATE TABLE IF NOT EXISTS event_listener_status
(
    id integer NOT NULL DEFAULT nextval('event_listener_status_id_seq'::regclass),
    event_listener_id integer NOT NULL,
    lastscantime bigint NOT NULL DEFAULT 0,
    count integer NOT NULL DEFAULT 0,
    pointer integer NOT NULL DEFAULT 0,
    cdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    status integer NOT NULL DEFAULT 0,
    retry integer NOT NULL DEFAULT 0,
    error text COLLATE pg_catalog."default",
    lastreadindex integer NOT NULL DEFAULT 0,
    CONSTRAINT event_listener_status_pkey PRIMARY KEY (id),
    CONSTRAINT event_listener_id_fk FOREIGN KEY (event_listener_id)
        REFERENCES event_listener (id) MATCH SIMPLE
        ON UPDATE NO ACTION
        ON DELETE NO ACTION
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS event_listener_status
    OWNER to corrintgdbuser;


CREATE TABLE IF NOT EXISTS import_integration_message
(
    id integer NOT NULL DEFAULT nextval('import_integration_message_id_seq'::regclass),
    import_event_handler_id integer NOT NULL,
    payload text COLLATE pg_catalog."default",
    source_attributes text COLLATE pg_catalog."default",
    source character varying(255) COLLATE pg_catalog."default",
    status integer NOT NULL DEFAULT 0,
    msg_type integer NOT NULL DEFAULT 0,
    retry_count integer NOT NULL DEFAULT 0,
    error text COLLATE pg_catalog."default",
    correlationid character varying(60) COLLATE pg_catalog."default",
    bodid character varying(60) COLLATE pg_catalog."default",
    cdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    mdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ack_data text COLLATE pg_catalog."default",
    CONSTRAINT import_integration_message_pkey PRIMARY KEY (id),
    CONSTRAINT import_event_handler_id_fk FOREIGN KEY (import_event_handler_id)
        REFERENCES import_event_handler (id) MATCH SIMPLE
        ON UPDATE NO ACTION
        ON DELETE NO ACTION
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS import_integration_message
    OWNER to corrintgdbuser;

CREATE TABLE IF NOT EXISTS integration_message
(
    id integer NOT NULL DEFAULT nextval('integration_message_id_seq'::regclass),
    event_listener_id integer NOT NULL,
    payload text COLLATE pg_catalog."default",
    destination character varying(100) COLLATE pg_catalog."default",
    destination_attributes text COLLATE pg_catalog."default",
    source character varying(255) COLLATE pg_catalog."default",
    status integer NOT NULL DEFAULT 0,
    msg_type integer NOT NULL DEFAULT 0,
    retry_count integer NOT NULL DEFAULT 0,
    error text COLLATE pg_catalog."default",
    correlationid character varying(60) COLLATE pg_catalog."default",
    bodid character varying(60) COLLATE pg_catalog."default",
    cdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    mdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT integration_message_pkey PRIMARY KEY (id),
    CONSTRAINT event_listener_id_fk FOREIGN KEY (event_listener_id)
        REFERENCES event_listener (id) MATCH SIMPLE
        ON UPDATE NO ACTION
        ON DELETE NO ACTION
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS integration_message
    OWNER to corrintgdbuser;

CREATE TABLE IF NOT EXISTS reload_listener_event
(
    id integer NOT NULL DEFAULT nextval('reload_listener_event_id_seq'::regclass),
    event_name character varying(50) COLLATE pg_catalog."default" NOT NULL,
    entity_name character varying(50) COLLATE pg_catalog."default" NOT NULL,
    changed_entity character varying(50) COLLATE pg_catalog."default" NOT NULL,
    prevvalues text COLLATE pg_catalog."default",
    created_by character varying(50) COLLATE pg_catalog."default",
    cdate timestamp without time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT reload_listener_event_pkey PRIMARY KEY (id)
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS reload_listener_event
    OWNER to corrintgdbuser;

CREATE TABLE IF NOT EXISTS topic_map
(
    id integer NOT NULL DEFAULT nextval('topic_map_id_seq'::regclass),
    plant_id character varying(50) COLLATE pg_catalog."default" NOT NULL,
    topic_name character varying(100) COLLATE pg_catalog."default" NOT NULL,
    cdate timestamp without time zone NOT NULL DEFAULT now(),
    mdate timestamp without time zone,
    created_by character varying(50) COLLATE pg_catalog."default",
    modified_by character varying(50) COLLATE pg_catalog."default",
    CONSTRAINT topic_map_pkey PRIMARY KEY (id),
    CONSTRAINT unique_topi_plant_map UNIQUE (plant_id, topic_name)
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS topic_map
    OWNER to corrintgdbuser;

ALTER SEQUENCE acknoledgement_message_id_seq
    OWNED BY acknoledgement_message.id;

ALTER SEQUENCE acknoledgement_message_id_seq
    OWNER TO corrintgdbuser;

ALTER SEQUENCE app_config_id_seq
    OWNED BY app_config.id;

ALTER SEQUENCE app_config_id_seq
    OWNER TO corrintgdbuser;

ALTER SEQUENCE event_listener_config_id_seq
    OWNED BY event_listener_config.id;

ALTER SEQUENCE event_listener_config_id_seq
    OWNER TO corrintgdbuser;

ALTER SEQUENCE event_listener_id_seq
    OWNED BY event_listener.id;

ALTER SEQUENCE event_listener_id_seq
    OWNER TO corrintgdbuser;

ALTER SEQUENCE event_listener_query_id_seq
    OWNED BY event_listener_query.id;

ALTER SEQUENCE event_listener_query_id_seq
    OWNER TO corrintgdbuser;

ALTER SEQUENCE event_listener_status_id_seq
    OWNED BY event_listener_status.id;

ALTER SEQUENCE event_listener_status_id_seq
    OWNER TO corrintgdbuser;

ALTER SEQUENCE event_targets_id_seq
    OWNED BY event_targets.id;

ALTER SEQUENCE event_targets_id_seq
    OWNER TO corrintgdbuser;

ALTER SEQUENCE import_event_handler_id_seq
    OWNED BY import_event_handler.id;

ALTER SEQUENCE import_event_handler_id_seq
    OWNER TO corrintgdbuser;

ALTER SEQUENCE import_event_handler_status_id_seq
    OWNED BY import_event_handler_status.id;

ALTER SEQUENCE import_event_handler_status_id_seq
    OWNER TO corrintgdbuser;

ALTER SEQUENCE import_event_listener_id_seq
    OWNED BY import_event_listener.id;

ALTER SEQUENCE import_event_listener_id_seq
    OWNER TO corrintgdbuser;

ALTER SEQUENCE import_integration_message_id_seq
    OWNED BY import_integration_message.id;

ALTER SEQUENCE import_integration_message_id_seq
    OWNER TO corrintgdbuser;

ALTER SEQUENCE integration_message_id_seq
    OWNED BY integration_message.id;

ALTER SEQUENCE integration_message_id_seq
    OWNER TO corrintgdbuser;

ALTER SEQUENCE reload_listener_event_id_seq
    OWNED BY reload_listener_event.id;

ALTER SEQUENCE reload_listener_event_id_seq
    OWNER TO corrintgdbuser;

ALTER SEQUENCE topic_map_id_seq
    OWNED BY topic_map.id;

ALTER SEQUENCE topic_map_id_seq
    OWNER TO corrintgdbuser;

CREATE TABLE IF NOT EXISTS app_version (
    id SERIAL PRIMARY KEY,
    module VARCHAR(255) NOT NULL,
    version VARCHAR(255) NOT NULL,
    major INT NOT NULL,
    minor INT NOT NULL,
    patch INT NOT NULL,
    active BOOLEAN NOT NULL,
    cdate TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT unique_module_version UNIQUE (module, version)
);
