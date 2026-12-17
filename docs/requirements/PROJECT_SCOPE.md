# Périmètre du projet — ALP

## Inclus

- Collecte d'événements d'audit (individuels et lots).
- Centralisation des journaux.
- Traitement (normalisation, masquage, déduplication).
- Stockage durable.
- Recherche et consultation.
- Vérification d'intégrité.
- Gestion des organisations, projets, applications, environnements.
- Politiques d'audit (collecte, masquage, rétention).
- SDK multi-langages.
- Interface web d'administration.

## Exclus

- Monitoring général des serveurs.
- Surveillance des performances.
- Gestion générale des métriques.
- Agrégation de tous les fichiers de logs techniques.
- Analyse avancée des exceptions.
- Remplacement de Grafana, Datadog ou Sentry.
- Création d'applications sans programmation.
- Constructeur visuel de workflows.

## Hypothèses

- Les applications clientes sont correctement instrumentées.
- Les événements respectent le contrat ALP.
- L'infrastructure (PostgreSQL, RabbitMQ) est disponible.
