# Stratégie de tests — ALP

## Objectif

Définir l'approche de test pour garantir la qualité, la fiabilité et la sécurité de la plateforme ALP.

## Niveaux de tests

### 1. Tests unitaires

- Vérifient les règles métier de chaque microservice.
- Framework : xUnit + FluentAssertions.
- Couverture minimale visée : 70% sur le code nouveau.

### 2. Tests d'intégration

- Vérifient les interactions avec PostgreSQL et RabbitMQ.
- Utilisent Testcontainers ou Docker Compose.
- Chaque service possède ses propres tests d'intégration.

### 3. Tests de contrats

- Vérifient la compatibilité des API REST et des messages RabbitMQ.
- Les producteurs et consommateurs sont testés contre les mêmes schémas.
- Les SDK sont testés contre les contrats d'ingestion.

### 4. Tests de sécurité

- Isolation entre organisations et projets.
- Révocation des clés.
- Tentatives de rejeu.
- Protection contre les injections.
- Masquage des données.
- Vérification de l'intégrité.

### 5. Tests de performance

- Événements reçus par seconde.
- Latence d'ingestion et de persistance.
- Taille des files RabbitMQ.
- Temps de recherche.
- Temps de vérification.

### 6. Tests end-to-end

- Scénario de référence : création org → projet → app → SDK → événement → consultation → intégrité → export.

## Outils

- xUnit pour les tests .NET.
- FluentAssertions pour les assertions.
- Testcontainers pour les tests d'intégration.
- GitHub Actions pour l'exécution CI.

## Statut actuel

- 25 tests unitaires implémentés (Identity, Storage, Query, Ingestion, Integrity).
- Tests d'intégration, contrat et sécurité à implémenter.
