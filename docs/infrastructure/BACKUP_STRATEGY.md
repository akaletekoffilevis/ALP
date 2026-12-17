# Stratégie de sauvegarde — ALP

## PostgreSQL

- Sauvegardes régulières (quotidiennes en production).
- Utilisation de `pg_dump` pour les sauvegardes logiques.
- Sauvegarde des volumes Docker pour les sauvegardes physiques.
- Tests de restauration périodiques.

## RabbitMQ

- Sauvegarde des définitions (exchanges, queues, bindings).
- Les messages persistants sont conservés dans le volume.

## Clés cryptographiques

- Sauvegarde sécurisée des clés de signature.
- Stockage dans un gestionnaire de secrets (Key Vault/KMS).
- Rotation planifiée.

## Procédure de restauration

1. Arrêter les services.
2. Restaurer la base de données depuis la sauvegarde.
3. Vérifier l'intégrité des données.
4. Redémarrer les services.
5. Vérifier le fonctionnement (health checks).

## Fréquence

- Development : à la demande.
- Staging : quotidienne.
- Production : quotidienne + sauvegarde continue (WAL archiving).
