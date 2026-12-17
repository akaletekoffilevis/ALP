# Déploiement — ALP

## Environnements

- **Development** : local, Docker Compose.
- **Staging** : validation pré-production.
- **Production** : environnement réel.

## Déploiement local (Docker Compose)

```bash
docker compose up -d
dotnet build ALP.slnx
```

## Déploiement production

Prérequis :

- TLS obligatoire (HTTPS).
- Secrets protégés (gestionnaire de secrets / KMS).
- Bases de données sauvegardées.
- Broker RabbitMQ configuré durablement.
- Contrôle des accès réseau.
- Migrations maîtrisées (exécutées avant le démarrage des services).
- Limites de ressources définies.
- Plan de restauration documenté.
- Rotation des clés configurée.

## Kubernetes (futur)

Kubernetes sera introduit lorsque le nombre d'instances, les exigences de disponibilité et les besoins d'exploitation le justifieront. L'architecture est compatible.

## Rollback

- Conserver l'image précédente.
- Revenir à la migration précédente si nécessaire (`dotnet ef database update <MigrationPrecedente>`).
- Documenter chaque déploiement.

## Sauvegarde et restauration

Voir [docs/infrastructure/BACKUP_STRATEGY.md](docs/infrastructure/BACKUP_STRATEGY.md) et [docs/operations/DISASTER_RECOVERY.md](docs/operations/DISASTER_RECOVERY.md).
