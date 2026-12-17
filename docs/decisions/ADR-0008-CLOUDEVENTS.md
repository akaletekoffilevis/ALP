# ADR-0008 — CloudEvents

**Statut :** Retenue (proposition)
**Date :** Décembre 2026

## Contexte

Les SDK multi-langages doivent produire des événements compatibles avec un contrat commun, indépendant de la technologie cliente.

## Décision

Utiliser CloudEvents comme enveloppe standard et un schéma ALP versionné (JSON Schema) pour le contenu métier d'audit.

## Motivations

- Interopérabilité.
- Versionnement.
- Indépendance du langage.
- Normalisation.

## Conséquences

- Nécessité de versionner les schémas.
- Tests de compatibilité SDK/serveur.
