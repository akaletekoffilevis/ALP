# Architecture RabbitMQ — ALP

## Rôle

RabbitMQ assure la communication asynchrone entre les microservices ALP.

## Exchanges

| Exchange | Type | Responsabilité |
|---|---|---|
| `alp.audit` | topic | Événements d'audit |
| `alp.identity` | topic | Événements d'identité |
| `alp.tenant` | topic | Événements d'organisation |
| `alp.project` | topic | Événements de projets |
| `alp.reporting` | topic | Événements de rapports |
| `alp.deadletter` | topic | Messages en échec définitif |

## Queues

| Queue | Consommateur |
|---|---|
| `alp.audit.processing.q` | Processing Service |
| `alp.audit.query-projection.q` | Query Service |
| `alp.audit.integrity.q` | Integrity Service |
| `alp.audit.reporting.q` | Reporting Service |
| `alp.audit.storage.q` | Storage Service |

## Routing keys

- `audit.event.accepted` : Ingestion → Processing
- `audit.event.processed` : Processing → Storage
- `audit.event.persisted` : Storage → Query, Integrity
- `audit.event.rejected` : Ingestion → Traitement des rejets

## Garanties

- Livraison au moins une fois (at-least-once).
- Traitement idempotent (clés d'idempotence).
- Messages persistants, files durables.
- Publisher confirms.
- Dead Letter Queues pour les échecs définitifs.
- Retry avec backoff exponentiel.

## Configuration

Voir `infrastructure/rabbitmq/definitions/definitions.json` pour la configuration complète (exchanges, queues, bindings).

## Statut

Configuré et opérationnel (Docker).

