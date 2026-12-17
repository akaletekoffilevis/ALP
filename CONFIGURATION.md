# Configuration — ALP

## Variables d'environnement globales

| Variable | Description | Défaut (dev) |
|---|---|---|
| `ALP_ENVIRONMENT` | Environnement (`Development`, `Staging`, `Production`) | `Development` |
| `ALP_LOG_LEVEL` | Niveau de log | `Information` |

## Par service (Identity)

| Variable | Description | Défaut (dev) |
|---|---|---|
| `ConnectionStrings__IdentityDb` | Chaîne de connexion PostgreSQL | `Host=localhost;Port=5432;Database=alp_identity;Username=alp;Password=alp` |
| `Jwt__Key` | Clé de signature JWT (min. 32 caractères) | dev secret |
| `Jwt__Issuer` | Émetteur JWT | `alp-identity` |
| `Jwt__Audience` | Audience JWT | `alp` |

## RabbitMQ

| Variable | Description | Défaut (dev) |
|---|---|---|
| `RabbitMQ__Host` | Hôte RabbitMQ | `localhost` |
| `RabbitMQ__Port` | Port AMQP | `5672` |
| `RabbitMQ__Username` | Utilisateur | `alp` |
| `RabbitMQ__Password` | Mot de passe | `alp` |
| `RabbitMQ__VirtualHost` | Virtual host | `/alp` |

## Sécurité

- Ne jamais commiter de secrets. Utiliser les gestionnaires de secrets (User Secrets en dev, Key Vault / KMS en prod).
- Les clés JWT doivent être rotées régulièrement.
- Les mots de passe sont hachés (BCrypt) avant stockage.

## Ports (développement)

Voir annexe E de [docs/architecture/ADD.md](docs/architecture/ADD.md).
