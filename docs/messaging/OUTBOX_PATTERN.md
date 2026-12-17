# Transactional Outbox — ALP

## Principe

Quand un service doit modifier sa base et publier un message, il enregistre les deux opérations dans une même transaction locale :

1. Enregistrer les données métier du service.
2. Enregistrer le message dans `outbox_messages`.
3. Valider la transaction.
4. Publier le message depuis un processus indépendant (background service).
5. Marquer le message comme publié après confirmation (publisher confirm).

## Avantages

- Évite les incohérences entre transaction PostgreSQL et publication RabbitMQ.
- Assure la reprise après panne.
- Garantit une publication contrôlée.

## Implémentation

- Ingestion Service : `OutboxPublisher` (toutes les 2 secondes).
- Storage Service : `StorageOutboxPublisher` (toutes les 2 secondes).
- Processing Service : publication directe (pas d'outbox, consommateur).

## Reprise

Le système peut reprendre les messages Outbox non publiés après une panne. Les messages PENDING sont republiés au prochain cycle.
