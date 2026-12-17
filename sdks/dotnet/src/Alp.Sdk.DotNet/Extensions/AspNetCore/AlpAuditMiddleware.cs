using Alp.Sdk.DotNet.Core;
using Alp.Sdk.DotNet.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Alp.Sdk.DotNet.Extensions.AspNetCore;

public class AlpAuditMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IAlpAuditClient _client;
    private readonly AlpOptions _options;

    public AlpAuditMiddleware(RequestDelegate next, IAlpAuditClient client, AlpOptions options)
    {
        _next = next;
        _client = client;
        _options = options;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var start = DateTimeOffset.UtcNow;
        await _next(context);

        if (!_options.CaptureAuthentication) return;

        var evt = new AuditEvent
        {
            Source = _options.ProjectId,
            Type = "alp.audit.http.request",
            Subject = context.Request.Path,
            Data = new AuditEventData
            {
                Action = new ActionInfo { Name = $"HTTP_{context.Request.Method}", Category = "SYSTEM_ACTION" },
                Actor = context.User.Identity?.IsAuthenticated == true
                    ? new ActorInfo { Id = context.User.Identity.Name ?? "anonymous", Type = "HUMAN" }
                    : new ActorInfo { Id = "anonymous", Type = "ANONYMOUS" },
                Outcome = context.Response.StatusCode < 400 ? "SUCCESS" : "FAILURE",
                Severity = context.Response.StatusCode >= 500 ? "HIGH" : "LOW"
            }
        };
        await _client.LogAsync(evt);
    }
}

public static class AlpMiddlewareExtensions
{
    public static IApplicationBuilder UseAlpAudit(this IApplicationBuilder app) =>
        app.UseMiddleware<AlpAuditMiddleware>();
}