import { useEffect, useState } from "react";
import api from "../api/client";

export default function Reports() {
  const [reports, setReports] = useState<any[]>([]);

  useEffect(() => {
    api.get("/reports").then((r) => setReports(r.data)).catch(() => {});
  }, []);

  return (
    <div>
      <h1>Reports</h1>
      <table style={{ width: "100%", borderCollapse: "collapse", background: "#fff", borderRadius: 8, marginTop: 20 }}>
        <thead><tr><th style={{ padding: 8, textAlign: "left" }}>Name</th><th style={{ padding: 8, textAlign: "left" }}>Format</th><th style={{ padding: 8, textAlign: "left" }}>Status</th><th style={{ padding: 8, textAlign: "left" }}>Created</th></tr></thead>
        <tbody>
          {reports.map((r: any) => (
            <tr key={r.id}><td style={{ padding: 8 }}>{r.name}</td><td style={{ padding: 8 }}>{r.format}</td><td style={{ padding: 8 }}>{r.status}</td><td style={{ padding: 8 }}>{new Date(r.createdAt).toLocaleString()}</td></tr>
          ))}
        </tbody>
      </table>
      {reports.length === 0 && <p style={{ padding: 8, color: "#666", marginTop: 16 }}>No reports yet. Create one via the API.</p>}
    </div>
  );
}