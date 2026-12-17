# ADR-0005 — RabbitMQ

**Statut :** Retenue (proposition)
**Date :** Décembre 2026

## Contexte

Les microservices doivent communiquer de manière asynchrone pour découpler réception, traitement et stockage.

## Décision

RabbitMQ pour la communication asynchrone.

## Motivations

- Files durables.
- Routage par topic.
- Accusés de réception (publisher confirms).
- Retry et Dead Letter Queues.
- Découplage des services.

## Conséquences

- Gestion de la cohérence éventuelle.
- Nécessité d'idempotence côté consommateurs.

## Alternatives rejetées

Kafka écarté pour le MVP (complexité opérationnelle supérieure pour le volume cible).

