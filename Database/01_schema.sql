-- Лавка «Матье» — схема PostgreSQL (3НФ, связи, PK, SERIAL)
-- Выполнить под пользователем с правами CREATE: psql -U postgres -f 01_schema.sql
--
-- На пустой БД команды DROP ... IF EXISTS дают NOTICE «объект не существует» — это ожидаемо.
-- Ниже отключаем уровень NOTICE, чтобы не засорять консоль (не влияет на выполнение).

SET client_min_messages TO WARNING;

DROP TABLE IF EXISTS reviews CASCADE;
DROP TABLE IF EXISTS appointments CASCADE;
DROP TABLE IF EXISTS master_services CASCADE;
DROP TABLE IF EXISTS services CASCADE;
DROP TABLE IF EXISTS masters CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS collections CASCADE;

DROP TYPE IF EXISTS user_role CASCADE;

CREATE TYPE user_role AS ENUM (
    'Client',
    'Master',
    'Moderator',
    'Administrator'
);

CREATE TABLE collections (
    id          SERIAL PRIMARY KEY,
    name        VARCHAR(120) NOT NULL,
    description TEXT,
    created_at  TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE users (
    id             SERIAL PRIMARY KEY,
    email          VARCHAR(255) NOT NULL UNIQUE,
    password_hash  VARCHAR(128) NOT NULL,
    full_name      VARCHAR(200) NOT NULL,
    role           user_role NOT NULL DEFAULT 'Client',
    balance        NUMERIC(14, 2) NOT NULL DEFAULT 0,
    created_at     TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE masters (
    id                   SERIAL PRIMARY KEY,
    user_id              INT NOT NULL UNIQUE REFERENCES users (id) ON DELETE CASCADE,
    bio                  TEXT,
    qualification_level  INT NOT NULL DEFAULT 1 CHECK (qualification_level >= 1),
    created_at           TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE services (
    id                  SERIAL PRIMARY KEY,
    name                VARCHAR(200) NOT NULL,
    description         TEXT,
    collection_id       INT NOT NULL REFERENCES collections (id),
    price               NUMERIC(14, 2) NOT NULL CHECK (price >= 0),
    duration_minutes    INT NOT NULL DEFAULT 60 CHECK (duration_minutes > 0),
    is_holiday_related  BOOLEAN NOT NULL DEFAULT FALSE,
    is_cosplay_related  BOOLEAN NOT NULL DEFAULT FALSE,
    photo_file_name     VARCHAR(300),
    last_modified_at    TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE master_services (
    master_id  INT NOT NULL REFERENCES masters (id) ON DELETE CASCADE,
    service_id INT NOT NULL REFERENCES services (id) ON DELETE CASCADE,
    PRIMARY KEY (master_id, service_id)
);

CREATE TABLE appointments (
    id            SERIAL PRIMARY KEY,
    client_id     INT NOT NULL REFERENCES users (id),
    master_id     INT NOT NULL REFERENCES masters (id),
    service_id    INT NOT NULL REFERENCES services (id),
    scheduled_at  TIMESTAMPTZ NOT NULL,
    queue_number  INT,
    status        VARCHAR(40) NOT NULL DEFAULT 'Pending',
    created_at    TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE reviews (
    id          SERIAL PRIMARY KEY,
    author_id   INT NOT NULL REFERENCES users (id),
    master_id   INT REFERENCES masters (id) ON DELETE SET NULL,
    service_id  INT REFERENCES services (id) ON DELETE SET NULL,
    rating      INT NOT NULL CHECK (rating BETWEEN 1 AND 5),
    comment     TEXT,
    created_at  TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT reviews_target_chk CHECK (master_id IS NOT NULL OR service_id IS NOT NULL)
);

CREATE INDEX ix_services_collection ON services (collection_id);
CREATE INDEX ix_services_name ON services (LOWER(name));
CREATE INDEX ix_users_email ON users (LOWER(email));

CREATE OR REPLACE FUNCTION trg_services_touch()
RETURNS TRIGGER AS $$
BEGIN
    NEW.last_modified_at := NOW();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER services_last_modified
    BEFORE UPDATE ON services
    FOR EACH ROW
    EXECUTE PROCEDURE trg_services_touch();

SET client_min_messages TO NOTICE;
