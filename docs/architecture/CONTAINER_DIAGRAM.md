# Container Diagram — ALP (C4 Niveau 2)

## Vue d'ensemble

ALP est composé de 11 microservices, d'un Dashboard web, d'un broker RabbitMQ, de bases PostgreSQL et d'un stockage objet.

## Conteneurs

| Conteneur | Technologie | Port (dev) | Responsabilité |
|---|---|---|---|
| API Gateway | ASP.NET Core + YARP | 5000 | Routage, auth, rate limiting |
| Identity Service | ASP.NET Core | 5101 | Identités, auth, RBAC |
| Tenant Service | ASP.NET Core | 5102 | Organisations, projets |
| Ingestion Service | ASP.NET Core | 5103 | Réception d'événements |
| Policy Service | ASP.NET Core | 5104 | Politiques d'audit |
| Processing Service | ASP.NET Core | 5105 | Traitement asynchrone |
| Storage Service | ASP.NET Core | 5106 | Persistance durable |
| Integrity Service | ASP.NET Core | 5107 | Vérification cryptographique |
| Query Service | ASP.NET Core | 5108 | Recherche et consultation |
| Reporting Service | ASP.NET Core | 5109 | Rapports et exports |
| Dashboard Web | Next.js | 3000 | Interface d'administration |
| RabbitMQ | RabbitMQ 3 | 5672/15672 | Broker de messages |
| PostgreSQL | PostgreSQL 16 | 5432 | Bases de données (10) |
| Object Storage | S3 compatible | 9000 | Archives, exports |

## Communications

- **Synchrone** : REST (HTTP/HTTPS) entre Gateway et services.
- **Asynchrone** : RabbitMQ (AMQP) entre services.
- **Base de données** : chaque service possède sa base PostgreSQL.

## Déploiement

- **Dev** : Docker Compose (tous les conteneurs sur une machine).
- **Prod** : Conteneurs indépendants, Kubernetes si justifié.
