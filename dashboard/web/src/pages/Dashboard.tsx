import { useEffect, useState } from "react";
import api from "../api/client";

export default function Dashboard() {
  const [stats, setStats] = useState<any>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.get("/audit/events?page=1&pageSize=5")
      .then((res) => setStats(res.data))
      .catch(() => {})
      .finally(() => setLoading(false));
  }, []);

  return (
    <div>
      <h1>Dashboard</h1>
      <p className="text-muted mb-16">Overview of your audit logs platform</p>

      <div className="grid grid-3">
        <div className="card">
          <h3>Total Events</h3>
          <p style={{ fontSize: 32, fontWeight: 700, color: "var(--accent)" }}>{loading ? "..." : stats?.totalItems ?? 0}</p>
        </div>
        <div className="card">
          <h3>Recent Events</h3>
          <p style={{ fontSize: 32, fontWeight: 700, color: "var(--info)" }}>{loading ? "..." : stats?.items?.length ?? 0}</p>
        </div>
        <div className="card">
          <h3>System Status</h3>
          <p style={{ fontSize: 16, color: "var(--success)", fontWeight: 600 }}>● Healthy</p>
        </div>
      </div>

      <div className="card mt-24">
        <h3>Recent Activity</h3>
        <table className="table mt-16">
          <thead>
            <tr><th>Action</th><th>Resource</th><th>Actor</th><th>Outcome</th><th>Time</th></tr>
          </thead>
          <tbody>
            {stats?.items?.map((e: any) => (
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
        {(!stats?.items || stats.items.length === 0) && !loading && (
          <p style={{ padding: 16, color: "var(--text-muted)", textAlign: "center" }}>No events yet. Send your first audit event.</p>
        )}
      </div>
    </div>
  );
}