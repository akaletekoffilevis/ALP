# Développement — ALP

## Prérequis

- .NET SDK 10.0+ ([télécharger](https://dotnet.microsoft.com/download/dotnet/10.0))
- Docker Desktop (avec WSL2 ou Hyper-V)
- Node.js 20+ (pour le dashboard, optionnel pour le backend)
- Git

## Installation

```bash
git clone https://github.com/akaletekoffilevis/ALP.git
cd ALP
```

## Lancer l'infrastructure

```bash
docker compose up -d
```

Vérifier :

```bash
docker compose ps
```

PostgreSQL : `localhost:5432` (user `alp`, password `alp`, db `alp`)
RabbitMQ : `localhost:5672` (AMQP), management `http://localhost:15672`

## Builder

```bash
dotnet build ALP.slnx
```

## Lancer un service

```bash
dotnet run --project services/identity-service/src/Alp.Identity/Alp.Identity.csproj
```

## Migrations EF Core

```bash
cd services/identity-service/src/Alp.Identity
dotnet ef migrations add <Nom>
dotnet ef database update
```

## Tests

```bash
dotnet test ALP.slnx
```

## Conventions

Voir [CONTRIBUTING.md](CONTRIBUTING.md). Conventional Commits, branches `feature/*`, `fix/*`, etc.

## Dépannage

- **Docker non démarré** : lancer Docker Desktop manuellement.
- **Port déjà utilisé** : modifier `appsettings.json` ou les variables d'environnement.
- **Migration échoue** : vérifier la chaîne de connexion PostgreSQL.
