# Stockage objet — ALP

## Utilisation

Stockage compatible S3 pour :
- Archives d'audit.
- Exports signés.
- Preuves d'intégrité.
- Checkpoints externes.
- Rapports de vérification.

## Technologie

- **Dev** : MinIO.
- **Prod** : AWS S3, Azure Blob, ou équivalent.

## Configuration

```yaml
OBJECT_STORAGE_ENDPOINT=http://object-storage:9000
```

## Archivage immuable

Pour les archives critiques, utiliser Object Lock / WORM lorsque l'infrastructure le permet.
