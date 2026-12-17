# Deployment Design — ALP

## Modes de déploiement

### Local
- Docker Compose.
- Développement et tests.

### Self-hosted
- Organisation héberge ALP sur son infrastructure.
- Contrôle total des données.

### Cloud SaaS
- ALP hébergé par l'éditeur.
- Espaces isolés par organisation.

## Infrastructure commune

Les trois modes utilisent les mêmes contrats et la même logique métier. Les différences concernent la configuration, les ressources, le stockage et l'exploitation.

## Procédure

1. Vérifier les secrets et la configuration.
2. Exécuter les migrations.
3. Déployer les services.
4. Vérifier les health checks.
5. Tester le pipeline end-to-end.

## Kubernetes (futur)

Introduit lorsque la charge et les besoins d'exploitation le justifient.
