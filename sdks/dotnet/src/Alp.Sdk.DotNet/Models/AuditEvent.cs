using System.Text.Json.Serialization;

namespace Alp.Sdk.DotNet.Models;

public class AuditEvent
{
    [JsonPropertyName("specversion")]
    public string SpecVersion { get; set; } = "1.0";

    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("source")]
    public string Source { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = "alp.audit.entity.updated";

    [JsonPropertyName("subject")]
    public string? Subject { get; set; }

    [JsonPropertyName("time")]
    public DateTimeOffset Time { get; set; } = DateTimeOffset.UtcNow;

    [JsonPropertyName("datacontenttype")]
    public string DataContentType { get; set; } = "application/json";

    [JsonPropertyName("data")]
    public AuditEventData Data { get; set; } = new();
}

public class AuditEventData
{
    [JsonPropertyName("schemaVersion")]
    public string SchemaVersion { get; set; } = "1.0";

    [JsonPropertyName("actor")]
    public ActorInfo? Actor { get; set; }

    [JsonPropertyName("action")]
    public ActionInfo Action { get; set; } = new();

    [JsonPropertyName("resource")]
    public ResourceInfo? Resource { get; set; }

    [JsonPropertyName("changes")]
    public Dictionary<string, ChangeInfo>? Changes { get; set; }

    [JsonPropertyName("outcome")]
    public string Outcome { get; set; } = "SUCCESS";

    [JsonPropertyName("severity")]
    public string? Severity { get; set; }

    [JsonPropertyName("correlationId")]
    public string? CorrelationId { get; set; }

    [JsonPropertyName("causationId")]
    public string? CausationId { get; set; }
}

public class ActorInfo
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = "HUMAN";

    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }
}

public class ActionInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("category")]
    public string Category { get; set; } = "DATA_CHANGE";
}

public class ResourceInfo
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class ChangeInfo
{
    [JsonPropertyName("field")]
    public string? Field { get; set; }

    [JsonPropertyName("operation")]
    public string Operation { get; set; } = "REPLACE";

    [JsonPropertyName("old")]
    public object? Old { get; set; }

    [JsonPropertyName("new")]
    public object? New { get; set; }
}