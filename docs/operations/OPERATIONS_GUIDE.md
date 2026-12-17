# Guide d'exploitation — ALP

## Démarrage

```bash
docker compose up -d
```

Vérifier que tous les services sont healthy :

```bash
docker compose ps
```

## Arrêt

```bash
docker compose down
```

Pour supprimer les volumes (données) :

```bash
docker compose down -v
```

## Logs

```bash
docker compose logs -f identity-service
docker compose logs -f ingestion-service
```

## Health checks

Chaque service expose `/health` :

```bash
curl http://localhost:5101/health
curl http://localhost:5000/health
```

## Ports

| Service | Port |
|---|---|
| API Gateway | 5000 |
| Identity | 5101 |
| Tenant | 5102 |
| Ingestion | 5103 |
| Policy | 5104 |
| Processing | 5105 |
| Storage | 5106 |
| Integrity | 5107 |
| Query | 5108 |
| Reporting | 5109 |
| RabbitMQ Management | 15672 |
| PostgreSQL | 5432 |

## Sauvegarde

Voir `docs/infrastructure/BACKUP_STRATEGY.md`.

## Reprise après incident

Voir `docs/operations/DISASTER_RECOVERY.md`.

## Monitoring

Les métriques techniques internes sont collectées par des outils externes (OpenTelemetry). Elles ne remplacent pas les événements d'audit.
