# Query Service — ALP

## Responsabilité

Fournir un modèle de lecture optimisé pour la consultation des événements d'audit via des projections.

## Périmètre métier

- Recherche multicritère (acteur, action, ressource, période, environnement, résultat).
- Historique d'une ressource.
- Historique d'un acteur.
- Recherche par corrélation.
- Pagination et tri.

## Dépendances

- PostgreSQL (`alp_query_db`)
- RabbitMQ (consomme `audit.event.persisted`)

## API

| Méthode | Endpoint | Description |
|---|---|---|
| GET | `/api/v1/audit/events` | Recherche d'événements |
| GET | `/api/v1/audit/events/{id}` | Détail d'un événement |
| GET | `/api/v1/audit/resources/{type}/{id}/history` | Historique d'une ressource |
| GET | `/api/v1/audit/actors/{id}/history` | Historique d'un acteur |
| GET | `/api/v1/audit/correlations/{id}` | Événements corrélés |

## Base de données

Tables : `audit_event_projection`, `projection_offsets`.

## Résilience

- Projections reconstruites à partir des événements.
- Idempotence (skip si projection déjà existante).

## Déploiement

Port : 5108 (dev). Dockerfile multi-stage. Healthcheck `/health`.

## Statut

Implémenté et testé. Container healthy.
