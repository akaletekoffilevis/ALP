# Policy Service — ALP

## Responsabilité

Gérer les politiques d'audit applicables aux organisations, projets et applications.

## Périmètre métier

- Création et versionnement de politiques.
- Règles de collecte (types d'événements, sources, environnements).
- Règles de masquage (champs à exclure).
- Règles de rétention (durée de conservation).
- Activation/désactivation de politiques.

## Dépendances

- PostgreSQL (`alp_policy_db`)

## API

| Méthode | Endpoint | Description |
|---|---|---|
| POST | `/api/v1/policies` | Créer une politique |
| GET | `/api/v1/policies` | Lister les politiques |
| GET | `/api/v1/policies/{id}` | Consulter une politique |
| PUT | `/api/v1/policies/{id}` | Modifier une politique |
| POST | `/api/v1/policies/{id}/activate` | Activer |

## Base de données

Tables : `audit_policies`, `policy_versions`.

## Déploiement

Port : 5104 (dev). Dockerfile multi-stage. Healthcheck `/health`.

## Statut

Implémenté et testé. Container healthy.
