using Alp.Sdk.DotNet.Core;
using Alp.Sdk.DotNet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace Alp.Sdk.DotNet.Extensions.EntityFrameworkCore;

public class AlpAuditInterceptor : SaveChangesInterceptor
{
    private readonly IAlpAuditClient _client;
    private readonly AlpOptions _options;

    public AlpAuditInterceptor(IAlpAuditClient client, AlpOptions options)
    {
        _client = client;
        _options = options;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (!_options.CaptureEntityChanges || eventData.Context is null) return result;

        var entries = eventData.Context.ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted)
            .ToList();

        foreach (var entry in entries)
        {
            var actionName = entry.State switch
            {
                EntityState.Added => $"{entry.Entity.GetType().Name}.Created",
                EntityState.Modified => $"{entry.Entity.GetType().Name}.Updated",
                EntityState.Deleted => $"{entry.Entity.GetType().Name}.Deleted",
                _ => $"{entry.Entity.GetType().Name}.Changed"
            };

            var changes = new Dictionary<string, ChangeInfo>();
            if (entry.State == EntityState.Modified)
            {
                foreach (var prop in entry.Properties.Where(p => p.IsModified))
                {
                    if (_options.SensitiveFields.Contains(prop.Metadata.Name)) continue;
                    changes[prop.Metadata.Name] = new ChangeInfo
                    {
                        Field = prop.Metadata.Name,
                        Operation = "REPLACE",
                        Old = prop.OriginalValue,
                        New = prop.CurrentValue
                    };
                }
            }

            var evt = new AuditEvent
            {
                Source = _options.ProjectId,
                Type = "alp.audit.entity.changed",
                Subject = $"{entry.Entity.GetType().Name}/{entry.Property("Id")?.CurrentValue}",
                Data = new AuditEventData
                {
                    Action = new ActionInfo { Name = actionName, Category = "DATA_CHANGE" },
                    Resource = new ResourceInfo { Type = entry.Entity.GetType().Name, Id = entry.Property("Id")?.CurrentValue?.ToString() ?? "" },
                    Changes = changes.Count > 0 ? changes : null,
                    Outcome = "SUCCESS"
                }
            };

            await _client.LogAsync(evt, cancellationToken);
        }

        return result;
    }
}

public static class AlpEfCoreExtensions
{
    public static DbContextOptionsBuilder AddAlpInterceptor(this DbContextOptionsBuilder options, IServiceProvider sp)
    {
        var client = sp.GetRequiredService<IAlpAuditClient>();
        var opts = sp.GetRequiredService<AlpOptions>();
        return options.AddInterceptors(new AlpAuditInterceptor(client, opts));
    }
}