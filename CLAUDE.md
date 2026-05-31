# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project overview

ExcelDB is a FastAPI + PostgreSQL backend that will power an Excel add-in. The `excel-addin/` directory is a placeholder — that component does not exist yet. The backend is the active area of development.

## Commands

All services run via Docker Compose. The compose file is at `deployment/docker-compose.yml` and requires two env files at the repo root:

```bash
make up       # build and start db + api in detached mode
make down     # stop and remove containers
make logs     # tail all service logs
make ps       # show running containers
```

The API is available at `http://localhost:8000`. The database is exposed on host port `5433` (not the standard 5432).

**Secrets setup**: Copy `secrets.env.example` to `secrets.env` and set `POSTGRES_PASSWORD` before first run. `secrets.env` is gitignored; `config.env` is committed and holds non-secret vars.

## Architecture

```
deployment/docker-compose.yml
  ├── db  (postgres:16-alpine)
  │     └── database/init/*.sql  — run once on first volume creation
  └── api  (backend/Dockerfile → python:3.12-slim)
        └── backend/app/
              ├── main.py    — FastAPI app, all routes
              ├── db.py      — psycopg2 SimpleConnectionPool (size 1–10)
              └── config.py  — pydantic-settings; reads POSTGRES_* env vars
```

Config is read from environment variables by `pydantic-settings`. Inside the compose network the API connects to `db:5432`; locally (for scripts or tests) use `localhost:5433`.

## Database schema

Schema is initialised from `database/init/001_init.sql`. Postgres runs these scripts only when the data volume is first created — to apply changes during development you must either tear down the volume (`docker compose down -v`) or run SQL manually.

Current tables: `key_figures (id UUID PK, name TEXT UNIQUE NOT NULL, created_at TIMESTAMPTZ)`.

`backend/migrations/` exists as a placeholder for a future migration tool; nothing is wired up yet.

## Testing

`backend/tests/` exists as a placeholder; no tests exist yet.
