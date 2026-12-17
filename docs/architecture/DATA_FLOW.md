# Data Flow — ALP

## Flux d'un événement d'audit

1. **Application cliente** effectue une action métier.
2. **SDK ALP** capture ou reçoit l'action.
3. **Construction** de l'événement normalisé (format CloudEvents + données ALP).
4. **Transmission HTTPS** vers ALP.
5. **API Gateway** reçoit et route la requête.
6. **Ingestion Service** authentifie, valide, publie dans RabbitMQ (Outbox).
7. **Accusé de réception** 202 Accepted (ne signifie pas persisté).
8. **Processing Service** consomme, normalise, masque, déduplique.
9. **Storage Service** persiste dans PostgreSQL (transaction + Outbox).
10. **Publication** `audit.event.persisted`.
11. **Query Service** construit la projection de recherche.
12. **Integrity Service** calcule l'empreinte et le checkpoint.
13. **Consultation** dans le Dashboard.

## États d'un événement

DETECTED → QUEUED → TRANSMITTED → RECEIVED → ACCEPTED → PROCESSED → PERSISTED → VERIFIED → ARCHIVED

## Cohérence éventuelle

Le Query Service reçoit les événements de manière asynchrone. Il existe un délai possible entre la persistance dans Storage et l'apparition dans les résultats de recherche. L'interface doit signaler cet état.
