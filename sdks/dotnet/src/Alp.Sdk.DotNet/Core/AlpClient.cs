using Alp.Sdk.DotNet.Buffering;
using Alp.Sdk.DotNet.Security;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Alp.Sdk.DotNet.Core;

public class AlpClient : IAlpAuditClient, IDisposable
{
    private readonly AlpOptions _options;
    private readonly HttpClient _http;
    private readonly EventBuffer _buffer;
    private readonly RedactionEngine _redaction;
    private readonly Timer _flushTimer;
    private bool _disposed;

    public AlpClient(AlpOptions options)
    {
        _options = options;
        _http = new HttpClient { BaseAddress = new Uri(options.Endpoint.TrimEnd('/') + "/"), Timeout = TimeSpan.FromMilliseconds(options.TimeoutMs) };
        if (!string.IsNullOrEmpty(options.ApiKey))
            _http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", options.ApiKey);
        _redaction = new RedactionEngine(options);
        _buffer = new EventBuffer(options.BatchSize);
        _flushTimer = new Timer(async _ => await FlushAsync(), null, options.FlushIntervalMs, options.FlushIntervalMs);
    }

    public async Task<AuditResult> LogAsync(Models.AuditEvent auditEvent, CancellationToken cancellationToken = default)
    {
        if (_options.MaskSensitiveData) _redaction.Redact(auditEvent);
        _buffer.Enqueue(auditEvent);
        if (_buffer.Count >= _options.BatchSize)
            await FlushAsync(cancellationToken);
        return new AuditResult(true, null, auditEvent.Id, null);
    }

    public async Task<BatchAuditResult> LogBatchAsync(IEnumerable<Models.AuditEvent> events, CancellationToken cancellationToken = default)
    {
        var list = events.ToList();
        if (_options.MaskSensitiveData)
            foreach (var e in list) _redaction.Redact(e);

        var results = new List<AuditResult>();
        int accepted = 0, rejected = 0;

        // Send in batches
        for (int i = 0; i < list.Count; i += _options.BatchSize)
        {
            var batch = list.Skip(i).Take(_options.BatchSize).ToList();
            var payload = new { events = batch };
            try
            {
                var resp = await _http.PostAsJsonAsync("api/v1/audit/events/batch", payload, cancellationToken);
                if (resp.IsSuccessStatusCode)
                {
                    accepted += batch.Count;
                    foreach (var e in batch) results.Add(new AuditResult(true, null, e.Id, null));
                }
                else
                {
                    rejected += batch.Count;
                    foreach (var e in batch) results.Add(new AuditResult(false, null, e.Id, $"HTTP {(int)resp.StatusCode}"));
                }
            }
            catch (Exception ex)
            {
                rejected += batch.Count;
                foreach (var e in batch) results.Add(new AuditResult(false, null, e.Id, ex.Message));
            }
        }
        return new BatchAuditResult(accepted, rejected, results);
    }

    public async Task FlushAsync(CancellationToken cancellationToken = default)
    {
        var events = _buffer.DequeueAll();
        if (events.Count == 0) return;

        if (_options.MaskSensitiveData)
            foreach (var e in events) _redaction.Redact(e);

        var payload = new { events };
        for (int attempt = 0; attempt <= _options.MaxRetries; attempt++)
        {
            try
            {
                var resp = await _http.PostAsJsonAsync("api/v1/audit/events/batch", payload, cancellationToken);
                if (resp.IsSuccessStatusCode) return;
                if (attempt == _options.MaxRetries) throw new HttpRequestException($"Flush failed: {(int)resp.StatusCode}");
            }
            catch (Exception) when (attempt < _options.MaxRetries)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(100 * Math.Pow(2, attempt)), cancellationToken);
            }
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _flushTimer.Dispose();
        try { FlushAsync().GetAwaiter().GetResult(); } catch { }
        _http.Dispose();
    }
}