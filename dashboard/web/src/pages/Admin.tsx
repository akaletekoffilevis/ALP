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
      <div style={{ marginTop: 20, background: "#fff", padding: 20, borderRadius: 8 }}>
        <h3>Users</h3>
        <table style={{ width: "100%", borderCollapse: "collapse" }}>
          <thead><tr><th style={{ padding: 8, textAlign: "left" }}>Email</th><th style={{ padding: 8, textAlign: "left" }}>Name</th><th style={{ padding: 8, textAlign: "left" }}>Status</th></tr></thead>
          <tbody>
            {users.map((u: any) => (
              <tr key={u.id}><td style={{ padding: 8 }}>{u.email}</td><td style={{ padding: 8 }}>{u.displayName}</td><td style={{ padding: 8 }}>{u.status}</td></tr>
            ))}
          </tbody>
        </table>
        {users.length === 0 && <p style={{ padding: 8, color: "#666" }}>No users loaded (requires auth).</p>}
      </div>
    </div>
  );
}