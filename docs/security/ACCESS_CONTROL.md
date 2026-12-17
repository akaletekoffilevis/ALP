# Contrôle d'accès — ALP

## RBAC

ALP utilise le contrôle d'accès basé sur les rôles (RBAC).

## Rôles

| Rôle | Permissions principales |
|---|---|
| Platform Super Admin | Administration globale |
| Organization Owner | Administration de son organisation |
| Organization Admin | Gestion des membres et paramètres |
| Security Auditor | Consultation et vérification |
| Project Admin | Gestion des projets |
| Developer | Configuration des intégrations |
| Viewer | Consultation limitée |
| Service Account | Transmission d'événements |

## Permissions granulaires

Exemples : tenant.read, tenant.update, project.create, project.read, audit.events.read, audit.events.search, audit.events.export, integrity.verify, policy.read, report.create, report.read, report.download.

## Application

- Contrôle côté serveur dans chaque service.
- Vérification par organisation et par projet.
- Permissions vérifiées à chaque requête.
