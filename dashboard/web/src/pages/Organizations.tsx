import { useEffect, useState } from "react";
import api from "../api/client";

export default function Organizations() {
  const [orgs, setOrgs] = useState<any[]>([]);
  const [name, setName] = useState("");

  const load = () => api.get("/organizations").then((r) => setOrgs(r.data)).catch(() => {});
  useEffect(() => { load(); }, []);

  const create = async (e: React.FormEvent) => {
    e.preventDefault();
    await api.post("/organizations", { name, slug: name.toLowerCase().replace(/ /g, "-") });
    setName("");
    load();
  };

  return (
    <div>
      <h1>Organizations</h1>
      <form onSubmit={create} style={{ marginBottom: 20, display: "flex", gap: 8 }}>
        <input placeholder="Organization name" value={name} onChange={(e) => setName(e.target.value)} style={{ padding: 8, borderRadius: 6, border: "1px solid #ccc", flex: 1 }} />
        <button type="submit" style={{ padding: "8px 16px", background: "#e94560", color: "#fff", border: "none", borderRadius: 6, cursor: "pointer" }}>Create</button>
      </form>
      <table style={{ width: "100%", borderCollapse: "collapse", background: "#fff", borderRadius: 8 }}>
        <thead><tr><th style={{ padding: 8, textAlign: "left" }}>Name</th><th style={{ padding: 8, textAlign: "left" }}>Slug</th><th style={{ padding: 8, textAlign: "left" }}>Status</th></tr></thead>
        <tbody>
          {orgs.map((o: any) => (
            <tr key={o.id}><td style={{ padding: 8 }}>{o.name}</td><td style={{ padding: 8 }}>{o.slug}</td><td style={{ padding: 8 }}>{o.status}</td></tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}