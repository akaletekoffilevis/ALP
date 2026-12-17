# Architecture des SDK — ALP

## Contrat fonctionnel commun

Chaque SDK partage un contrat fonctionnel commun :

- Initialisation centralisée.
- Configuration de l'endpoint.
- Authentification auprès d'ALP.
- Enregistrement explicite d'événements.
- Capture automatique des événements compatibles.
- Transmission en lots.
- Mise en file d'attente locale.
- Retry avec backoff.
- Gestion des erreurs de transmission.
- Gestion des identifiants de corrélation.
- Masquage des champs sensibles.
- Arrêt propre et vidage de la file.
- Configuration par environnement.

## Structure indicative (.NET)

```
Alp.Sdk.DotNet/
├── Core/ (AlpClient, AlpOptions, IAlpAuditClient)
├── Transport/ (HttpTransport, BatchSender, RetryPolicy)
├── Buffering/ (EventBuffer, LocalQueue)
├── Security/ (CredentialProvider, RedactionEngine)
├── Extensions/ (AspNetCore, EntityFrameworkCore)
└── Models/ (AuditEvent, etc.)
```

## Interfaces communes

```csharp
public interface IAlpAuditClient
{
    Task<AuditResult> LogAsync(AuditEvent auditEvent, CancellationToken ct = default);
    Task<BatchAuditResult> LogBatchAsync(IEnumerable<AuditEvent> events, CancellationToken ct = default);
    Task FlushAsync(CancellationToken ct = default);
}
```

## Langages prioritaires

1. C# / .NET ✅ (implémenté)
2. JavaScript / TypeScript (MVP)
3. Python (MVP)
4. PHP (à faire)
5. Java (à faire)
6. Go (à faire)
7. Rust (à faire)
8. Flutter / Dart (à faire)
