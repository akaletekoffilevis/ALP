import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import Layout from "./components/Layout";
import Dashboard from "./pages/Dashboard";
import Login from "./pages/Login";
import Organizations from "./pages/Organizations";
import Projects from "./pages/Projects";
import AuditExplorer from "./pages/AuditExplorer";
import Integrity from "./pages/Integrity";
import Policies from "./pages/Policies";
import Reports from "./pages/Reports";
import Admin from "./pages/Admin";

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<Login />} />
        <Route path="/" element={<Layout />}>
          <Route index element={<Navigate to="/dashboard" replace />} />
          <Route path="dashboard" element={<Dashboard />} />
          <Route path="organizations" element={<Organizations />} />
          <Route path="projects" element={<Projects />} />
          <Route path="audit" element={<AuditExplorer />} />
          <Route path="integrity" element={<Integrity />} />
          <Route path="policies" element={<Policies />} />
          <Route path="reports" element={<Reports />} />
          <Route path="admin" element={<Admin />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;