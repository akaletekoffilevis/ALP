# Identity Service — ALP

## Responsabilité

Gérer les identités, les authentifications et les autorisations des utilisateurs et des services ALP.

## Périmètre métier

- Inscription et authentification des utilisateurs.
- Émission et validation de jetons JWT.
- Gestion des rôles (RBAC) et permissions.
- Gestion des identités de service (applications clientes).
- Création et révocation de clés API.
- Seed des rôles par défaut au démarrage.

## Dépendances

- PostgreSQL (`alp_identity_db`)

## API

| Méthode | Endpoint | Description |
|---|---|---|
| POST | `/api/v1/auth/register` | Créer un compte |
| POST | `/api/v1/auth/login` | Authentifier |
| GET | `/health` | Santé du service |

## Base de données

Tables : `users`, `roles`, `permissions`, `user_roles`, `role_permissions`, `refresh_tokens`.

Rôles par défaut : Platform Super Admin, Organization Owner, Organization Admin, Security Auditor, Project Admin, Developer, Viewer.

## Sécurité

- Mots de passe hachés (BCrypt).
- Jetons JWT signés (HMAC-SHA256), durée 2h.
- Isolation des données par utilisateur.

## Résilience

- Auto-migration au démarrage.
- Seed des rôles si la table est vide.

## Tests

- 4 tests unitaires (register, password, duplicate detection).

## Déploiement

Port : 5101 (dev). Dockerfile multi-stage. Healthcheck `/health`.

## Statut

Implémenté et testé. Container healthy. Tests passants.
