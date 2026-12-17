# Database per Service — ALP

## Principe

Chaque microservice possède sa propre base de données logique PostgreSQL. Aucun service n'accède directement à la base d'un autre.

## Bases de données

| Service | Base | Données principales |
|---|---|---|
| Identity | alp_identity_db | Utilisateurs, rôles, sessions |
| Tenant | alp_tenant_db | Organisations, adhésions, projets |
| Ingestion | alp_ingestion_db | Reçus, idempotence, outbox |
| Processing | alp_processing_db | Jobs, erreurs, idempotence |
| Storage | alp_audit_db | Événements et modifications |
| Query | alp_query_db | Projections de recherche |
| Integrity | alp_integrity_db | Checkpoints, signatures |
| Policy | alp_policy_db | Politiques et versions |
| Reporting | alp_reporting_db | Rapports et artefacts |

## Règles

- Les relations entre bases sont représentées par des identifiants, pas des clés étrangères interbases.
- Les données partagées sont communiquées par API ou événements.
- Chaque service est propriétaire de ses entités.
- Les migrations sont indépendantes par service.

## Évolution

- Les bases peuvent être hébergées sur la même instance PostgreSQL au début.
- Elles pourront être déplacées vers des instances indépendantes ultérieurement.
- Cette séparation logique ne nécessite pas plusieurs serveurs dès le départ.
