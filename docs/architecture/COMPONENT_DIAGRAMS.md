# Component Diagrams — ALP (C4 Niveau 3)

## Vue d'ensemble

Les diagrammes de composants détaillent l'organisation interne des microservices critiques.

## Ingestion Service — Composants

| Composant | Fonction |
|---|---|
| `AuditEventsController` | Exposer les endpoints de collecte |
| `SourceAuthentication` | Vérifier la source émettrice |
| `EventValidator` | Valider le schéma et les champs |
| `QuotaChecker` | Vérifier les limites du projet |
| `IdempotencyManager` | Identifier les requêtes répétées |
| `IngestionRepository` | Persister les états de réception |
| `OutboxRepository` | Enregistrer les messages à publier |
| `OutboxPublisher` | Publier les messages dans RabbitMQ |

## Processing Service — Composants

| Composant | Fonction |
|---|---|
| RabbitMQ Consumer | Lire les messages |
| Event Deserializer | Désérialiser |
| Schema Validation | Valider |
| Data Redaction | Masquer les données sensibles |
| Event Enrichment | Enrichir |
| Event Normalizer | Normaliser |
| Deduplication | Dédupliquer |
| Processed Event Publisher | Publier l'événement traité |

## Storage Service — Composants

| Composant | Fonction |
|---|---|
| Processed Event Consumer | Recevoir l'événement traité |
| Persistence Validator | Valider la persistance |
| Audit Event Mapper | Mapper |
| Audit Repository | Persister |
| PostgreSQL | Stockage |
| Persistence Event Publisher | Publier `AuditEventPersisted` |

## Integrity Service — Composants

| Composant | Fonction |
|---|---|
| Persisted Event Consumer | Recevoir l'événement persisté |
| Canonical Event Loader | Charger la représentation canonique |
| SHA-256 Hash Engine | Calculer l'empreinte |
| Batch Builder | Construire le lot |
| Merkle Root Generator | Générer la racine Merkle |
| Checkpoint Signer | Signer le checkpoint |
| Key Management | Gérer les clés |
| Protected Archive | Archiver les preuves |
| Verification Engine | Vérifier l'intégrité |

## Query Service — Composants

| Composant | Fonction |
|---|---|
| RabbitMQ Projection Consumer | Recevoir les événements persistés |
| Projection Builder | Construire les projections |
| Query Database | Stocker les projections |
| Search API | Exposer la recherche |
| Export Worker | Générer les exports |
| Audit Storage API | Lire l'événement faisant autorité |
| Integrity API | Obtenir une preuve |
| Object Storage | Stocker les exports |

## Règle de dépendance

Chaque service suit Clean Architecture : Domain → Application → Infrastructure → Presentation. Les détails d'infrastructure ne contaminent pas les règles métier.
