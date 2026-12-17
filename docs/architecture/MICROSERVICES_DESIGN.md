# Microservices Design — ALP

## Vue d'ensemble

ALP est composé de 11 microservices indépendants, chacun avec sa responsabilité métier, son code, ses données et son cycle de déploiement.

## Services

| Service | Responsabilité |
|---|---|
| API Gateway | Point d'entrée central, routage, auth, rate limiting |
| Identity | Identités, authentification, autorisations (RBAC) |
| Tenant | Organisations et adhésions |
| Project | Projets, applications, environnements |
| Ingestion | Réception des événements d'audit |
| Processing | Normalisation, masquage, déduplication |
| Storage | Persistance durable des événements |
| Query | Recherche et consultation (projections) |
| Integrity | Preuves et vérification cryptographique |
| Policy | Politiques de collecte et conservation |
| Reporting | Rapports et exports |

## Architecture interne

Chaque service suit Clean Architecture : Domain / Application / Infrastructure / Presentation.

## Database per Service

Chaque service possède sa base PostgreSQL indépendante. Aucun accès SQL direct entre services.

## Communication

- REST pour les opérations synchrones.
- RabbitMQ pour les événements asynchrones.
- gRPC optionnel si justifié.

## Déploiement

- Docker Compose pour le développement.
- Conteneurs indépendants en production.
- Kubernetes si justifié par la charge.
