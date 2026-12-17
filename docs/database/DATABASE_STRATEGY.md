# Stratégie de bases de données — ALP

## Principe : Database per Service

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

- Migrations versionnées (EF Core).
- Contraintes d'intégrité.
- Identifiants stables (UUID).
- Dates en UTC.
- Indexation des champs fréquemment recherchés.
- Partitionnement temporel pour les grandes tables.
- Sauvegardes et restaurations testées.

## Isolation des tenants

- Tous les événements associés à un `tenant_id`.
- Chaque requête de consultation filtre par tenant.
- Protections dans le code métier + PostgreSQL.

## Évolution

- Stockage objet pour les archives (S3 compatible).
- ClickHouse si justifié par les tests de charge.

## Voir aussi

- `docs/database/MIGRATIONS.md`
- `docs/database/BACKUP_AND_RESTORE.md`
- `docs/database/PARTITIONING_STRATEGY.md`
