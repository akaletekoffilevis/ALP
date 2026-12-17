# Clean Architecture — ALP

## Organisation

Chaque microservice suit une organisation en couches :

```
Service/
├── Domain/          # Entités, value objects, enums, events, exceptions, interfaces
├── Application/     # Use cases, commands, queries, DTOs, validators, interfaces
├── Infrastructure/  # Persistence, messaging, security, external services, configurations
├── Presentation/    # Controllers, middleware, filters, extensions
└── Tests/           # Unit, integration, contract
```

## Règle de dépendance

- **Domain** : ne dépend d'aucune couche externe.
- **Application** : dépend de Domain.
- **Infrastructure** : implémente les interfaces définies par les couches internes.
- **Presentation** : expose les fonctionnalités et appelle Application.

## Principes

- Les détails d'infrastructure ne contaminent pas les règles métier.
- Les entités de domaine sont pures (pas de dépendances framework).
- Les interfaces sont définies dans Domain/Application, implémentées dans Infrastructure.
- La testabilité est maximale (mocking des interfaces).

## Vérification

La règle de dépendance est vérifiée en CI (analyse des références de projet).
