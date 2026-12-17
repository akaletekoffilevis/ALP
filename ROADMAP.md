# Feuille de route — ALP

## Phases

| Phase | Livrables | Statut |
|---|---|---|
| 0 — Fondations | Dépôt, ADR, contrats, conventions | ✅ En cours |
| 1 — Identité et projets | Identity, Tenant, Gateway | 🔄 En cours |
| 2 — Collecte | Ingestion, API, validation | ⏳ À venir |
| 3 — Traitement | RabbitMQ, Processing, Outbox | ⏳ À venir |
| 4 — Conservation | Audit Storage, PostgreSQL | ⏳ À venir |
| 5 — Consultation | Query, API de recherche, interface | ⏳ À venir |
| 6 — Intégrité | Hash, signatures, checkpoints | ⏳ À venir |
| 7 — Politiques | Policy, masquage, rétention | ⏳ À venir |
| 8 — SDK | .NET, JavaScript, PHP, Python | ⏳ À venir |
| 9 — Durcissement | Sécurité, tests, archives, déploiement | ⏳ À venir |

## Jalons

- **Jalon 1** : Infrastructure opérationnelle.
- **Jalon 2** : Gestion des organisations.
- **Jalon 3** : Pipeline d'audit opérationnel.
- **Jalon 4** : Consultation opérationnelle.
- **Jalon 5** : Intégrité opérationnelle.
- **Jalon 6** : Produit exploitable (v1.0).

## MVP

La v1.0 exploitable comprend : Identity, Tenant, Gateway, Ingestion, Processing, Storage, Query, RabbitMQ, SDK .NET, Console Web. Integrity et Policy progressifs mais prévus dès la conception.

## Évolutions futures

SDK supplémentaires, archivage immuable, fédération, recherche à grande échelle, etc. Voir section 24 du cahier des charges.
