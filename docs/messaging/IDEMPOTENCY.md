# Idempotence — ALP

## Principe

Chaque consommateur RabbitMQ conserve les identifiants des messages déjà traités. Une contrainte unique sur (consumer_name, message_id) permet d'éviter le traitement logique répété.

## Implémentation

- Table `processed_messages` (consumer_name, message_id, processed_at).
- Contrainte unique sur (consumer_name, message_id).
- Vérification avant traitement dans chaque consumer.

## Ingestion

- Table `idempotency_keys` (application_id, event_id) avec contrainte unique.
- Vérification avant acceptation.

## Avantages

- Évite les doublons logiques.
- Permet la reprise après incident sans duplication.
- Compatible avec la livraison at-least-once.
