# Docker Compose — ALP

## Services

| Service | Image | Port | Healthcheck |
|---|---|---|---|
| postgres | postgres:16 | 5432 | pg_isready |
| rabbitmq | rabbitmq:3-management | 5672/15672 | rabbitmq-diagnostics |
| identity-service | build | 5101 | curl /health |
| tenant-service | build | 5102 | curl /health |
| api-gateway | build | 5000 | curl /health |
| ingestion-service | build | 5103 | curl /health |
| policy-service | build | 5104 | curl /health |
| processing-service | build | 5105 | curl /health |
| storage-service | build | 5106 | curl /health |
| integrity-service | build | 5107 | curl /health |
| query-service | build | 5108 | curl /health |
| reporting-service | build | 5109 | curl /health |

## Volumes

- `pgdata` : données PostgreSQL.
- `rabbitdata` : données RabbitMQ.

## Init scripts

- `infrastructure/postgres/init/01-create-databases.sql` : crée les 10 bases.
- `infrastructure/rabbitmq/definitions/definitions.json` : exchanges, queues, bindings.

## Démarrage

```bash
docker compose up -d
docker compose ps
```
