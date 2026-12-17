# Storage Service — ALP

## Responsabilité

Stocker les événements d'audit de manière durable et publier `audit.event.persisted` via le pattern Outbox.

## Périmètre métier

- Persistance transactionnelle des événements (append-only).
- Indexation des champs de recherche.
- Partitionnement temporel.
- Gestion de la rétention.
- Publication des événements persistés.

## Dépendances

- PostgreSQL (`alp_audit_db`)
- RabbitMQ (consomme `audit.event.processed`, publie `audit.event.persisted`)

## Base de données

Tables : `audit_events`, `audit_changes`, `storage_outbox`, `storage_metadata`.

## Sécurité

- Écriture append-only.
- Droits DB minimaux.
- Isolation par tenant.

## Résilience

- Transactional Outbox.
- Idempotence (skip si événement déjà persisté).

## Déploiement

Port : 5106 (dev). Dockerfile multi-stage. Healthcheck `/health`.

## Statut

Implémenté et testé. Container healthy.
