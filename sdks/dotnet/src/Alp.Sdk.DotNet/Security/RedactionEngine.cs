using Alp.Sdk.DotNet.Core;
using System.Text.Json;

namespace Alp.Sdk.DotNet.Security;

public class RedactionEngine
{
    private readonly AlpOptions _options;
    private readonly HashSet<string> _sensitive;

    public RedactionEngine(AlpOptions options)
    {
        _options = options;
        _sensitive = new HashSet<string>(options.SensitiveFields, StringComparer.OrdinalIgnoreCase);
    }

    public void Redact(Alp.Sdk.DotNet.Models.AuditEvent evt)
    {
        if (evt.Data.Changes is null) return;
        foreach (var key in evt.Data.Changes.Keys.ToList())
        {
            if (_sensitive.Contains(key))
            {
                evt.Data.Changes[key].Old = "***";
                evt.Data.Changes[key].New = "***";
            }
        }
    }
}