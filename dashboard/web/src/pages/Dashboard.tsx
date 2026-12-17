import { useEffect, useState } from "react";
import api from "../api/client";

export default function Dashboard() {
  const [stats, setStats] = useState<any>(null);

  useEffect(() => {
    api.get("/audit/events?page=1&pageSize=5").then((res) => setStats(res.data)).catch(() => {});
  }, []);

  return (
    <div>
      <h1>Dashboard</h1>
      <div style={{ display: "grid", gridTemplateColumns: "repeat(3, 1fr)", gap: 16, marginTop: 20 }}>
        <div style={{ background: "#fff", padding: 20, borderRadius: 8 }}>
          <h3>Total Events</h3>
          <p style={{ fontSize: 32, fontWeight: "bold" }}>{stats?.totalItems ?? "—"}</p>
        </div>
        <div style={{ background: "#fff", padding: 20, borderRadius: 8 }}>
          <h3>Recent Events</h3>
          <p style={{ fontSize: 32, fontWeight: "bold" }}>{stats?.items?.length ?? 0}</p>
        </div>
        <div style={{ background: "#fff", padding: 20, borderRadius: 8 }}>
          <h3>System Status</h3>
          <p style={{ fontSize: 16, color: "green" }}>Healthy</p>
        </div>
      </div>
      <div style={{ marginTop: 24, background: "#fff", padding: 20, borderRadius: 8 }}>
        <h3>Recent Activity</h3>
        <table style={{ width: "100%", borderCollapse: "collapse" }}>
          <thead>
            <tr><th style={{ textAlign: "left", padding: 8 }}>Action</th><th style={{ textAlign: "left", padding: 8 }}>Resource</th><th style={{ textAlign: "left", padding: 8 }}>Outcome</th><th style={{ textAlign: "left", padding: 8 }}>Time</th></tr>
          </thead>
          <tbody>
            {stats?.items?.map((e: any) => (
              <tr key={e.id}><td style={{ padding: 8 }}>{e.action}</td><td style={{ padding: 8 }}>{e.resourceType}/{e.resourceId}</td><td style={{ padding: 8 }}>{e.outcome}</td><td style={{ padding: 8 }}>{new Date(e.occurredAt).toLocaleString()}</td></tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}