# ERD — Modèles de données — ALP

## Relations logiques principales

Chaque service possède ses propres tables. Les relations sont représentées par des identifiants, pas des clés étrangères interbases.

## Identity Service (alp_identity_db)

- User (1) ── (N) UserRole ── (N) Role
- Role (1) ── (N) RolePermission ── (N) Permission
- User (1) ── (N) RefreshToken

## Tenant Service (alp_tenant_db)

- Organization (1) ── (N) Membership
- Organization (1) ── (N) Project
- Project (1) ── (N) Application
- Application (1) ── (N) Environment

## Ingestion Service (alp_ingestion_db)

- IngestionBatch (1) ── (N) IngestionRecord
- IdempotencyKey (unique par ApplicationId + EventId)

## Storage Service (alp_audit_db)

- AuditEvent (1) ── (N) AuditChange
- StorageOutbox (publication)

## Integrity Service (alp_integrity_db)

- IntegrityRecord (1 par événement)
- IntegrityCheckpoint (par projet, tous les 10 événements)

## Query Service (alp_query_db)

- AuditEventProjection (1 par événement persisté)

## Policy Service (alp_policy_db)

- AuditPolicy (1) ── (N) PolicyVersion

## Reporting Service (alp_reporting_db)

- ReportRequest (1 par demande)

## Principes

- Chaque service est propriétaire de ses entités.
- Les relations inter-services sont par identifiants.
- Les données partagées passent par API ou événements.
- UUID pour tous les identifiants.
- Dates en UTC (timestamptz).
