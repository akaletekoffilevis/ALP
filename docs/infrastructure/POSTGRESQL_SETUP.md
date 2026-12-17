# Configuration PostgreSQL — ALP

## Image

`postgres:16` (Docker).

## Bases de données

10 bases créées par le script d'initialisation :
- alp_identity, alp_tenant, alp_project, alp_ingestion, alp_processing, alp_audit, alp_integrity, alp_policy, alp_query, alp_reporting.

## Configuration

```yaml
postgres:
  image: postgres:16
  environment:
    POSTGRES_USER: alp
    POSTGRES_PASSWORD: alp
    POSTGRES_DB: alp
  ports:
    - "5432:5432"
  volumes:
    - pgdata:/var/lib/postgresql/data
    - ./infrastructure/postgres/init:/docker-entrypoint-initdb.d:ro
```

## Healthcheck

```yaml
healthcheck:
  test: ["CMD-SHELL", "pg_isready -U alp -d alp"]
  interval: 10s
  timeout: 5s
  retries: 5
```

## Accès

- Host : localhost (dev) / postgres (Docker)
- Port : 5432
- User : alp
- Password : alp (dev uniquement)
