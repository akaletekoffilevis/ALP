# C4 — System Context (Niveau 1) — ALP

## Vue d'ensemble

ALP est un système centralisé de collecte, de gestion, de consultation et de vérification des journaux d'audit.

## Acteurs

- **Développeur** : intègre ALP via SDK dans ses applications.
- **Administrateur** : gère les organisations, projets, utilisateurs via le Dashboard.
- **Auditeur** : consulte et vérifie les journaux d'audit.
- **Application cliente** : envoie des événements d'audit via SDK ou API.

## Systèmes externes

- **PostgreSQL** : stockage des données (par service).
- **RabbitMQ** : communication asynchrone.
- **Stockage objet (S3)** : archives, exports, preuves.
- **Fournisseur d'identité** : OAuth 2.0 / OIDC (optionnel).

## Relations

```
Développeur ──SDK/API──► ALP ◄──Dashboard── Utilisateurs
Application cliente ──SDK──► ALP
ALP ──► PostgreSQL, RabbitMQ, S3 Storage
```

## Frontières

- ALP est un système autonome avec ses propres bases de données.
- Les applications clientes sont externes.
- Le Dashboard est un client des API ALP.
- Les infrastructures sont des dépendances externes.
