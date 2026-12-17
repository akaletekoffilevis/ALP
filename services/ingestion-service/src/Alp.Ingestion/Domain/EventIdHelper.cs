using System.Security.Cryptography;
using System.Text;

namespace Alp.Ingestion.Domain;

public static class EventIdHelper
{
    public static Guid ToGuid(string eventId)
    {
        if (Guid.TryParse(eventId, out var g)) return g;
        var cleaned = eventId.Replace("evt_", "");
        if (Guid.TryParse(cleaned, out g)) return g;
        // Deterministic Guid from string (MD5)
        var hash = MD5.HashData(Encoding.UTF8.GetBytes(eventId));
        return new Guid(hash);
    }
}