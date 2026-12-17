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
      <div style={{ marginTop: 20, background: "#fff", padding: 20, borderRadius: 8 }}>
        <h3>Checkpoints</h3>
        <table style={{ width: "100%", borderCollapse: "collapse" }}>
          <thead><tr><th style={{ padding: 8, textAlign: "left" }}>ID</th><th style={{ padding: 8, textAlign: "left" }}>Merkle Root</th><th style={{ padding: 8, textAlign: "left" }}>Algorithm</th><th style={{ padding: 8, textAlign: "left" }}>Created</th></tr></thead>
          <tbody>
            {checkpoints.map((c: any) => (
              <tr key={c.id}><td style={{ padding: 8 }}>{c.id}</td><td style={{ padding: 8, fontFamily: "monospace", fontSize: 12 }}>{c.merkleRoot?.substring(0, 16)}...</td><td style={{ padding: 8 }}>{c.signatureAlgorithm}</td><td style={{ padding: 8 }}>{new Date(c.createdAt).toLocaleString()}</td></tr>
            ))}
          </tbody>
        </table>
        {checkpoints.length === 0 && <p style={{ padding: 8, color: "#666" }}>No checkpoints yet. They are created every 10 events.</p>}
      </div>
    </div>
  );
}