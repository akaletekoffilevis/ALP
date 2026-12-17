# SDK .NET — ALP

## Installation

```bash
dotnet add package Alp.Sdk.DotNet
```

## Configuration

```csharp
builder.Services.AddAlp(options =>
{
    options.Endpoint = "https://alp.example.com";
    options.ApiKey = configuration["ALP:ApiKey"];
    options.ProjectId = "project_001";
    options.Environment = "production";
    options.CaptureAuthentication = true;
    options.CaptureEntityChanges = true;
    options.MaskSensitiveData = true;
    options.BatchSize = 50;
    options.FlushIntervalMs = 5000;
    options.MaxRetries = 3;
});
```

## Middleware

```csharp
app.UseAlpAudit();
```

## Enregistrement explicite

```csharp
await audit.LogAsync(new AuditEvent
{
    Action = "Invoice.Approved",
    ResourceType = "Invoice",
    ResourceId = invoice.Id,
    Outcome = "SUCCESS"
});
```

## Intercepteur EF Core

```csharp
services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(connectionString);
    options.AddAlpInterceptor(sp);
});
```

## Fonctionnalités

- Initialisation centralisée.
- Configuration de l'endpoint.
- Authentification par clé API.
- Enregistrement explicite d'événements.
- Capture automatique (middleware + intercepteur EF Core).
- Transmission par lots.
- File locale en mémoire.
- Retry avec backoff exponentiel.
- Masquage des champs sensibles.
- Arrêt propre et vidage de la file (Dispose/Flush).

## Statut

Implémenté et compilé. Tests à ajouter.
