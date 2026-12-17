# ADR-0003 — Backend C# / ASP.NET Core

**Statut :** Retenue
**Date :** Décembre 2026

## Contexte

Le backend ALP doit être implémenté avec une technologie adaptée aux API et services, avec typage fort.

## Décision

Utiliser C# et ASP.NET Core pour les services backend initiaux.

## Motivations

- Architecture adaptée aux API et aux services.
- Typage fort.
- Écosystème mature.
- Possibilité de développer les SDK .NET en parallèle.

## Conséquences

- Les SDK des autres langages restent indépendants du backend.
- Nécessité de maintenir les contrats indépendants du langage.

## Alternatives rejetées

Autres stacks (Node, Java, Go) rejetées pour la v1 afin de concentrer l'effort et capitaliser sur l'écosystème .NET.
