import { useEffect, useState } from "react";
import api from "../api/client";

export default function Admin() {
  const [users, setUsers] = useState<any[]>([]);

  useEffect(() => {
    api.get("/users").then((r) => setUsers(r.data.items || [])).catch(() => {});
  }, []);

  return (
    <div>
      <h1>Administration</h1>
      <p className="text-muted mb-16">Manage users and platform settings</p>
      <div className="card">
        <h3>Users</h3>
        <table className="table mt-16">
          <thead><tr><th>Email</th><th>Name</th><th>Status</th></tr></thead>
          <tbody>
            {users.map((u: any) => (
              <tr key={u.id}><td>{u.email}</td><td>{u.displayName}</td><td><span className={`badge ${u.status === "ACTIVE" ? "badge-success" : "badge-danger"}`}>{u.status}</span></td></tr>
            ))}
          </tbody>
        </table>
        {users.length === 0 && <p style={{ padding: 16, color: "var(--text-muted)", textAlign: "center" }}>No users loaded (requires auth).</p>}
      </div>
    </div>
  );
}