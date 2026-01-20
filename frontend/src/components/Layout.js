import React from 'react';
import { useAuth } from '../context/AuthContext';
import { Outlet, Link } from 'react-router-dom';

const Layout = () => {
  const { user, logout } = useAuth();

  return (
    <div>
      <nav style={styles.navbar}>
        <div style={styles.logo}>
          <Link to="/" style={styles.link}>Taskboard</Link>
        </div>
        <div style={styles.userSection}>
          {user && (
            <>
              <span style={styles.username}>
                  {user.email || user.username || 'Użytkownik'}
              </span>
              <button onClick={logout} style={styles.logoutBtn}>Wyloguj</button>
            </>
          )}
        </div>
      </nav>
      <main style={styles.main}>
        <Outlet />
      </main>
    </div>
  );
};

const styles = {
  navbar: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    padding: '1rem 2rem',
    backgroundColor: '#333',
    color: 'white',
  },
  logo: {
    fontSize: '1.5rem',
    fontWeight: 'bold',
  },
  link: {
    color: 'white',
    textDecoration: 'none',
  },
  userSection: {
    display: 'flex',
    alignItems: 'center',
    gap: '1rem',
  },
  username: {
    fontWeight: '500',
  },
  logoutBtn: {
    padding: '0.5rem 1rem',
    backgroundColor: '#ff4d4f',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer',
  },
  main: {
    minHeight: 'calc(100vh - 60px)',
    backgroundColor: '#f5f5f5',
  }
};

export default Layout;
