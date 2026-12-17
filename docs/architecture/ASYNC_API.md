# AsyncAPI — Event Catalog — ALP

## Vue d'ensemble

Catalogue des événements asynchrones échangés via RabbitMQ.

## Événements internes

| Événement | Producteur | Consommateur | Routing key |
|---|---|---|---|
| audit.event.accepted | Ingestion | Processing | audit.event.accepted |
| audit.event.processed | Processing | Storage | audit.event.processed |
| audit.event.persisted | Storage | Query, Integrity | audit.event.persisted |
| audit.event.rejected | Ingestion | Traitement des rejets | audit.event.rejected |
| audit.integrity.verified | Integrity | Reporting | audit.integrity.verified |
| audit.integrity.failed | Integrity | Administration | audit.integrity.failed |
| tenant.created | Tenant | Services abonnés | tenant.created |
| project.created | Project | Services abonnés | project.created |
| application.created | Project | Services abonnés | application.created |
| policy.updated | Policy | Processing | policy.updated |
| report.requested | Reporting | Worker | report.requested |
| report.generated | Reporting | Notification | report.generated |

## Contrat commun des messages

Chaque message contient : messageId, eventType, schemaVersion, occurredAt, producer, correlationId, causationId, data.

## Versionnement

Les événements internes sont versionnés. Les changements incompatibles créent une nouvelle version.

## Documentation

Les contrats détaillés sont dans `contracts/events/` et `contracts/schemas/`.
