# Isolation des tenants — ALP

## Principe

Un utilisateur ne doit jamais pouvoir consulter les événements d'une organisation à laquelle il n'a pas accès.

## Application

- **API** : chaque requête filtre par tenant_id.
- **Services métier** : vérification des permissions par organisation.
- **Stockage** : isolation logique par tenant_id dans les requêtes.
- **RabbitMQ** : les messages incluent le tenant_id.

## Vérification

- Tests d'isolation entre organisations.
- Revue de code pour les requêtes sans filtre tenant.
- Audit des accès.

## Mesures

- RBAC par organisation.
- Contrôle d'accès par projet.
- Journalisation des accès sensibles.
- Tests automatisés d'isolation.
