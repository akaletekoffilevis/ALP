# Failure Handling — ALP

## Stratégie de résilience

- **Retry** : avec backoff exponentiel pour les erreurs temporaires.
- **Circuit breaker** : pour les dépendances externes.
- **Dead Letter Queues** : pour les messages en échec définitif.
- **Idempotence** : traitement unique d'un message.
- **Reprise après incident** : conservation des événements en attente, reprise des traitements.
- **Gestion des interruptions du broker** : files durables, messages persistants.
- **Timeout** : par appel, pour éviter les blocages.

## Gestion des erreurs par service

| Service | Erreur | Mesure |
|---|---|---|
| Ingestion | Publication échouée | Pas d'accusé d'acceptation, retry |
| Processing | Traitement échoué | Nack + requeue, Dead Letter Queue |
| Storage | Persistance échouée | Rollback transaction, retry |
| Outbox | Publication échouée | Conservation du message, retry périodique |

## États d'erreur

- Erreurs temporaires : retry automatique.
- Erreurs permanentes : Dead Letter Queue, inspection manuelle.
- Erreurs de validation : rejet explicite avec code d'erreur.

## Reprise

- Les messages Outbox non publiés sont repris par le background service.
- Les messages en Dead Letter Queue sont inspectables et réinjectables.
- Les services sont redémarrables indépendamment.
