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
      <p className="text-muted mb-16">Manage your organizations</p>
      <div className="card" style={{ marginBottom: 20 }}>
        <form onSubmit={create} className="flex gap-8">
          <input className="input" placeholder="Organization name" value={name} onChange={(e) => setName(e.target.value)} style={{ flex: 1 }} required />
          <button type="submit" className="btn btn-primary">Create</button>
        </form>
      </div>
      <div className="card">
        <table className="table">
          <thead><tr><th>Name</th><th>Slug</th><th>Status</th></tr></thead>
          <tbody>
            {orgs.map((o: any) => (
              <tr key={o.id}><td>{o.name}</td><td className="text-mono">{o.slug}</td><td><span className="badge badge-success">{o.status}</span></td></tr>
            ))}
          </tbody>
        </table>
        {orgs.length === 0 && <p style={{ padding: 16, color: "var(--text-muted)", textAlign: "center" }}>No organizations yet.</p>}
      </div>
    </div>
  );
}