# Exigences non fonctionnelles — ALP

## Performance

- Accepter des événements individuels et des lots.
- Traiter des volumes importants de journaux.
- Effectuer des recherches avec pagination.
- Limiter les opérations coûteuses.
- Utiliser des index adaptés.
- Évoluer horizontalement pour les services sollicités.

## Disponibilité

- Redémarrage des services après incident.
- Gestion des interruptions du broker.
- Conservation des événements en attente.
- Reprise des traitements.
- Sauvegardes.
- Procédures de restauration.

## Fiabilité de collecte

- États documentés : détecté, mis en file, transmis, reçu, accepté, persisté, archivé, vérifié.
- SDK avec file locale et retry.
- Limites documentées (perte d'appareil, suppression de file).

## Évolutivité

- Ajout de nouveaux SDK.
- Ajout de nouveaux services.
- Versionnement des API et des contrats.
- Extension du stockage.
- Déploiement indépendant.

## Maintenabilité

- Code documenté.
- Tests automatisés.
- Conventions communes.
- Gestion des dépendances.
- Architecture interne cohérente.
- Documentation technique.

## Sécurité

- RBAC.
- Isolation des tenants.
- Chiffrement TLS.
- Masquage des données.
- Intégrité cryptographique.
- Protection contre les abus.
