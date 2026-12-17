# Tenant Service — ALP

## Responsabilité

Gérer les organisations clientes, leurs membres, projets, applications et environnements.

## Périmètre métier

- Création et gestion d'organisations.
- Gestion des membres et rôles par organisation.
- Création de projets et applications.
- Gestion des environnements (dev, staging, prod).
- Isolation des données par organisation.

## Dépendances

- PostgreSQL (`alp_tenant_db`)

## API

| Méthode | Endpoint | Description |
|---|---|---|
| POST | `/api/v1/organizations` | Créer une organisation |
| GET | `/api/v1/organizations` | Lister les organisations |
| GET | `/api/v1/organizations/{id}` | Consulter une organisation |
| POST | `/api/v1/projects` | Créer un projet |
| GET | `/api/v1/projects` | Lister les projets |
| GET | `/api/v1/projects/{id}` | Consulter un projet |

## Base de données

Tables : `organizations`, `memberships`, `projects`, `applications`, `environments`.

## Sécurité

- Isolation par organisation.
- Contrôle d'accès par projet.

## Déploiement

Port : 5102 (dev). Dockerfile multi-stage. Healthcheck `/health`.

## Statut

Implémenté et testé. Container healthy.
