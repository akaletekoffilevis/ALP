using Alp.Sdk.DotNet.Models;
using System.Collections.Concurrent;

namespace Alp.Sdk.DotNet.Buffering;

public class EventBuffer
{
    private readonly ConcurrentQueue<Models.AuditEvent> _queue = new();
    private readonly int _capacity;

    public EventBuffer(int capacity) { _capacity = capacity; }
    public int Count => _queue.Count;

    public void Enqueue(Models.AuditEvent evt) => _queue.Enqueue(evt);

    public List<Models.AuditEvent> DequeueAll()
    {
        var list = new List<Models.AuditEvent>();
        while (_queue.TryDequeue(out var e)) list.Add(e);
        return list;
    }
}