# Chiffrement — ALP

## Communications

- TLS pour toutes les communications externes (HTTPS).
- TLS entre services lorsque l'environnement l'exige.

## Données au repos

- Chiffrement des bases de données (PostgreSQL).
- Chiffrement des volumes Docker.
- Protection des secrets.

## Gestion des clés

- Clés cryptographiques gérées par un KMS (Key Vault, AWS KMS).
- Rotation des clés.
- Sauvegarde sécurisée.

## Implémentation

- En développement : pas de chiffrement au repos (simplicité).
- En production : chiffrement obligatoire.
- Les secrets sont injectés via des variables d'environnement ou un gestionnaire de secrets.
