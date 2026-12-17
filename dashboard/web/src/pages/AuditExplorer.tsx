import { useEffect, useState } from "react";
import api from "../api/client";

export default function AuditExplorer() {
  const [events, setEvents] = useState<any[]>([]);
  const [total, setTotal] = useState(0);
  const [action, setAction] = useState("");
  const [page, setPage] = useState(1);

  const load = () => {
    const params = new URLSearchParams({ page: String(page), pageSize: "20" });
    if (action) params.set("action", action);
    api.get(`/audit/events?${params}`).then((r) => { setEvents(r.data.items); setTotal(r.data.totalItems); }).catch(() => {});
  };
  useEffect(() => { load(); }, [page, action]);

  return (
    <div>
      <h1>Audit Explorer</h1>
      <div style={{ marginBottom: 16, display: "flex", gap: 8 }}>
        <input placeholder="Filter by action" value={action} onChange={(e) => setAction(e.target.value)} style={{ padding: 8, borderRadius: 6, border: "1px solid #ccc", flex: 1 }} />
        <button onClick={load} style={{ padding: "8px 16px", background: "#e94560", color: "#fff", border: "none", borderRadius: 6, cursor: "pointer" }}>Search</button>
      </div>
      <table style={{ width: "100%", borderCollapse: "collapse", background: "#fff", borderRadius: 8 }}>
        <thead><tr><th style={{ padding: 8, textAlign: "left" }}>Action</th><th style={{ padding: 8, textAlign: "left" }}>Resource</th><th style={{ padding: 8, textAlign: "left" }}>Actor</th><th style={{ padding: 8, textAlign: "left" }}>Outcome</th><th style={{ padding: 8, textAlign: "left" }}>Time</th></tr></thead>
        <tbody>
          {events.map((e: any) => (
            <tr key={e.id}><td style={{ padding: 8 }}>{e.action}</td><td style={{ padding: 8 }}>{e.resourceType}/{e.resourceId}</td><td style={{ padding: 8 }}>{e.actorId}</td><td style={{ padding: 8 }}>{e.outcome}</td><td style={{ padding: 8 }}>{new Date(e.occurredAt).toLocaleString()}</td></tr>
          ))}
        </tbody>
      </table>
      <div style={{ marginTop: 16, display: "flex", gap: 8, justifyContent: "center" }}>
        <button onClick={() => setPage(Math.max(1, page - 1))} disabled={page <= 1} style={{ padding: "6px 12px" }}>Prev</button>
        <span>Page {page} of {Math.ceil(total / 20)}</span>
        <button onClick={() => setPage(page + 1)} disabled={page * 20 >= total} style={{ padding: "6px 12px" }}>Next</button>
      </div>
    </div>
  );
}