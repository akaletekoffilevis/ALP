import { Outlet, NavLink, useNavigate } from "react-router-dom";
import { useState, useEffect } from "react";

const navItems = [
  { path: "/dashboard", label: "Dashboard", icon: "📊" },
  { path: "/organizations", label: "Organizations", icon: "🏢" },
  { path: "/projects", label: "Projects", icon: "📁" },
  { path: "/audit", label: "Audit Explorer", icon: "🔍" },
  { path: "/integrity", label: "Integrity", icon: "🔒" },
  { path: "/policies", label: "Policies", icon: "📋" },
  { path: "/reports", label: "Reports", icon: "📄" },
  { path: "/admin", label: "Admin", icon: "⚙️" },
];

export default function Layout() {
  const navigate = useNavigate();
  const [token, setToken] = useState(localStorage.getItem("token"));

  useEffect(() => {
    if (!token) navigate("/login");
  }, [token, navigate]);

  const logout = () => {
    localStorage.removeItem("token");
    setToken(null);
    navigate("/login");
  };

  if (!token) return null;

  return (
    <div style={{ display: "flex", minHeight: "100vh" }}>
      <nav style={{ width: 240, background: "var(--primary)", color: "#fff", padding: 20, display: "flex", flexDirection: "column" }}>
        <div style={{ marginBottom: 30 }}>
          <h2 style={{ color: "#fff", fontSize: 22, fontWeight: 700 }}>ALP</h2>
          <p style={{ color: "rgba(255,255,255,0.6)", fontSize: 12 }}>Audit Logs Platform</p>
        </div>
        {navItems.map((item) => (
          <NavLink
            key={item.path}
            to={item.path}
            style={({ isActive }) => ({
              display: "flex",
              alignItems: "center",
              gap: 10,
              padding: "10px 12px",
              marginBottom: 4,
              borderRadius: 6,
              color: "#fff",
              textDecoration: "none",
              background: isActive ? "var(--primary-light)" : "transparent",
              fontSize: 14,
              fontWeight: isActive ? 600 : 400,
            })}
          >
            <span>{item.icon}</span>
            {item.label}
          </NavLink>
        ))}
        <button onClick={logout} style={{ marginTop: "auto", padding: "10px 12px", background: "var(--accent)", color: "#fff", border: "none", borderRadius: 6, cursor: "pointer", width: "100%", fontWeight: 600 }}>
          Logout
        </button>
      </nav>
      <main style={{ flex: 1, padding: 32, background: "var(--bg)", overflow: "auto" }}>
        <Outlet />
      </main>
    </div>
  );
}