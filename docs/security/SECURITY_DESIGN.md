# Security Design — ALP

## Vue d'ensemble

La sécurité est conçue dans chaque microservice. Aucune confiance implicite dans le réseau interne.

## Authentification

- OAuth 2.0 / OpenID Connect pour les utilisateurs.
- Clés d'intégration pour les applications clientes.
- Jetons JWT signés (HMAC-SHA256).

## Autorisation

- RBAC avec permissions granulaires.
- Contrôle d'accès par organisation et par projet.
- Vérification côté serveur à chaque requête.

## Isolation

- Isolation des tenants dans les API, les services et les requêtes de stockage.
- Un utilisateur ne peut pas consulter les événements d'une autre organisation.

## Chiffrement

- TLS pour les communications externes.
- Chiffrement au repos (production).
- Gestion des clés via KMS.

## Intégrité

- Empreintes SHA-256 + chaînes de hachage.
- Merkle trees + signatures HMAC.
- Checkpoints indépendants.
- Vérification à la demande.

## Masquage

- Champs sensibles masqués avant persistance.
- Configurable par politique.

## Méta-audit

- ALP audite ses propres opérations sensibles.
- Événements de méta-audit avec les mêmes garanties.
- Protection contre les boucles infinies.

## Voir aussi

- `docs/security/THREAT_MODEL.md`
- `docs/security/TENANT_ISOLATION.md`
- `docs/security/ACCESS_CONTROL.md`
- `docs/security/META_AUDIT.md`
