# ALP — Audit Logs Platform

[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE.md)
[![.NET](https://img.shields.io/badge/.NET-10.0-purple.svg)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![Status](https://img.shields.io/badge/status-in%20development-orange.svg)]()

**ALP (Audit Logs Platform)** est une plateforme centralisée de collecte, de gestion, de consultation et de vérification des journaux d'audit.

Elle permet aux organisations de tracer les actions réalisées dans leurs applications — qui a fait quoi, sur quelle ressource, quand, avec quelles valeurs avant/après — et de vérifier l'intégrité des journaux conservés.

## Objectifs

- Centraliser les événements d'audit provenant de plusieurs applications, indépendamment de leurs langages.
- Fournir des SDK multi-langages pour une intégration minimale côté développeur.
- Garantir la traçabilité chronologique des opérations.
- Protéger les journaux contre les modifications non autorisées (hash, signatures, checkpoints).
- Gérer les organisations, projets, applications et environnements.
- Respecter l'isolation des données entre organisations (RBAC).

## Périmètre

ALP couvre **exclusivement** les journaux d'audit. Ce n'est pas une plateforme générale d'observabilité (pas de monitoring serveurs, métriques, tracing APM, gestion d'exceptions applicatives).

## Architecture

Architecture **microservices** distribués :

- Backend : C# / ASP.NET Core (.NET 10 LTS)
- Communication synchrone : REST (OpenAPI)
- Communication asynchrone : RabbitMQ
- Bases de données : PostgreSQL (Database per Service)
- Frontend : Next.js / TypeScript
- Conteneurisation : Docker / Docker Compose

Microservices : API Gateway, Identity, Tenant, Project, Ingestion, Processing, Storage, Query, Integrity, Policy, Reporting.

Voir [ARCHITECTURE.md](ARCHITECTURE.md) et [docs/architecture/ADD.md](docs/architecture/ADD.md).

## Démarrage rapide

### Prérequis

- .NET SDK 10+
- Docker & Docker Compose
- Node.js 20+ (pour le dashboard)

### Lancer l'infrastructure

```bash
docker compose up -d
```

### Builder les services

```bash
dotnet build ALP.slnx
```

### Lancer un service (exemple Identity)

```bash
dotnet run --project services/identity-service/src/Alp.Identity/Alp.Identity.csproj
```

Le service Identity écoute sur `http://localhost:5101` (voir `docs/infrastructure/ENVIRONMENT_VARIABLES.md`).

## Documentation

| Document | Description |
|---|---|
| [CAHIER_DES_CHARGES.md](CAHIER_DES_CHARGES.md) | Cahier des charges + ADD consolidé |
| [ARCHITECTURE.md](ARCHITECTURE.md) | Vue d'ensemble de l'architecture |
| [DEVELOPMENT.md](DEVELOPMENT.md) | Environnement de développement |
| [DEPLOYMENT.md](DEPLOYMENT.md) | Procédures de déploiement |
| [CONFIGURATION.md](CONFIGURATION.md) | Variables d'environnement |
| [ROADMAP.md](ROADMAP.md) | Feuille de route |
| [CONTRIBUTING.md](CONTRIBUTING.md) | Guide de contribution |
| [docs/](docs/) | Documentation détaillée par domaine |

## Statut

Phase 0 (fondations) et Phase 1 (Identité/Tenant/Gateway) en cours. Voir [ROADMAP.md](ROADMAP.md).

## Licence

Voir [LICENSE.md](LICENSE.md).
