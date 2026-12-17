# Ingestion Service — ALP

## Responsabilité

Recevoir les événements d'audit envoyés par les SDK et connecteurs, valider le schéma, authentifier la source, et publier les événements valides dans RabbitMQ via le pattern Outbox.

## Périmètre métier

- Réception individuelle et par lots.
- Authentification de l'application source (headers X-Tenant-Id, X-Application-Id).
- Validation du contrat (champs requis : id, type, time).
- Détection des doublons (idempotence par ApplicationId + EventId).
- Enregistrement du statut de réception (RECEIVED → ACCEPTED → REJECTED).
- Publication durable via Outbox pattern.

## Dépendances

- PostgreSQL (`alp_ingestion_db`)
- RabbitMQ (exchange `alp.audit`, routing key `audit.event.accepted`)

## API

| Méthode | Endpoint | Description |
|---|---|---|
| POST | `/api/v1/audit/events` | Envoyer un événement |
| POST | `/api/v1/audit/events/batch` | Envoyer un lot |
| GET | `/api/v1/audit/receipts/{id}` | Consulter un reçu |

## Base de données

Tables : `ingestion_batches`, `ingestion_records`, `idempotency_keys`, `rejected_events`, `outbox_messages`.

## Événements RabbitMQ

- **Publie** : `audit.event.accepted` (via Outbox)
- **Consomme** : aucun

## Sécurité

- Validation stricte du schéma.
- Idempotence par clé unique (ApplicationId, EventId).
- Rate limiting (à implémenter).
- Rejet explicite des événements invalides (400, 422).

## Résilience

- Transactional Outbox : l'événement et le message outbox sont persistés dans la même transaction.
- OutboxPublisher background service publie les messages PENDING toutes les 2 secondes.
- Retry et Dead Letter Queue pour les échecs de publication.

## Tests

- Tests unitaires : validation du schéma, idempotence.
- Tests d'intégration : PostgreSQL + RabbitMQ.

## Déploiement

Port : 5103 (dev). Dockerfile multi-stage. Healthcheck `/health`.

## Statut

Implémenté et testé. Container healthy.
