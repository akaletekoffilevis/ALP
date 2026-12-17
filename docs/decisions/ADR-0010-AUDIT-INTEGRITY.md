# ADR-0010 — Intégrité des audits

**Statut :** Retenue
**Date :** Décembre 2026

## Contexte

Les journaux d'audit doivent être protégés contre les modifications non autorisées et vérifiables.

## Décision

Combiner empreintes cryptographiques (SHA-256), Merkle trees, signatures numériques et checkpoints indépendants (stockés hors de la base principale, idéalement avec ancrage externe / Object Lock).

## Motivations

- Détection des altérations.
- Vérification indépendante.
- Protection des preuves.

Un simple hash stocké dans la même base que les événements n'est pas considéré comme une garantie suffisante.

## Conséquences

- Gestion des clés (KMS).
- Canonicalisation stricte des événements pour des empreintes reproductibles.
