# Gestion des secrets — ALP

## Principe

Les secrets ne sont jamais inclus dans le code source. Ils sont injectés via des variables d'environnement ou un gestionnaire de secrets.

## Environnements

- **Development** : User Secrets (`dotnet user-secrets`).
- **Staging/Production** : Key Vault, AWS Secrets Manager, ou variables d'environnement protégées.

## Types de secrets

- Clés JWT (`Jwt:Key`).
- Mots de passe PostgreSQL.
- Credentials RabbitMQ.
- Clés de signature d'intégrité (`Integrity:SigningKey`).
- Clés API des applications.

## Bonnes pratiques

- Ne jamais commiter de secrets.
- Rotation régulière.
- Accès minimal (principe du moindre privilège).
- Audit des accès aux secrets.
- Chiffrement au repos.
