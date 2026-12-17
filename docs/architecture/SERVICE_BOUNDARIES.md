# Service Boundaries — ALP

## Principe

Chaque microservice possède une responsabilité métier clairement définie. Les frontières sont strictes.

## Règles

1. Un service ne consulte jamais directement la base de données d'un autre service.
2. Les échanges de données passent par des API REST ou des événements RabbitMQ.
3. Les contrats sont versionnés et documentés.
4. Chaque service est propriétaire de ses entités.
5. Les données partagées sont communiquées par API ou événements.

## Frontières par service

| Service | Possède | Ne possède pas |
|---|---|---|
| Identity | Utilisateurs, rôles, permissions, sessions | Organisations, événements |
| Tenant | Organisations, adhésions, projets | Utilisateurs, événements |
| Ingestion | Reçus, idempotence, outbox | Événements persistés |
| Processing | Jobs, erreurs | Événements persistés |
| Storage | Événements, modifications | Projections de recherche |
| Query | Projections, exports | Événements originaux |
| Integrity | Checkpoints, signatures | Événements |
| Policy | Politiques, versions | Événements |
| Reporting | Rapports, artefacts | Événements |

## Vérification

Les frontières sont vérifiées par l'absence d'accès SQL direct entre services et par les tests de contrats.
