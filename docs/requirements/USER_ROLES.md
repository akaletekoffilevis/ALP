# Rôles utilisateurs — ALP

## Rôles

| Rôle | Permissions principales |
|---|---|
| Platform Super Admin | Administration globale de la plateforme |
| Organization Owner | Propriétaire d'une organisation |
| Organization Admin | Administration de l'organisation |
| Security Auditor | Consultation et vérification des journaux |
| Project Admin | Administration d'un projet |
| Developer | Gestion des intégrations |
| Viewer | Consultation limitée |
| Service Account | Transmission d'événements |

## Permissions

Les permissions sont granulaires et configurables. Exemples : tenant.read, project.create, audit.events.read, audit.events.export, integrity.verify, policy.read, report.create.

## Isolation

Un utilisateur ne peut accéder qu'aux données de son organisation. Les permissions sont vérifiées côté serveur.
