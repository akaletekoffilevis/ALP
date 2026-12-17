# Déploiement production — ALP

## Prérequis

- TLS obligatoire (HTTPS).
- Secrets protégés (gestionnaire de secrets / KMS).
- Bases de données sauvegardées.
- Broker RabbitMQ configuré durablement.
- Contrôle des accès réseau.
- Migrations maîtrisées.
- Limites de ressources définies.
- Plan de restauration documenté.
- Rotation des clés configurée.

## Procédure

1. Vérifier les secrets et la configuration.
2. Exécuter les migrations de base de données.
3. Déployer les services (conteneurs).
4. Vérifier les health checks.
5. Tester le pipeline end-to-end.
6. Monitorer les logs et métriques.

## Rollback

- Conserver l'image précédente.
- Revenir à la migration précédente si nécessaire.
- Documenter chaque déploiement.

## Kubernetes (futur)

Kubernetes sera introduit lorsque le nombre d'instances, les exigences de disponibilité et les besoins d'exploitation le justifieront.
