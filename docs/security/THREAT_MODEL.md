# Modèle de menace — ALP

## Menaces et mesures

| Menace | Conséquence | Mesure |
|---|---|---|
| Clé API compromise | Usurpation de source | Révocation, rotation, quotas |
| Falsification d'événements | Perte de confiance | Authentification des sources, provenance |
| Suppression de preuves | Historique incomplet | Append-only, archives protégées, checkpoints |
| Modification d'ancienne donnée | Chronologie trompeuse | Hash, signature, vérification |
| Accès entre tenants | Fuite de données | Isolation et autorisation systématique |
| Rejeu de messages | Doublons | Idempotence, déduplication |
| Fuite de données sensibles | Violation de confidentialité | Minimisation, masquage |
| Indisponibilité RabbitMQ | Perte d'événements | Files durables, reprise |
| Abus d'export | Fuite de données | Permissions, quotas, méta-audit |
| Perte des clés crypto | Impossibilité de vérifier | Sauvegarde sécurisée, rotation |

## Principes

- Sécurité conçue dans chaque microservice.
- Aucune confiance implicite dans le réseau interne.
- Validation stricte des entrées.
- Minimisation des données collectées.
