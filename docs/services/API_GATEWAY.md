# API Gateway — ALP

## Responsabilité

Point d'entrée unique des requêtes externes. Routage, authentification, rate limiting.

## Périmètre métier

- Routage HTTP vers les microservices (YARP).
- Propagation des identifiants de corrélation.
- Gestion des versions d'API.
- Centralisation des erreurs HTTP.

## Dépendances

- Yarp.ReverseProxy
- Tous les microservices ALP

## Routes configurées

| Route publique | Service cible |
|---|---|
| `/api/v1/auth/*` | Identity |
| `/api/v1/users/*` | Identity |
| `/api/v1/organizations/*` | Tenant |
| `/api/v1/projects/*` | Tenant |
| `/api/v1/audit/events` (POST) | Ingestion |
| `/api/v1/audit/events/*` (GET) | Query |
| `/api/v1/audit/resources/*` | Query |
| `/api/v1/audit/actors/*` | Query |
| `/api/v1/audit/correlations/*` | Query |
| `/api/v1/integrity/*` | Integrity |
| `/api/v1/policies/*` | Policy |

## Déploiement

Port : 5000 (dev). Dockerfile multi-stage. Healthcheck `/health`.

## Statut

Implémenté et testé. Container healthy.
