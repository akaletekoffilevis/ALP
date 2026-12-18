import { useEffect, useState } from "react";
import api from "../api/client";

export default function Policies() {
  const [policies, setPolicies] = useState<any[]>([]);

  useEffect(() => {
    api.get("/policies").then((r) => setPolicies(r.data)).catch(() => {});
  }, []);

  return (
    <div>
      <h1>Policies</h1>
      <p className="text-muted mb-16">Audit collection and retention policies</p>
      <div className="card">
        <table className="table">
          <thead><tr><th>Name</th><th>Status</th><th>Retention (days)</th><th>Mask Sensitive</th><th>Version</th></tr></thead>
          <tbody>
            {policies.map((p: any) => (
              <tr key={p.id}><td>{p.name}</td><td><span className={`badge ${p.status === "ACTIVE" ? "badge-success" : "badge-warning"}`}>{p.status}</span></td><td>{p.retentionDays}</td><td>{p.maskSensitiveFields ? "Yes" : "No"}</td><td>{p.version}</td></tr>
            ))}
          </tbody>
        </table>
        {policies.length === 0 && <p style={{ padding: 16, color: "var(--text-muted)", textAlign: "center" }}>No policies yet.</p>}
      </div>
    </div>
  );
}