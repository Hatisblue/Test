import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import { Toaster } from 'sonner';
import { useEffect } from 'react';
import LandingPage from './pages/LandingPage';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import ImprovedDashboard from './pages/ImprovedDashboard';
import BusinessDashboard from './pages/BusinessDashboard';
import BusinessCatalog from './pages/BusinessCatalog';
import { useAuthStore } from './stores/authStore';

function App() {
  const initAuth = useAuthStore((state) => state.initAuth);

  useEffect(() => {
    initAuth();
  }, [initAuth]);

  return (
    <Router>
      <Toaster position="top-right" richColors expand />
      <Routes>
        <Route path="/" element={<LandingPage />} />
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/dashboard" element={<ImprovedDashboard />} />
        <Route path="/catalog" element={<BusinessCatalog />} />
        <Route path="/business" element={<BusinessDashboard />} />
      </Routes>
    </Router>
  );
}

export default App;
