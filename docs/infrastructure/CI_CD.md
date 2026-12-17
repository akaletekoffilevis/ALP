# CI/CD — ALP

## Workflows GitHub Actions

| Workflow | Fichier | Rôle |
|---|---|---|
| CI - Pull Request | `ci-pr.yml` | Vérifier chaque PR |
| CI - Main | `ci-main.yml` | Vérifier la branche principale |
| CodeQL | `codeql.yml` | Analyse statique de sécurité |
| Dependency Review | `dependency-review.yml` | Vérifier les dépendances |
| Docker Build | `docker-build.yml` | Construire les images |

## Workflows réutilisables

- `reusable/dotnet-build.yml` : compilation .NET.

## Principes

- Un microservice = un cycle de build/test/déploiement indépendant.
- Un contrat partagé = validation automatique.
- Aucun déploiement en production sans validation des tests.
- Permissions minimales des workflows.
- Actions tierces épinglées sur des SHA complets.
- Branche `main` protégée.

## Dependabot

Configuration dans `.github/dependabot.yml` pour NuGet, npm, Docker, GitHub Actions.
