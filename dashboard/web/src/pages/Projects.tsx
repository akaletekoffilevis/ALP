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
      <p className="text-muted mb-16">Manage your projects and applications</p>
      <div className="card" style={{ marginBottom: 20 }}>
        <form onSubmit={create} className="flex gap-8">
          <select className="input" value={orgId} onChange={(e) => setOrgId(e.target.value)} style={{ width: 200 }}>
            <option value="">Select organization</option>
            {orgs.map((o: any) => <option key={o.id} value={o.id}>{o.name}</option>)}
          </select>
          <input className="input" placeholder="Project name" value={name} onChange={(e) => setName(e.target.value)} style={{ flex: 1 }} required />
          <button type="submit" className="btn btn-primary">Create</button>
        </form>
      </div>
      <div className="card">
        <table className="table">
          <thead><tr><th>Name</th><th>Slug</th><th>Status</th></tr></thead>
          <tbody>
            {projects.map((p: any) => (
              <tr key={p.id}><td>{p.name}</td><td className="text-mono">{p.slug}</td><td><span className="badge badge-success">{p.status}</span></td></tr>
            ))}
          </tbody>
        </table>
        {projects.length === 0 && <p style={{ padding: 16, color: "var(--text-muted)", textAlign: "center" }}>No projects yet.</p>}
      </div>
    </div>
  );
}