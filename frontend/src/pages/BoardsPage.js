import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import apiClient from '../api/client';

const BoardsPage = () => {
  const navigate = useNavigate();
  const [boards, setBoards] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  
  const [isCreating, setIsCreating] = useState(false);
  const [newBoardTitle, setNewBoardTitle] = useState('');
  const [newBoardDesc, setNewBoardDesc] = useState('');

  const fetchBoards = async () => {
    try {
      const response = await apiClient.get('/Board');
      setBoards(response.data);
    } catch (err) {
      setError('Nie udało się pobrać tablic.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchBoards();
  }, []);

  const handleCreateBoard = async (e) => {
    e.preventDefault();
    try {
        const response = await apiClient.post('/Board', { 
            title: newBoardTitle, 
            description: newBoardDesc || " " 
        });
        setBoards([...boards, response.data]);
        setIsCreating(false);
        setNewBoardTitle('');
        setNewBoardDesc('');
    } catch (err) {
        alert("Błąd podczas tworzenia tablicy: " + (err.response?.data?.title || err.message));
    }
  };

  if (loading) return <div>Ładowanie...</div>;
  if (error) return <div>{error}</div>;

  return (
    <div style={styles.container}>
      <div style={styles.header}>
        <h1>Twoje Tablice</h1>
        <button onClick={() => setIsCreating(!isCreating)} style={styles.createButton}>
          {isCreating ? 'Anuluj' : 'Nowa Tablica'}
        </button>
      </div>

      {isCreating && (
        <form onSubmit={handleCreateBoard} style={styles.createForm}>
            <input 
                placeholder="Tytuł tablicy" 
                value={newBoardTitle}
                onChange={e => setNewBoardTitle(e.target.value)}
                required
                style={styles.input}
            />
            <input 
                placeholder="Opis (opcjonalnie)" 
                value={newBoardDesc}
                onChange={e => setNewBoardDesc(e.target.value)}
                style={styles.input}
            />
            <button type="submit" style={styles.submitButton}>Utwórz</button>
        </form>
      )}

      {boards.length === 0 ? (
        <p>Nie masz żadnych tablic. Stwórz nową!</p>
      ) : (
        <div style={styles.grid}>
          {boards.map((board) => (
            <div key={board.id} style={styles.card} onClick={() => navigate(`/board/${board.id}`)}>
              <h3 style={styles.cardTitle}>{board.title}</h3>
              <p style={styles.cardDesc}>
                  {board.description && board.description.trim().length > 0
                      ? (board.description.length > 100 
                            ? board.description.substring(0, 100) + '...' 
                            : board.description)
                      : 'Brak opisu'}
              </p>
              
              <div style={styles.cardFooter}>
                  <div style={styles.ownerInfo}>
                      <span style={styles.label}>Właściciel: </span>
                      <span style={styles.value}>{board.owner?.username || 'N/A'}</span>
                  </div>
                  
                  {board.members && (
                     <div style={styles.members}>
                         <span style={styles.label}>Członkowie: </span>
                         <span style={{fontWeight: '500', color: '#172b4d'}}>{board.members.length}</span>
                     </div>
                  )}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

const styles = {
  container: {
    padding: '2rem',
    maxWidth: '1200px',
    margin: '0 auto',
  },
  header: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: '2rem',
  },
  createButton: {
    padding: '0.6rem 1.2rem',
    backgroundColor: '#007bff',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer',
    fontSize: '1rem',
    fontWeight: '500',
    transition: 'background-color 0.2s',
  },
  createForm: {
    backgroundColor: 'white',
    padding: '1.5rem',
    borderRadius: '8px',
    marginBottom: '2rem',
    display: 'flex',
    gap: '1rem',
    alignItems: 'center',
    boxShadow: '0 4px 6px rgba(0,0,0,0.1)',
  },
  input: {
    padding: '0.8rem',
    borderRadius: '4px',
    border: '1px solid #ddd',
    fontSize: '1rem',
    flex: 1,
  },
  submitButton: {
    padding: '0.8rem 1.5rem',
    backgroundColor: '#28a745',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer',
    fontSize: '1rem',
    fontWeight: '600',
  },
  grid: {
    display: 'grid',
    gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))',
    gap: '1.5rem',
  },
  card: {
    padding: '1.5rem',
    backgroundColor: 'white',
    borderRadius: '12px',
    boxShadow: '0 2px 8px rgba(0,0,0,0.08)',
    border: '1px solid #eaeaea',
    transition: 'transform 0.2s, box-shadow 0.2s',
    display: 'flex',
    flexDirection: 'column',
    justifyContent: 'space-between',
    minHeight: '180px',
    cursor: 'pointer',
  },
  cardTitle: {
    margin: '0 0 0.5rem 0',
    color: '#333',
    fontSize: '1.25rem',
  },
  cardDesc: {
    color: '#666',
    fontSize: '0.9rem',
    lineHeight: '1.4',
    flex: 1,
    marginBottom: '1rem',
  },
  cardFooter: {
      borderTop: '1px solid #f0f0f0',
      paddingTop: '1rem',
      display: 'flex',
      flexDirection: 'column',
      gap: '0.5rem',
      fontSize: '0.85rem',
  },
  ownerInfo: {
      display: 'flex',
      alignItems: 'center',
      gap: '0.5rem',
  },
  members: {
      display: 'flex',
      alignItems: 'center',
      gap: '0.5rem',
      marginTop: '0.2rem',
  },
  label: {
      color: '#888',
      fontWeight: '500',
  },
  value: {
      color: '#444',
      fontWeight: '600',
  },
  memberList: {
      display: 'flex',
      gap: '0.25rem',
  },
  memberBadge: {
      width: '24px',
      height: '24px',
      borderRadius: '50%',
      backgroundColor: '#e0e0e0',
      color: '#555',
      display: 'flex',
      alignItems: 'center',
      justifyContent: 'center',
      fontSize: '0.7rem',
      fontWeight: 'bold',
      border: '1px solid white',
  },
  moreMembers: {
      color: '#888',
      fontSize: '0.8rem',
      display: 'flex',
      alignItems: 'center',
  }
};

export default BoardsPage;
