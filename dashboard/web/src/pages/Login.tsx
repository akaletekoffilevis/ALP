import { useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../api/client";

export default function Login() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError("");
    try {
      const res = await api.post("/auth/login", { email, password });
      localStorage.setItem("token", res.data.accessToken);
      navigate("/dashboard");
    } catch (err: any) {
      setError(err.response?.data?.message || "Login failed. Check your credentials.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div style={{ display: "flex", justifyContent: "center", alignItems: "center", minHeight: "100vh", background: "linear-gradient(135deg, #1a1a2e 0%, #16213e 100%)" }}>
      <div className="card" style={{ width: 400, padding: 40 }}>
        <div style={{ textAlign: "center", marginBottom: 30 }}>
          <h1 style={{ color: "var(--accent)", fontSize: 36, marginBottom: 4 }}>ALP</h1>
          <p style={{ color: "var(--text-muted)" }}>Audit Logs Platform</p>
        </div>
        {error && <div style={{ background: "#f8d7da", color: "#721c24", padding: 10, borderRadius: 6, marginBottom: 16, fontSize: 14 }}>{error}</div>}
        <form onSubmit={handleSubmit}>
          <div style={{ marginBottom: 16 }}>
            <label style={{ display: "block", marginBottom: 4, fontSize: 13, fontWeight: 600, color: "var(--text-muted)" }}>Email</label>
            <input className="input" type="email" placeholder="admin@alp.local" value={email} onChange={(e) => setEmail(e.target.value)} style={{ width: "100%" }} required />
          </div>
          <div style={{ marginBottom: 24 }}>
            <label style={{ display: "block", marginBottom: 4, fontSize: 13, fontWeight: 600, color: "var(--text-muted)" }}>Password</label>
            <input className="input" type="password" placeholder="••••••••" value={password} onChange={(e) => setPassword(e.target.value)} style={{ width: "100%" }} required />
          </div>
          <button type="submit" className="btn btn-primary" style={{ width: "100%", padding: 12 }} disabled={loading}>
            {loading ? "Signing in..." : "Sign In"}
          </button>
        </form>
      </div>
    </div>
  );
}