# ADR-0006 — Clean Architecture

**Statut :** Retenue
**Date :** Décembre 2026

## Contexte

Chaque microservice doit avoir une architecture interne cohérente et testable.

## Décision

Adopter Clean Architecture (Domain / Application / Infrastructure / Presentation) dans chaque service, avec règle de dépendance stricte (Domain ne dépend d'aucune couche externe).

## Motivations

- Séparation des responsabilités.
- Testabilité.
- Indépendance de l'infrastructure.

## Conséquences

- Plus de projets par service.
- Discipline de dépendances à respecter (vérifiée en CI).
