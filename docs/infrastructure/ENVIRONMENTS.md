# Environnements — ALP

## Development

- Local, Docker Compose.
- PostgreSQL, RabbitMQ, services sur localhost.
- Secrets via User Secrets ou variables d'environnement.

## Staging

- Validation pré-production.
- Infrastructure similaire à la production.
- Tests d'intégration et de charge.

## Production

- Environnement réel.
- TLS obligatoire.
- Secrets protégés (Key Vault/KMS).
- Bases sauvegardées.
- Broker durable.
- Migrations maîtrisées.

## Différences

Les secrets, bases de données et clés cryptographiques sont distincts par environnement.
