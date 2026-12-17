# Service Communication — ALP

## Communication synchrone (REST)

Utilisée pour :
- Les opérations administratives.
- Les consultations.
- Les vérifications nécessitant une réponse immédiate.
- Les échanges de données de référence.

## Communication asynchrone (RabbitMQ)

Utilisée pour :
- La transmission des événements d'audit.
- Le traitement asynchrone.
- Les notifications internes entre services.
- Les traitements d'archivage.
- Les demandes de génération de rapports.

## Règles

- Les appels synchrones sont réservés aux opérations nécessitant une réponse immédiate.
- Les traitements différés passent par RabbitMQ.
- Les services ne se connaissent pas directement (découplage).
- Les communications REST sont protégées par une identité de service.
- Les événements RabbitMQ sont validés selon leur contrat et leur origine.

## gRPC

gRPC n'est pas obligatoire pour la première version. Il pourra être ajouté si les besoins de communication interne le justifient.
