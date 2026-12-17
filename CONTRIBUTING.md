# Guide de contribution — ALP

Merci de contribuer à ALP (Audit Logs Platform). Ce document décrit les règles et procédures à suivre.

## 1. Prérequis

- .NET SDK 10+
- Node.js 20+ (pour le dashboard)
- Docker & Docker Compose
- Git

## 2. Configuration de l'environnement

```bash
git clone https://github.com/akaletekoffilevis/ALP.git
cd ALP
docker compose up -d
dotnet build ALP.slnx
```

## 3. Branches

Stratégie : **GitHub Flow** adapté.

- `main` : branche stable, toujours déployable.
- `develop` : intégration continue (optionnel pour la v1).
- Branches de travail : `feature/<scope>-<short-desc>`, `fix/<scope>-<short-desc>`, `docs/<scope>-<short-desc>`, `chore/<scope>-<short-desc>`.

Exemples :

- `feature/identity-register-endpoint`
- `fix/ingestion-idempotency-key`
- `docs/api-ingestion-openapi`

Règles :

- Une branche par changement logique.
- Rebase sur `main` avant PR.
- Pas de commit direct sur `main`.

## 4. Commits

Format : **Conventional Commits**.

```
<type>(<scope>): <description>

[corps optionnel]

[pied de page optionnel]
```

Types : `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `build`, `ci`, `chore`, `revert`.

Scopes : `gateway`, `identity`, `tenant`, `project`, `ingestion`, `processing`, `storage`, `query`, `integrity`, `policy`, `reporting`, `sdk`, `dashboard`, `infra`, `docs`.

Exemples :

- `feat(identity): add user registration endpoint`
- `fix(ingestion): handle duplicate idempotency key`
- `docs(api): update ingestion openapi spec`

## 5. Pull Requests

- Créer une PR vers `main`.
- Remplir le template de PR.
- Lier l'issue correspondante (`Closes #123`).
- S'assurer que `dotnet build` et les tests passent.
- Demander une review à au moins un mainteneur.
- Squash merge recommandé.

## 6. Tests

- Tests unitaires pour la logique métier.
- Tests d'intégration pour les interactions DB/broker.
- Tests de contrats pour les API et messages.
- Couverture minimale visée : 70% sur le code nouveau.

## 7. Conventions de code

- C# : suivre les conventions .NET et les skills du projet.
- DTOs : `sealed record`.
- Services : interface + implémentation scellée.
- Async : suffixe `Async`, `CancellationToken` propagé.
- Pas d'entités de domaine exposées directement en API.

## 8. Documentation

- Mettre à jour la documentation lors d'un changement d'API ou de comportement.
- Les ADR sont obligatoires pour les décisions architecturales majeures.

## 9. Sécurité

- Ne jamais commiter de secrets.
- Signaler les vulnérabilités via `SECURITY.md`.

## 10. Code de conduite

Voir `CODE_OF_CONDUCT.md`.
