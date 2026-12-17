# Event-Driven Architecture — ALP

## Vue d'ensemble

ALP utilise RabbitMQ comme broker de messages pour la communication asynchrone entre microservices.

## Exchanges

| Exchange | Type | Responsabilité |
|---|---|---|
| `alp.audit` | topic | Événements d'audit |
| `alp.identity` | topic | Événements d'identité |
| `alp.tenant` | topic | Événements d'organisation |
| `alp.project` | topic | Événements de projets |
| `alp.reporting` | topic | Événements de rapports |
| `alp.deadletter` | topic | Messages en échec définitif |

## Routing keys

- `audit.event.accepted` : Ingestion → Processing
- `audit.event.processed` : Processing → Storage
- `audit.event.persisted` : Storage → Query, Integrity
- `audit.event.rejected` : Ingestion → Traitement des rejets
- `audit.integrity.verified` : Integrity → Reporting
- `audit.integrity.failed` : Integrity → Administration

## Garanties

- Livraison au moins une fois (at-least-once).
- Traitement idempotent (clés d'idempotence).
- Messages persistants, files durables.
- Publisher confirms.
- Acknowledgements manuels.
- Retry avec backoff exponentiel.
- Dead Letter Queues pour les échecs définitifs.

## Pattern Outbox

La persistance d'un événement et l'enregistrement de sa publication sont réalisés dans la même transaction PostgreSQL. Le mécanisme Outbox publie ensuite le message vers RabbitMQ. Le système peut reprendre les messages non publiés après une panne.
