# Standards API — ALP

## Préfixe

Toutes les API publiques utilisent `/api/v1/`.

## Formats

- JSON pour les échanges.
- ISO 8601 pour les dates.
- UTC pour les horodatages.
- UUID ou identifiants préfixés pour les ressources.
- UTF-8 pour les données textuelles.

## Pagination

Format recommandé :

```json
{
  "items": [],
  "page": 1,
  "pageSize": 50,
  "totalItems": 1250,
  "totalPages": 25
}
```

Pour les recherches à grand volume, une pagination par curseur sera privilégiée.

## Erreurs standardisées

Format recommandé (RFC 9457 - Problem Details) :

```json
{
  "type": "https://alp.example.com/problems/validation",
  "title": "Validation failed",
  "status": 400,
  "detail": "The audit event is invalid.",
  "instance": "/api/v1/audit/events",
  "code": "AUDIT_EVENT_INVALID",
  "traceId": "trace_001"
}
```

## Codes HTTP

| Opération | Succès | Erreurs courantes |
|---|---|---|
| GET (single) | 200 OK | 404 Not Found |
| GET (list) | 200 OK | — |
| POST (create) | 201 Created + Location | 400, 409 |
| PUT (update) | 200 OK | 400, 404 |
| DELETE | 204 No Content | 404, 409 |

## Authentification

- Bearer Token (JWT) pour les utilisateurs.
- Clé d'intégration pour les applications clientes.

## Versionnement

Préfixe `/api/v1/`. Les versions incompatibles créent un nouveau préfixe.

## Documentation

OpenAPI (Swagger) intégré via `AddOpenApi()` (.NET 9+). Document disponible à `/openapi/v1.json`.
