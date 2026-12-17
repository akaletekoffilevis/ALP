# CI/CD — ALP

Documentation de la chaîne d'intégration et de déploiement continus.

## Workflows

| Workflow | Fichier | Rôle |
|---|---|---|
| CI - Pull Request | `.github/workflows/ci-pr.yml` | Vérifier chaque PR |
| CI - Main | `.github/workflows/ci-main.yml` | Vérifier la branche principale |
| CodeQL | `.github/workflows/codeql.yml` | Analyse statique de sécurité |
| Dependency Review | `.github/workflows/dependency-review.yml` | Vérifier les dépendances |
| Docker Build | `.github/workflows/docker-build.yml` | Construire les images |

Workflows réutilisables : `.github/workflows/reusable/`.

## Principes

- Un microservice = un cycle de build/test/déploiement indépendant.
- Un contrat partagé = validation automatique avant intégration.
- Aucun déploiement en production sans validation des tests et contrôle de sécurité.
- Permissions minimales des workflows (`GITHUB_TOKEN`).
- Actions tierces épinglées sur des SHA complets.
- Branche `main` protégée (PR obligatoire, 1 review).

## Sécurité

- CodeQL activé.
- Dependabot (voir `.github/dependabot.yml`).
- Secret scanning activé par défaut sur GitHub.
- OIDC à privilégier pour les déploiements cloud.

## Évolutions

Ajouter progressivement : tests d'intégration, Docker publish, deploy staging/production, release management. Voir [docs/ci-cd/](docs/ci-cd/).
