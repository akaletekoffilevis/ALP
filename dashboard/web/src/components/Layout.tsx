import { Outlet, NavLink, useNavigate } from "react-router-dom";
import { useState, useEffect } from "react";

const navItems = [
  { path: "/dashboard", label: "Dashboard" },
  { path: "/organizations", label: "Organizations" },
  { path: "/projects", label: "Projects" },
  { path: "/audit", label: "Audit Explorer" },
  { path: "/integrity", label: "Integrity" },
  { path: "/policies", label: "Policies" },
  { path: "/reports", label: "Reports" },
  { path: "/admin", label: "Admin" },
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
      <nav style={{ width: 220, background: "#1a1a2e", color: "#fff", padding: 20 }}>
        <h2 style={{ marginBottom: 20 }}>ALP</h2>
        {navItems.map((item) => (
          <NavLink
            key={item.path}
            to={item.path}
            style={({ isActive }) => ({
              display: "block",
              padding: "10px 12px",
              marginBottom: 4,
              borderRadius: 6,
              color: "#fff",
              textDecoration: "none",
              background: isActive ? "#16213e" : "transparent",
            })}
          >
            {item.label}
          </NavLink>
        ))}
        <button onClick={logout} style={{ marginTop: 20, padding: "8px 12px", background: "#e94560", color: "#fff", border: "none", borderRadius: 6, cursor: "pointer", width: "100%" }}>
          Logout
        </button>
      </nav>
      <main style={{ flex: 1, padding: 24, background: "#f5f5f5" }}>
        <Outlet />
      </main>
    </div>
  );
}