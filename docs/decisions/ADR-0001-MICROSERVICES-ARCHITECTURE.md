# ADR-0001 — Architecture microservices

**Statut :** Retenue
**Date :** Décembre 2026

## Contexte

ALP doit collecter, centraliser, traiter, stocker, rechercher et vérifier des journaux d'audit provenant de plusieurs applications, dans des langages variés, avec une évolution indépendante des composants.

## Problème

Comment organiser le système pour permettre déploiement indépendant, évolution ciblée et séparation claire des responsabilités ?

## Options étudiées

1. Monolithe modulaire.
2. Architecture microservices.

## Décision

Adopter une architecture microservices dès le départ.

## Motivations

- Séparation des responsabilités.
- Déploiement indépendant.
- Évolution indépendante.
- Possibilité de mise à l'échelle ciblée.

## Conséquences

- Complexité opérationnelle plus élevée.
- Besoin de contrats stables.
- Gestion des communications distribuées.
- Gestion de la cohérence éventuelle.

## Alternatives rejetées

Le monolithe modulaire a été rejeté car il ne permet pas l'évolution et la mise à l'échelle ciblées requises par le produit.

