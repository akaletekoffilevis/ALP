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
      <p className="text-muted mb-16">Generate and download audit reports</p>
      <div className="card">
        <table className="table">
          <thead><tr><th>Name</th><th>Format</th><th>Status</th><th>Created</th></tr></thead>
          <tbody>
            {reports.map((r: any) => (
              <tr key={r.id}><td>{r.name}</td><td><span className="badge badge-info">{r.format}</span></td><td><span className={`badge ${r.status === "COMPLETED" ? "badge-success" : "badge-warning"}`}>{r.status}</span></td><td className="text-muted">{new Date(r.createdAt).toLocaleString()}</td></tr>
            ))}
          </tbody>
        </table>
        {reports.length === 0 && <p style={{ padding: 16, color: "var(--text-muted)", textAlign: "center" }}>No reports yet.</p>}
      </div>
    </div>
  );
}