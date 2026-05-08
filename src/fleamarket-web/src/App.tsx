import { BrowserRouter, Routes, Route, Link } from 'react-router-dom';
import { AuthProvider, useAuth } from './AuthContext';
import HomePage from './pages/HomePage';
import ListingPage from './pages/ListingPage';
import CreateListingPage from './pages/CreateListingPage';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';

function Nav() {
  const { isAuthenticated, userName, logout } = useAuth();
  return (
    <nav style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', padding: '12px 24px', borderBottom: '1px solid #eee', marginBottom: 24 }}>
      <Link to="/" style={{ fontSize: 22, fontWeight: 800, textDecoration: 'none', color: '#2563eb' }}>🛒 Барахолка</Link>
      <div style={{ display: 'flex', gap: 16, alignItems: 'center' }}>
        {isAuthenticated ? (
          <>
            <Link to="/create" style={linkStyle}>+ Объявление</Link>
            <span style={{ color: '#666' }}>{userName}</span>
            <button onClick={logout} style={{ background: 'none', border: 'none', color: '#ef4444', cursor: 'pointer', fontWeight: 600 }}>Выйти</button>
          </>
        ) : (
          <>
            <Link to="/login" style={linkStyle}>Вход</Link>
            <Link to="/register" style={linkStyle}>Регистрация</Link>
          </>
        )}
      </div>
    </nav>
  );
}

function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <div style={{ maxWidth: 1200, margin: '0 auto', padding: '0 16px', fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif' }}>
          <Nav />
          <Routes>
            <Route path="/" element={<HomePage />} />
            <Route path="/listing/:id" element={<ListingPage />} />
            <Route path="/create" element={<CreateListingPage />} />
            <Route path="/login" element={<LoginPage />} />
            <Route path="/register" element={<RegisterPage />} />
          </Routes>
        </div>
      </BrowserRouter>
    </AuthProvider>
  );
}

const linkStyle: React.CSSProperties = { textDecoration: 'none', color: '#2563eb', fontWeight: 600 };

export default App;
