import { useEffect, useState } from "react";
import api from "../api/client";

export default function Integrity() {
  const [checkpoints, setCheckpoints] = useState<any[]>([]);

  useEffect(() => {
    api.get("/integrity/checkpoints").then((r) => setCheckpoints(r.data)).catch(() => {});
  }, []);

  return (
    <div>
      <h1>Integrity</h1>
      <p className="text-muted mb-16">Cryptographic verification of audit logs</p>
      <div className="card">
        <h3>Checkpoints</h3>
        <table className="table mt-16">
          <thead><tr><th>ID</th><th>Merkle Root</th><th>Algorithm</th><th>Created</th></tr></thead>
          <tbody>
            {checkpoints.map((c: any) => (
              <tr key={c.id}><td className="text-mono">{c.id?.substring(0, 8)}...</td><td className="text-mono">{c.merkleRoot?.substring(0, 20)}...</td><td>{c.signatureAlgorithm}</td><td className="text-muted">{new Date(c.createdAt).toLocaleString()}</td></tr>
            ))}
          </tbody>
        </table>
        {checkpoints.length === 0 && <p style={{ padding: 16, color: "var(--text-muted)", textAlign: "center" }}>No checkpoints yet. They are created every 10 events per project.</p>}
      </div>
    </div>
  );
}