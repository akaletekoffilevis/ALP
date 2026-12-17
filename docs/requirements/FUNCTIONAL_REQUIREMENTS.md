# Exigences fonctionnelles — ALP

## Collecte

- Réception d'événements individuels et par lots.
- Validation du schéma.
- Authentification de la source.
- Vérification de l'organisation et du projet.
- Contrôle des tailles et volumes.
- Détection des doublons.
- Publication durable dans RabbitMQ.
- Accusé de réception précis.

## Traitement

- Normalisation des événements.
- Enrichissement avec les informations disponibles.
- Classification.
- Application des règles de masquage.
- Détection des doublons.
- Vérification des métadonnées.
- Gestion des identifiants de corrélation.

## Stockage

- Enregistrement durable.
- Indexation des informations utiles.
- Partitionnement temporel.
- Gestion de la rétention.
- Append-only (pas de modification silencieuse).

## Consultation

- Recherche multicritère.
- Pagination.
- Filtrage temporel.
- Consultation détaillée.
- Historique d'une ressource.
- Historique d'un utilisateur.
- Recherche par corrélation.

## Intégrité

- Calcul d'empreintes cryptographiques.
- Construction de chaînes de hachage ou Merkle trees.
- Signature des checkpoints.
- Vérification de l'intégrité.
- Production de preuves vérifiables.

## Administration

- Gestion des organisations.
- Gestion des projets et applications.
- Gestion des environnements.
- Gestion des utilisateurs et rôles.
- Gestion des clés API.
- Gestion des politiques.

## Rapports

- Rapports d'activité.
- Rapports par utilisateur, application, période.
- Export CSV, JSON, PDF.
- Rapports signés avec preuves.
