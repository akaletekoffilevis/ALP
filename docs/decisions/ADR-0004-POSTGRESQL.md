# ADR-0004 — PostgreSQL

**Statut :** Retenue (proposition)
**Date :** Décembre 2026

## Contexte

Choix du système de persistance relationnel initial pour les données transactionnelles.

## Décision

PostgreSQL comme système relationnel initial.

## Motivations

- Transactions ACID.
- Contraintes d'intégrité.
- Indexation avancée.
- Partitionnement.
- Support JSONB pour les payloads.

## Conséquences

- L'ajout de systèmes spécialisés (ClickHouse, stockage objet) dépendra des tests de charge et des besoins réels.
- Versions exactes à figer au démarrage.

## Alternatives rejetées

MySQL et SQL Server écartés au profit de PostgreSQL (JSONB, partitionnement, coût).
