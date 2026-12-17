# Checkpoints — ALP

## Principe

Les checkpoints sont des points de contrôle cryptographiques créés périodiquement. Chaque checkpoint contient une racine Merkle et une signature.

## Création

- Tous les 10 événements par projet.
- Racine Merkle calculée sur les hashes des événements.
- Signature HMAC-SHA256 avec la clé de signature.

## Stockage

- Table `integrity_checkpoints`.
- Stockage indépendant de la base principale (à terme, stockage externe / Object Lock).

## Vérification

- Recalculer la racine Merkle.
- Vérifier la signature.
- Comparer avec le checkpoint stocké.

## Ancrage externe

Pour une protection maximale, les checkpoints peuvent être ancrés dans un système externe (blockchain, TSA, stockage immuable).
