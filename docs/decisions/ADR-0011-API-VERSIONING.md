# ADR-0011 — Versionnement API

**Statut :** Retenue
**Date :** Décembre 2026

## Contexte

Les API et contrats d'événements évoluent dans le temps et doivent rester compatibles avec les SDK déployés.

## Décision

Versionnement dans le chemin (/api/v1/) pour les API REST. Versionnement sémantique (MAJOR.MINOR.PATCH) pour les schémas d'événements. Changements incompatibles = nouvelle version majeure.

## Motivations

- Stabilité pour les clients.
- Coexistence de plusieurs versions pendant la transition.

## Conséquences

- Nécessité de maintenir plusieurs versions temporairement.
- Tests de compatibilité dans la CI.
