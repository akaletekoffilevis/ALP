# Architecture — ALP

## Vue d'ensemble

ALP adopte une architecture **microservices distribués**. Chaque service possède sa responsabilité métier, son code, ses données et son cycle de déploiement.

## Composants

| Composant | Responsabilité |
|---|---|
| API Gateway | Routage, authentification, rate limiting |
| Identity Service | Identités, auth, autorisations (RBAC) |
| Tenant Service | Organisations et adhésions |
| Project Service | Projets, applications, environnements |
| Ingestion Service | Réception des événements d'audit |
| Processing Service | Normalisation, masquage, déduplication |
| Storage Service | Persistance durable (PostgreSQL) |
| Query Service | Recherche et consultation (projections) |
| Integrity Service | Empreintes, Merkle, signatures, checkpoints |
| Policy Service | Politiques de collecte et conservation |
| Reporting Service | Rapports et exports |

Le Dashboard (Next.js) est un client des API, pas un microservice métier.

## Communications

- **Synchrone** : REST (OpenAPI), pour les opérations nécessitant une réponse immédiate.
- **Asynchrone** : RabbitMQ (topic exchanges), pour la transmission des événements et le traitement différé.
- gRPC pourra être introduit si justifié.

## Bases de données

Principe **Database per Service** : chaque service possède sa base logique PostgreSQL. Aucun service n'accède directement à la base d'un autre.

## Architecture interne

Clean Architecture + DDD dans chaque service : Domain / Application / Infrastructure / Presentation. Règle de dépendance stricte (Domain n'a aucune dépendance externe).

## Intégrité

Empreintes SHA-256, Merkle trees, signatures numériques, checkpoints indépendants (stockage externe / Object Lock). Un simple hash dans la même base ne suffit pas.

## Décisions

Voir [docs/decisions/](docs/decisions/) (ADR-0001 à ADR-0011) et [docs/architecture/ADD.md](docs/architecture/ADD.md).

## Technologies (.NET 10 LTS)

- .NET 10 LTS (supporté jusqu'en novembre 2028)
- ASP.NET Core 10
- Entity Framework Core 10
- C# 14
- Npgsql (PostgreSQL)
- RabbitMQ.Client
- Swashbuckle est évité au profit de l'OpenAPI intégré (.NET 9+)
