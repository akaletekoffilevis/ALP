# Docker — ALP

## Images

Chaque microservice possède son propre Dockerfile (multi-stage build).

- **Build stage** : `mcr.microsoft.com/dotnet/sdk:10.0`
- **Runtime stage** : `mcr.microsoft.com/dotnet/aspnet:10.0`
- Installation de `curl` pour les healthchecks.

## Construction

```bash
docker compose build
```

## Démarrage

```bash
docker compose up -d
```

## Healthchecks

Chaque service expose `/health` et possède un healthcheck Docker.

## Volumes

- `pgdata` : données PostgreSQL.
- `rabbitdata` : données RabbitMQ.

## Réseau

Tous les services partagent le réseau `alp_default` (Docker Compose).
