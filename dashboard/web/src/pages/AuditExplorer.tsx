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
      <p className="text-muted mb-16">Search and explore audit events</p>
      <div className="card" style={{ marginBottom: 20 }}>
        <div className="flex gap-8">
          <input className="input" placeholder="Filter by action" value={action} onChange={(e) => setAction(e.target.value)} style={{ flex: 1 }} />
          <button onClick={load} className="btn btn-primary">Search</button>
        </div>
      </div>
      <div className="card">
        <table className="table">
          <thead><tr><th>Action</th><th>Resource</th><th>Actor</th><th>Outcome</th><th>Time</th></tr></thead>
          <tbody>
            {events.map((e: any) => (
              <tr key={e.id}>
                <td><span className="badge badge-info">{e.action}</span></td>
                <td className="text-mono">{e.resourceType}/{e.resourceId}</td>
                <td>{e.actorId}</td>
                <td><span className={`badge ${e.outcome === "SUCCESS" ? "badge-success" : "badge-danger"}`}>{e.outcome}</span></td>
                <td className="text-muted">{new Date(e.occurredAt).toLocaleString()}</td>
              </tr>
            ))}
          </tbody>
        </table>
        {events.length === 0 && <p style={{ padding: 16, color: "var(--text-muted)", textAlign: "center" }}>No events found.</p>}
      </div>
      <div style={{ marginTop: 16, display: "flex", gap: 8, justifyContent: "center", alignItems: "center" }}>
        <button className="btn btn-secondary" onClick={() => setPage(Math.max(1, page - 1))} disabled={page <= 1}>Prev</button>
        <span className="text-muted">Page {page} of {Math.max(1, Math.ceil(total / 20))}</span>
        <button className="btn btn-secondary" onClick={() => setPage(page + 1)} disabled={page * 20 >= total}>Next</button>
      </div>
    </div>
  );
}