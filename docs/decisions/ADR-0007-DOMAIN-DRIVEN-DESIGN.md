# ADR-0007 — Domain-Driven Design

**Statut :** Retenue
**Date :** Décembre 2026

## Contexte

Les frontières métier des microservices doivent être claires et stables.

## Décision

Appliquer les principes DDD (bounded contexts, agrégats, entités, value objects) pour définir les frontières des services et les modèles métier.

## Motivations

- Alignement avec le domaine (audit logs).
- Frontières stables.
- Langage ubiquitaire partagé.

## Conséquences

- Effort de modélisation initial.
- Documentation des bounded contexts.
