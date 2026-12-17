# Architecture de sécurité — ALP

## Authentification

- OAuth 2.0 / OpenID Connect pour les utilisateurs (Identity Service).
- Clés d'intégration (API keys) pour les applications clientes.
- Jetons JWT signés (HMAC-SHA256), durée 2h.
- MFA pour les comptes privilégiés (à implémenter).

## Autorisation

- RBAC (Role-Based Access Control).
- Permissions granulaires (tenant.read, project.create, audit.events.read, etc.).
- Contrôle d'accès par organisation et par projet.

## Isolation des tenants

- Chaque événement associé à un `tenant_id`.
- Chaque requête de consultation filtre par tenant.
- Isolation appliquée dans les API, les services métier et les requêtes de stockage.

## Protection des communications

- HTTPS/TLS pour toutes les communications externes.
- Secrets hors du code source (User Secrets en dev, Key Vault/KMS en prod).
- Rotation des clés et jetons.

## Protection des événements

- Écriture append-only au niveau applicatif.
- Empreintes SHA-256 + chaînes de hachage.
- Checkpoints signés (HMAC-SHA256).
- Méta-audit des opérations sensibles.

## Masquage des données

- Champs sensibles masqués avant persistance (password, accessToken, secret, token).
- Configurable par politique (Policy Service).

## Gestion des secrets

- Clés API stockées sous forme de hash.
- Mots de passe hachés (BCrypt).
- Secrets injectés via variables d'environnement.

## Voir aussi

- `docs/security/THREAT_MODEL.md`
- `docs/security/TENANT_ISOLATION.md`
- `docs/security/API_KEY_MANAGEMENT.md`
- `docs/security/META_AUDIT.md`
