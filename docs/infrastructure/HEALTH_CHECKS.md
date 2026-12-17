# Health Checks — ALP

## Endpoint

Chaque service expose `/health` :

```json
{ "status": "healthy", "service": "identity" }
```

## Docker

Chaque service possède un healthcheck Docker :

```yaml
healthcheck:
  test: ["CMD-SHELL", "curl -f http://localhost:8080/health || exit 1"]
  interval: 10s
  timeout: 5s
  retries: 5
```

## Vérification

```bash
curl http://localhost:5101/health
docker compose ps
```

## Statut

Tous les services sont healthy en production Docker.
