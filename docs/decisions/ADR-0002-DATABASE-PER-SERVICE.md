# ADR-0002 — Database per Service

**Statut :** Retenue
**Date :** Décembre 2026

## Contexte

Les microservices doivent rester autonomes et ne pas partager d'état mutable directement.

## Problème

Comment partager les données entre services sans créer de couplage fort ?

## Options étudiées

1. Base de données partagée unique.
2. Database per Service (base logique indépendante par service).

## Décision

Chaque microservice possède sa propre base de données logique. Aucun service n'accède directement à la base d'un autre ; les échanges passent par API ou événements.

## Motivations

- Isolation des données et des schémas.
- Propriété claire des entités.
- Évolution indépendante des schémas.

## Conséquences

- Nécessité de synchroniser via événements (projections).
- Cohérence éventuelle à gérer.
- Plusieurs bases à administrer (peuvent partager une instance PostgreSQL au début).

## Alternatives rejetées

La base partagée a été rejetée car elle crée un couplage fort et empêche l'évolution indépendante.
