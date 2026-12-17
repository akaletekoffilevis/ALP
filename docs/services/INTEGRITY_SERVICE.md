# Integrity Service — ALP

## Responsabilité

Produire et vérifier les preuves cryptographiques associées aux événements d'audit.

## Périmètre métier

- Calcul d'empreintes SHA-256 sur représentation canonique.
- Construction de chaînes de hachage (previousHash).
- Création de checkpoints (Merkle root + signature HMAC).
- Vérification à la demande.

## Dépendances

- PostgreSQL (`alp_integrity_db`)
- RabbitMQ (consomme `audit.event.persisted`)

## API

| Méthode | Endpoint | Description |
|---|---|---|
| GET | `/api/v1/integrity/events/{id}` | Consulter l'intégrité d'un événement |
| POST | `/api/v1/integrity/verify` | Demander une vérification |
| GET | `/api/v1/integrity/checkpoints` | Lister les checkpoints |

## Base de données

Tables : `integrity_records`, `integrity_checkpoints`, `verification_jobs`.

## Sécurité

- Clé de signature configurable (`Integrity:SigningKey`).
- Checkpoints protégés par HMAC-SHA256.

## Déploiement

Port : 5107 (dev). Dockerfile multi-stage. Healthcheck `/health`.

## Statut

Implémenté et testé. Container healthy.
