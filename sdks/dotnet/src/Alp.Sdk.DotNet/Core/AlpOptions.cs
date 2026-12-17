namespace Alp.Sdk.DotNet.Core;

public class AlpOptions
{
    public string Endpoint { get; set; } = "http://localhost:5000";
    public string? ApiKey { get; set; }
    public string ProjectId { get; set; } = string.Empty;
    public string Environment { get; set; } = "development";
    public bool CaptureAuthentication { get; set; } = true;
    public bool CaptureEntityChanges { get; set; } = true;
    public bool MaskSensitiveData { get; set; } = true;
    public int BatchSize { get; set; } = 50;
    public int FlushIntervalMs { get; set; } = 5000;
    public int MaxRetries { get; set; } = 3;
    public int TimeoutMs { get; set; } = 10000;
    public List<string> SensitiveFields { get; set; } = new() { "password", "accessToken", "secret", "token", "apiKey" };
}