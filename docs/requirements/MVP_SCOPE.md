# Périmètre du MVP — ALP

## Inclus dans le MVP

1. Identity & Access Service (auth, JWT, RBAC, seed des rôles).
2. Tenant & Project Service (organisations, projets, applications, environnements).
3. API Gateway (routage YARP, rate limiting, JWT).
4. Ingestion Service (réception, validation, idempotence, outbox).
5. Processing Service (consommation RabbitMQ, normalisation, redaction).
6. Audit Storage Service (persistance, outbox).
7. Query & Export Service (recherche, historique, corrélation, export CSV/JSON).
8. Integrity Service (SHA-256, Merkle, checkpoints, vérification).
9. Policy Service (CRUD, activation, versioning).
10. Reporting Service (création, liste, téléchargement).
11. RabbitMQ (broker).
12. SDK .NET (client, middleware, EF interceptor).
13. Console Web simple.
14. Docker Compose.

## Exclus du MVP (Phase 9+)

- SDKs supplémentaires (JS, Python, PHP, Java, Go, Rust, Flutter) — MVP fait pour JS et Python.
- Archivage immuable (WORM/Object Lock).
- Fédération de plusieurs installations.
- Recherche à grande échelle (ClickHouse).
- Politiques de conformité personnalisables.
- Kubernetes.
- Interface web complète (Next.js).

## Critères de validation du MVP

1. Application externe peut s'enregistrer.
2. Clé d'intégration créée et révoquée.
3. Projet créé.
4. SDK transmet un événement.
5. API valide et accepte l'événement.
6. RabbitMQ transporte l'événement.
7. Processing normalise.
8. Storage conserve.
9. Utilisateur autorisé peut rechercher.
10. Événement consultable avec origine et métadonnées.
11. Doublons gérés.
12. Événements sensibles filtrés/masqués.
13. Pannes reprises sans duplication.
14. Intégrité vérifiable.
15. Exports générés.
