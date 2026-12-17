using Alp.Sdk.DotNet.Core;
using Alp.Sdk.DotNet.Models;

// Configuration ALP
var options = new AlpOptions
{
    Endpoint = "http://localhost:5000",
    ApiKey = "your-api-key",
    ProjectId = "your-project-id",
    Environment = "development",
    CaptureAuthentication = true,
    CaptureEntityChanges = true,
    MaskSensitiveData = true
};

using var client = new AlpClient(options);

// Enregistrement explicite d'une action metier
var evt = new AuditEvent
{
    Source = "billing-service",
    Type = "alp.audit.entity.updated",
    Subject = "customer/125",
    Data = new AuditEventData
    {
        Actor = new ActorInfo { Id = "user_45", Type = "HUMAN", DisplayName = "Jean Dupont" },
        Action = new ActionInfo { Name = "CUSTOMER_UPDATED", Category = "DATA_CHANGE" },
        Resource = new ResourceInfo { Type = "Customer", Id = "125" },
        Changes = new Dictionary<string, ChangeInfo>
        {
            ["phone"] = new ChangeInfo { Operation = "REPLACE", Old = "90XXXXXX", New = "91XXXXXX" }
        },
        Outcome = "SUCCESS",
        CorrelationId = "corr_001"
    }
};

var result = await client.LogAsync(evt);
Console.WriteLine($"Event logged: accepted={result.Accepted}, eventId={result.EventId}");

// Envoi par lots
var events = new List<AuditEvent>
{
    new() { Source = "billing-service", Type = "alp.audit.entity.created", Subject = "invoice/900", Data = new AuditEventData { Action = new ActionInfo { Name = "INVOICE_CREATED", Category = "DATA_CHANGE" }, Outcome = "SUCCESS" } },
    new() { Source = "billing-service", Type = "alp.audit.entity.updated", Subject = "invoice/900", Data = new AuditEventData { Action = new ActionInfo { Name = "INVOICE_APPROVED", Category = "BUSINESS_ACTION" }, Outcome = "SUCCESS" } }
};
var batchResult = await client.LogBatchAsync(events);
Console.WriteLine($"Batch: accepted={batchResult.Accepted}, rejected={batchResult.Rejected}");

// Vidage de la file
await client.FlushAsync();
Console.WriteLine("Flushed.");

Console.WriteLine("Done. Check ALP dashboard for events.");