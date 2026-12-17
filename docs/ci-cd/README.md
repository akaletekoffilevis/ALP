# CI/CD â€” ALP

Documentation de la chaÃ®ne d'intÃ©gration et de dÃ©ploiement continus.

## Workflows

| Workflow | Fichier | RÃ´le |
|---|---|---|
| CI - Pull Request | `.github/workflows/ci-pr.yml` | VÃ©rifier chaque PR |
| CI - Main | `.github/workflows/ci-main.yml` | VÃ©rifier la branche principale |
| CodeQL | `.github/workflows/codeql.yml` | Analyse statique de sÃ©curitÃ© |
| Dependency Review | `.github/workflows/dependency-review.yml` | VÃ©rifier les dÃ©pendances |
| Docker Build | `.github/workflows/docker-build.yml` | Construire les images |

Workflows rÃ©utilisables : `.github/workflows/reusable/`.

## Principes

- Un microservice = un cycle de build/test/dÃ©ploiement indÃ©pendant.
- Un contrat partagÃ© = validation automatique avant intÃ©gration.
- Aucun dÃ©ploiement en production sans validation des tests et contrÃ´le de sÃ©curitÃ©.
- Permissions minimales des workflows (`GITHUB_TOKEN`).
- Actions tierces Ã©pinglÃ©es sur des SHA complets.
- Branche `main` protÃ©gÃ©e (PR obligatoire, 1 review).

## SÃ©curitÃ©

- CodeQL activÃ©.
- Dependabot (voir `.github/dependabot.yml`).
- Secret scanning activÃ© par dÃ©faut sur GitHub.
- OIDC Ã  privilÃ©gier pour les dÃ©ploiements cloud.

## Ã‰volutions

Ajouter progressivement : tests d'intÃ©gration, Docker publish, deploy staging/production, release management. Voir [docs/ci-cd/](docs/ci-cd/).

