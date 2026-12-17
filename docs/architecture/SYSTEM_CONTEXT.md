# System Context — ALP

## Vue d'ensemble

ALP (Audit Logs Platform) est un système centralisé de collecte, de gestion, de consultation et de vérification des journaux d'audit.

## Acteurs

| Acteur | Interaction |
|---|---|
| Développeur | Intègre ALP via SDK dans ses applications |
| Administrateur | Gère les organisations, projets, utilisateurs via le Dashboard |
| Auditeur | Consulte et vérifie les journaux d'audit |
| Application cliente | Envoie des événements d'audit via SDK ou API |
| Système externe | Envoie des événements via connecteurs |

## Systèmes externes

| Système | Interaction |
|---|---|
| PostgreSQL | Stockage des données (par service) |
| RabbitMQ | Communication asynchrone |
| Stockage objet (S3) | Archives, exports, preuves |
| Fournisseur d'identité | OAuth 2.0 / OIDC (optionnel) |

## Diagramme de contexte (C4 Niveau 1)

```
                    ┌─────────────────┐
                    │   Développeur   │
                    └────────┬────────┘
                             │ SDK / API
                    ┌────────┴────────┐
                    │      ALP        │
                    │  Audit Logs     │
                    │   Platform     │
                    └────────┬────────┘
                             │
              ┌──────────────┼──────────────┐
              │              │              │
        ┌─────┴─────┐ ┌─────┴─────┐ ┌─────┴─────┐
        │PostgreSQL │ │ RabbitMQ  │ │S3 Storage │
        └───────────┘ └───────────┘ └───────────┘

Applications clientes ──SDK──► ALP ◄──Dashboard── Utilisateurs
```

## Frontières

- ALP est un système autonome avec ses propres bases de données.
- Les applications clientes sont externes et communiquent via SDK/API.
- Le Dashboard est un client des API ALP.
- Les infrastructures (DB, broker, stockage) sont des dépendances externes.
