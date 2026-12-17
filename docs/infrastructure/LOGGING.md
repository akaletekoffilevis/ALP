# Logging — ALP

## Principe

Logging structuré avec `Microsoft.Extensions.Logging`. Niveau configurable via `ALP_LOG_LEVEL`.

## Séparation

- **Logs techniques** : pour le diagnostic et l'exploitation.
- **Audit logs** : événements d'audit des applications clientes (stockés dans ALP).

Les logs techniques ne remplacent pas les événements d'audit.

## Niveaux

- `Information` : par défaut.
- `Debug` : développement.
- `Warning` : avertissements.
- `Error` : erreurs.

## Configuration

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```
