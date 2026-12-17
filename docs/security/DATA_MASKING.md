# Masquage des données — ALP

## Principe

Les données sensibles sont masquées ou exclues selon les politiques définies avant la persistance.

## Champs masqués par défaut

- password
- accessToken
- secret
- token
- apiKey
- creditCard

## Configuration

Configurable par politique (Policy Service) :
- `MaskSensitiveFields` : activer/désactiver le masquage.
- `RedactedFields` : liste des champs à masquer (séparés par des virgules).

## Application

- Le masquage est appliqué dans le Processing Service.
- Les anciennes et nouvelles valeurs sont limitées aux champs autorisés.
- Les champs sensibles sont remplacés par "***".

## Vérification

- Tests de masquage des données.
- Audit des politiques de masquage.
