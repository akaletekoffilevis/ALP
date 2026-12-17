# Cas d'utilisation — ALP

## Acteurs

- Développeur
- Administrateur
- Auditeur
- Application cliente
- Service Account

## Scénarios principaux

1. **Envoi d'un événement d'audit** : une application cliente envoie un événement via SDK ou API.
2. **Recherche d'événements** : un auditeur recherche par acteur, action, ressource, période.
3. **Consultation de l'historique d'une ressource** : reconstitution chronologique des modifications.
4. **Vérification d'intégrité** : vérification cryptographique d'un événement ou d'un lot.
5. **Export de journaux** : génération d'un export CSV/JSON/PDF avec preuves.
6. **Gestion des organisations** : création, modification, membres, rôles.
7. **Configuration des politiques** : règles de collecte, masquage, rétention.
8. **Administration** : gestion des utilisateurs, rôles, clés API.
9. **Corrélation** : reconstitution des événements liés à une opération métier.
10. **Méta-audit** : audit des opérations sensibles sur ALP.
