# Chaîne de hachage — ALP

## Principe

Chaque événement d'audit inclut le hash de l'événement précédent, formant une chaîne de hachage. La modification d'un événement est détectable.

## Implémentation

- Algorithme : SHA-256.
- Chaque IntegrityRecord stocke `EventHash` et `PreviousHash`.
- Le `PreviousHash` est le hash de l'événement précédent pour le même projet.

## Vérification

- Recalculer le hash de chaque événement.
- Vérifier que le `PreviousHash` correspond au hash de l'événement précédent.
- Détecter toute rupture de chaîne.

## Limites

Un simple hash chain stocké dans la même base ne suffit pas contre un attaquant avec accès privilégié. D'où l'utilisation de checkpoints signés et d'ancrage externe.
