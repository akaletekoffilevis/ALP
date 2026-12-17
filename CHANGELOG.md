# Changelog

Toutes les modifications notables du projet sont documentées ici.

Le format est basé sur [Keep a Changelog](https://keepachangelog.com/fr/1.0.0/) et le versionnement suit [Semantic Versioning](https://semver.org/lang/fr/).

## [Unreleased]

### Added
- Structure du monorepo ALP.
- Documentation complète (cahier des charges, ADD, 205 fichiers .md).
- 10 microservices .NET 10 (Identity, Tenant, Gateway, Ingestion, Processing, Storage, Query, Integrity, Policy, Reporting).
- SDK .NET (AlpClient, options, buffer, redaction, middleware ASP.NET Core, intercepteur EF Core).
- Contrats : JSON Schema audit-event v1, OpenAPI ingestion.
- 11 ADR.
- Conventions : CONTRIBUTING, CODE_OF_CONDUCT, SECURITY, templates GitHub.
- Dépôt public GitHub + branches main/develop.
- CI/CD GitHub Actions (build, tests, CodeQL, dependency review, Docker build, dependabot).
- Docker Compose (PostgreSQL 10 bases, RabbitMQ, 10 services).
- 25 tests unitaires (Identity 4, Storage 4, Query 5, Ingestion 6, Integrity 6).
- Documentation des services remplie (10 services).

### Changed
- .NET 10 LTS pour tous les services.
- OpenAPI intégré (.NET 9+) au lieu de Swashbuckle.

### Fixed
- DateTime UTC pour PostgreSQL timestamptz.
- EventId déterministe (MD5) pour la cohérence inter-services.
- Healthchecks avec curl (installation dans les images Docker).
- Routage YARP par méthode HTTP (POST → Ingestion, GET → Query).

### Removed
- Swashbuckle (incompatible .NET 10).
