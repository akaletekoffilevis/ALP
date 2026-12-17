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
      <table style={{ width: "100%", borderCollapse: "collapse", background: "#fff", borderRadius: 8, marginTop: 20 }}>
        <thead><tr><th style={{ padding: 8, textAlign: "left" }}>Name</th><th style={{ padding: 8, textAlign: "left" }}>Status</th><th style={{ padding: 8, textAlign: "left" }}>Retention (days)</th><th style={{ padding: 8, textAlign: "left" }}>Mask Sensitive</th><th style={{ padding: 8, textAlign: "left" }}>Version</th></tr></thead>
        <tbody>
          {policies.map((p: any) => (
            <tr key={p.id}><td style={{ padding: 8 }}>{p.name}</td><td style={{ padding: 8 }}>{p.status}</td><td style={{ padding: 8 }}>{p.retentionDays}</td><td style={{ padding: 8 }}>{p.maskSensitiveFields ? "Yes" : "No"}</td><td style={{ padding: 8 }}>{p.version}</td></tr>
          ))}
        </tbody>
      </table>
      {policies.length === 0 && <p style={{ padding: 8, color: "#666", marginTop: 16 }}>No policies yet. Create one via the API.</p>}
    </div>
  );
}