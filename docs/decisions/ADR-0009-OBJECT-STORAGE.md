# ADR-0009 — Stockage objet

**Statut :** Retenue (proposition)
**Date :** Décembre 2026

## Contexte

Les archives d'audit, exports et preuves d'intégrité nécessitent un stockage objet durable.

## Décision

Utiliser un stockage compatible S3 pour les archives, exports, preuves et checkpoints externes. Object Lock/WORM pour les archives critiques lorsque l'infrastructure le permet.

## Motivations

- Durabilité et scalabilité.
- Séparation du stockage transactionnel (PostgreSQL).

## Conséquences

- Dépendance à un stockage objet (MinIO en dev, S3 en prod).
