# Feuille de route — ALP

## Phases

| Phase | Livrables | Statut |
|---|---|---|
| 0 — Fondations | Dépôt, ADR (11), contrats (JSON Schema + OpenAPI), conventions, CI/CD | ✅ Terminée |
| 1 — Identité et projets | Identity, Tenant, Gateway | ✅ Terminée |
| 2 — Collecte | Ingestion, API, validation | ✅ Terminée |
| 3 — Traitement | RabbitMQ, Processing, Outbox | ✅ Terminée |
| 4 — Conservation | Audit Storage, PostgreSQL | ✅ Terminée |
| 5 — Consultation | Query, API de recherche, interface | ✅ Terminée |
| 6 — Intégrité | Hash, signatures, checkpoints | ✅ Terminée |
| 7 — Politiques | Policy, masquage, rétention | ✅ Terminée |
| 8 — SDK | .NET SDK (client, middleware, EF interceptor) | ✅ Terminée |
| 9 — Durcissement | Tests, documentation, déploiement | 🔄 En cours |

## Jalons

- **Jalon 1** : Infrastructure opérationnelle. ✅
- **Jalon 2** : Gestion des organisations. ✅
- **Jalon 3** : Pipeline d'audit opérationnel. ✅
- **Jalon 4** : Consultation opérationnelle. ✅
- **Jalon 5** : Intégrité opérationnelle. ✅
- **Jalon 6** : Produit exploitable (v1.0). 🔄 En cours

## MVP

La v1.0 exploitable comprend : Identity, Tenant, Gateway, Ingestion, Processing, Storage, Query, Integrity, Policy, Reporting, RabbitMQ, SDK .NET, Console Web. Integrity et Policy progressifs mais prévus dès la conception.

## Évolutions futures

SDK supplémentaires (JS, Python, PHP, Java, Go, Rust, Flutter), archivage immuable, fédération, recherche à grande échelle, etc. Voir section 24 du cahier des charges.
