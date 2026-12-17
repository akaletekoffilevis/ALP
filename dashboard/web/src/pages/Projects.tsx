import { useEffect, useState } from "react";
import api from "../api/client";

export default function Projects() {
  const [projects, setProjects] = useState<any[]>([]);
  const [orgs, setOrgs] = useState<any[]>([]);
  const [name, setName] = useState("");
  const [orgId, setOrgId] = useState("");

  const load = () => {
    api.get("/projects").then((r) => setProjects(r.data)).catch(() => {});
    api.get("/organizations").then((r) => setOrgs(r.data)).catch(() => {});
  };
  useEffect(() => { load(); }, []);

  const create = async (e: React.FormEvent) => {
    e.preventDefault();
    await api.post("/projects", { organizationId: orgId, name, slug: name.toLowerCase().replace(/ /g, "-") });
    setName("");
    load();
  };

  return (
    <div>
      <h1>Projects</h1>
      <form onSubmit={create} style={{ marginBottom: 20, display: "flex", gap: 8 }}>
        <select value={orgId} onChange={(e) => setOrgId(e.target.value)} style={{ padding: 8, borderRadius: 6, border: "1px solid #ccc" }}>
          <option value="">Select org</option>
          {orgs.map((o: any) => <option key={o.id} value={o.id}>{o.name}</option>)}
        </select>
        <input placeholder="Project name" value={name} onChange={(e) => setName(e.target.value)} style={{ padding: 8, borderRadius: 6, border: "1px solid #ccc", flex: 1 }} />
        <button type="submit" style={{ padding: "8px 16px", background: "#e94560", color: "#fff", border: "none", borderRadius: 6, cursor: "pointer" }}>Create</button>
      </form>
      <table style={{ width: "100%", borderCollapse: "collapse", background: "#fff", borderRadius: 8 }}>
        <thead><tr><th style={{ padding: 8, textAlign: "left" }}>Name</th><th style={{ padding: 8, textAlign: "left" }}>Slug</th><th style={{ padding: 8, textAlign: "left" }}>Status</th></tr></thead>
        <tbody>
          {projects.map((p: any) => (
            <tr key={p.id}><td style={{ padding: 8 }}>{p.name}</td><td style={{ padding: 8 }}>{p.slug}</td><td style={{ padding: 8 }}>{p.status}</td></tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}