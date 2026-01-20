import React, { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import apiClient from '../api/client';
import TaskModal from '../components/TaskModal';
import BoardMembersSidebar from '../components/BoardMembersSidebar';
import { useAuth } from '../context/AuthContext';

const BoardDetailPage = () => {
  const { boardId } = useParams();
  const navigate = useNavigate();
  const { user: currentUser } = useAuth();
  const [board, setBoard] = useState(null);
  const [columns, setColumns] = useState([]);
  const [tasks, setTasks] = useState({});
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  
  const [filterUserIds, setFilterUserIds] = useState([]);
  const [sortOption, setSortOption] = useState('created-asc');

  const [isDeleteModalOpen, setIsDeleteModalOpen] = useState(false);
  const [deleteConfirmName, setDeleteConfirmName] = useState('');

  const [selectedTask, setSelectedTask] = useState(null);
  
  const [newColumnTitle, setNewColumnTitle] = useState('');
  const [isAddingColumn, setIsAddingColumn] = useState(false);

  const [isEditingBoard, setIsEditingBoard] = useState(false);
  const [editBoardTitle, setEditBoardTitle] = useState('');
  const [editBoardDesc, setEditBoardDesc] = useState('');

  const [activeMenuColumnId, setActiveMenuColumnId] = useState(null);
  const [editingColumnId, setEditingColumnId] = useState(null);
  const [editColumnName, setEditColumnName] = useState('');

  const userMap = React.useMemo(() => {
    if (!board) return {};
    const map = {};
    if (board.owner) map[board.owner.id] = board.owner;
    if (board.members) {
        board.members.forEach(m => map[m.id] = m);
    }
    return map;
  }, [board]);

  const allBoardUsers = React.useMemo(() => {
      if (!board) return [];
      const users = board.owner ? [board.owner] : [];
      if (board.members) {
          board.members.forEach(m => {
              if (m.id !== board.owner?.id) users.push(m);
          });
      }
      return users;
  }, [board]);

  useEffect(() => {
    fetchBoardData();
  }, [boardId]);

  const fetchBoardData = async () => {
    try {
      setLoading(true);
      const boardRes = await apiClient.get(`/Board/${boardId}`);
      setBoard(boardRes.data);
      setEditBoardTitle(boardRes.data.title);
      setEditBoardDesc(boardRes.data.description || '');

      const columnsRes = await apiClient.get(`/Column/board/${boardId}`);
      const sortedColumns = columnsRes.data.sort((a, b) => a.position - b.position);
      setColumns(sortedColumns);

      const tasksMap = {};
      await Promise.all(sortedColumns.map(async (col) => {
         try {
             const tasksRes = await apiClient.get(`/Task/column/${col.id}`);
             tasksMap[col.id] = tasksRes.data;
         } catch (e) {
             tasksMap[col.id] = [];
         }
      }));
      setTasks(tasksMap);
    } catch (err) {
      if (err.response && err.response.status === 404) {
          setError("Tablica nie istnieje.");
      } else if (err.response && err.response.status === 403) {
          setError("Brak dostępu do tablicy.");
      } else {
          setError("Wystąpił błąd podczas ładowania tablicy.");
      }
    } finally {
      setLoading(false);
    }
  };

  const handleAddColumn = async (e) => {
      e.preventDefault();
      if (!newColumnTitle.trim()) return;
      try {
          const position = columns.length > 0 ? columns[columns.length - 1].position + 1 : 0;
          await apiClient.post(`/Column/board/${boardId}`, {
              name: newColumnTitle,
              position: position
          });
          setNewColumnTitle('');
          setIsAddingColumn(false);
          fetchBoardData();
      } catch (err) {
          alert('Błąd podczas dodawania kolumny');
      }
  };

  const handleDeleteColumn = async (columnId) => {
      if (!window.confirm("Czy na pewno usunąć kolumnę i wszystkie jej zadania?")) return;
      try {
          await apiClient.delete(`/Column/${columnId}`);
          fetchBoardData();
      } catch (err) {
          alert('Błąd usuwania kolumny');
      }
  };

  const handleAddTask = async (columnId, title) => {
      try {
          await apiClient.post('/Task', {
              title,
              boardId,
              columnId,
              description: ""
          });
          const tasksRes = await apiClient.get(`/Task/column/${columnId}`);
          setTasks(prev => ({ ...prev, [columnId]: tasksRes.data }));
      } catch (err) {
          alert('Błąd dodawania zadania');
      }
  };

  const handleUpdateTask = async (taskId, updateData) => {
      try {
          await apiClient.put(`/Task/${taskId}`, updateData);
          fetchBoardData();
          setSelectedTask(null);
      } catch (err) {
          alert('Błąd aktualizacji zadania');
      }
  };

  const handleAssignUser = async (taskId, userId) => {
      try {
          await apiClient.post(`/Task/${taskId}/assign/${userId}`);
          
          const updatedAssigned = [...(selectedTask.assignedUsers || []), userId];
          const updatedTask = { ...selectedTask, assignedUsers: updatedAssigned };
          setSelectedTask(updatedTask);
          
          setTasks(prev => {
              const newTasks = { ...prev };
              let colId = updatedTask.columnId;
              if (!colId) {
                 for (const [key, val] of Object.entries(newTasks)) {
                     if (val.some(t => t.id === taskId)) {
                         colId = key;
                         break;
                     }
                 }
              }
              if (colId && newTasks[colId]) {
                  newTasks[colId] = newTasks[colId].map(t => 
                      t.id === taskId ? { ...t, assignedUsers: updatedAssigned } : t
                  );
              }
              return newTasks;
          });
      } catch (err) {
          alert("Błąd przypisywania użytkownika");
      }
  };

  const handleUnassignUser = async (taskId, userId) => {
      try {
          await apiClient.delete(`/Task/${taskId}/assign/${userId}`);
           
           const updatedAssigned = (selectedTask.assignedUsers || []).filter(id => id !== userId);
           const updatedTask = { 
               ...selectedTask, 
               assignedUsers: updatedAssigned
           };
           setSelectedTask(updatedTask);

           setTasks(prev => {
              const newTasks = { ...prev };
              let colId = updatedTask.columnId;
              if (!colId) {
                 for (const [key, val] of Object.entries(newTasks)) {
                     if (val.some(t => t.id === taskId)) {
                         colId = key;
                         break;
                     }
                 }
              }
              if (colId && newTasks[colId]) {
                  newTasks[colId] = newTasks[colId].map(t => 
                      t.id === taskId ? { ...t, assignedUsers: updatedAssigned } : t
                  );
              }
              return newTasks;
          });
      } catch (err) {
          alert("Błąd usuwania przypisania");
      }
  };

  const handleDeleteTask = async (taskId) => {
      if (!window.confirm("Usunąć zadanie?")) return;
      try {
          await apiClient.delete(`/Task/${taskId}`);
          setSelectedTask(null);
          fetchBoardData();
      } catch (err) {
          alert('Błąd usuwania zadania');
      }
  };

  const handleUpdateBoard = async (e) => {
      e.preventDefault();
      try {
          await apiClient.put(`/Board/${boardId}`, {
              title: editBoardTitle,
              description: editBoardDesc
          });
          setIsEditingBoard(false);
          fetchBoardData();
      } catch (err) {
            alert("Błąd aktualizacji tablicy");
      }
  };

  const handleUpdateColumnName = async (e) => {
      e.preventDefault();
      if (!editColumnName.trim()) return;
      try {
          const column = columns.find(c => c.id === editingColumnId);
          if (!column) return;
          
          await apiClient.put(`/Column/${editingColumnId}`, {
            boardId: boardId,
            name: editColumnName,
            position: column.position
          });
          
          setEditingColumnId(null);
          setColumns(prev => prev.map(c => c.id === editingColumnId ? { ...c, name: editColumnName } : c));
      } catch (err) {
          alert("Błąd zmiany nazwy kolumny");
      }
  };

  const handleMoveColumn = async (columnId, direction) => {
      const colIndex = columns.findIndex(c => c.id === columnId);
      if (colIndex === -1) return;
      
      const targetIndex = direction === 'left' ? colIndex - 1 : colIndex + 1;
      if (targetIndex < 0 || targetIndex >= columns.length) return; 
      
      const currentStream = columns[colIndex];
      const targetStream = columns[targetIndex];
      
      const newCurrentPos = targetStream.position;
      const newTargetPos = currentStream.position;
      
      const newColumns = [...columns];
      newColumns[colIndex] = { ...currentStream, position: newCurrentPos };
      newColumns[targetIndex] = { ...targetStream, position: newTargetPos };
      newColumns.sort((a, b) => a.position - b.position);
      setColumns(newColumns);
      setActiveMenuColumnId(null);

      try {
          await Promise.all([
              apiClient.put(`/Column/${currentStream.id}`, { boardId, name: currentStream.name, position: newCurrentPos }),
              apiClient.put(`/Column/${targetStream.id}`, { boardId, name: targetStream.name, position: newTargetPos })
          ]);
      } catch (err) {
          alert("Błąd przesuwania kolumny");
          fetchBoardData();
      }
  };

  const handleTaskDragStart = (e, task, sourceColumnId) => {
      e.dataTransfer.setData('taskId', task.id);
      e.dataTransfer.setData('sourceColumnId', sourceColumnId);
      e.dataTransfer.effectAllowed = "move";
  };

  const handleTaskDrop = async (e, targetColumnId) => {
      e.preventDefault();
      const taskIdStr = e.dataTransfer.getData('taskId');
      const sourceColumnIdStr = e.dataTransfer.getData('sourceColumnId');

      if (!taskIdStr || !sourceColumnIdStr) return;
      
      const sourceColumnId = Object.keys(tasks).find(key => key == sourceColumnIdStr);
      if (!sourceColumnId || sourceColumnId == targetColumnId) return;

      const taskToMove = tasks[sourceColumnId]?.find(t => t.id == taskIdStr);
      if (!taskToMove) return;

      setTasks(prev => {
          const newTasks = { ...prev };
          if (newTasks[sourceColumnId]) {
             newTasks[sourceColumnId] = newTasks[sourceColumnId].filter(t => t.id != taskIdStr);
          }
          const movedTask = { ...taskToMove, columnId: targetColumnId };
          newTasks[targetColumnId] = [...(newTasks[targetColumnId] || []), movedTask];
          return newTasks;
      });

      try {
          await apiClient.put(`/Task/${taskToMove.id}`, {
              ...taskToMove,
              columnId: targetColumnId
          });
      } catch (err) {
          alert("Błąd przenoszenia zadania");
          fetchBoardData();
      }
  };

  useEffect(() => {
      const handleClickOutside = (event) => {
          if (activeMenuColumnId && 
              !event.target.closest('.column-menu-trigger') && 
              !event.target.closest('.column-menu-container')) {
              setActiveMenuColumnId(null);
          }
      };
      document.addEventListener('mousedown', handleClickOutside);
      return () => document.removeEventListener('mousedown', handleClickOutside);
  }, [activeMenuColumnId]);

  const handleAddMember = async (user) => {
      try {
          await apiClient.post(`/Board/${boardId}/members/${user.id}`);
          setBoard(prev => ({
              ...prev,
              members: [...(prev.members || []), user]
          }));
      } catch (err) {
          alert("Błąd podczas dodawania użytkownika do tablicy.");
      }
  };

  const handleRemoveMember = async (user) => {
      if (!window.confirm(`Czy na pewno usunąć użytkownika ${user.username} z tablicy?`)) return;
      try {
          await apiClient.delete(`/Board/${boardId}/members/${user.id}`);
          setBoard(prev => ({
              ...prev,
              members: (prev.members || []).filter(m => m.id !== user.id)
          }));
      } catch (err) {
           alert("Błąd podczas usuwania użytkownika z tablicy.");
      }
  };

  const handleToggleUserFilter = (userId) => {
    setFilterUserIds(prev => 
        prev.includes(userId) ? prev.filter(id => id !== userId) : [...prev, userId]
    );
  };

  const getFilteredAndSortedTasks = (columnId) => {
      let columnTasks = tasks[columnId] || [];

      if (filterUserIds.length > 0) {
          columnTasks = columnTasks.filter(t => 
              t.assignedUsers && t.assignedUsers.some(uid => filterUserIds.includes(uid))
          );
      }

      return [...columnTasks].sort((a, b) => {
          if (sortOption === 'created-asc') return new Date(a.createdAt) - new Date(b.createdAt);
          if (sortOption === 'created-desc') return new Date(b.createdAt) - new Date(a.createdAt);
          if (sortOption === 'due-asc') {
               if (!a.dueDate) return 1; if (!b.dueDate) return -1;
               return new Date(a.dueDate) - new Date(b.dueDate);
          }
          if (sortOption === 'due-desc') {
               if (!a.dueDate) return 1; if (!b.dueDate) return -1;
               return new Date(b.dueDate) - new Date(a.dueDate);
          }
          return 0;
      });
  };

  const handleDeleteBoard = async (e) => {
      e.preventDefault();
      if (deleteConfirmName !== board.title) return;
      try {
          await apiClient.delete(`/Board/${boardId}`);
          navigate('/');
      } catch (err) {
          alert("Nie udało się usunąć tablicy.");
      }
  };

  if (loading) return <div style={{padding: '2rem'}}>Ładowanie tablicy...</div>;
  if (error) return <div style={{padding: '2rem', color: 'red'}}>{error}</div>;
  if (!board) return null;

  return (
    <div style={styles.container}>
      <header style={styles.header}>
        {isEditingBoard ? (
            <form onSubmit={handleUpdateBoard} style={styles.editBoardForm}>
                <input 
                    style={{...styles.editBoardInput, fontSize: '1.8rem', fontWeight: 'bold', height: 'auto'}}
                    value={editBoardTitle}
                    onChange={e => setEditBoardTitle(e.target.value)}
                    required
                    autoFocus
                />
                <textarea 
                    style={{...styles.editBoardInput, fontSize: '0.9rem', minHeight: '60px', resize: 'vertical', fontFamily: 'inherit'}}
                    value={editBoardDesc}
                    onChange={e => setEditBoardDesc(e.target.value)}
                    placeholder="Opis tablicy"
                    rows={2}
                />
                <div style={styles.editBoardActions}>
                    <button type="submit" style={styles.saveBtn}>Zapisz</button>
                    <button type="button" onClick={() => setIsEditingBoard(false)} style={styles.cancelBtn}>Anuluj</button>
                </div>
            </form>
        ) : (
            <div style={styles.boardInfo}>
                <h1 style={styles.title} onClick={() => setIsEditingBoard(true)} title="Kliknij by edytować">
                    {board.title} <span style={styles.editIcon}>✎</span>
                </h1>
                {board.description && <p style={styles.description}>{board.description}</p>}
            </div>
        )}

        <div style={styles.controls}>
            <div style={{marginRight: '1rem', display: 'flex', alignItems: 'center', gap: '0.5rem'}}>
                <label style={{fontSize: '0.9rem', color: '#5e6c84'}}>Sortuj:</label>
                <select 
                    value={sortOption} 
                    onChange={e => setSortOption(e.target.value)}
                    style={styles.sortSelect}
                >
                    <option value="created-asc">Data dodania (najstarsze)</option>
                    <option value="created-desc">Data dodania (najnowsze)</option>
                    <option value="due-asc">Termin (najbliższy)</option>
                    <option value="due-desc">Termin (najdalszy)</option>
                </select>
            </div>



            {isAddingColumn ? (
                <form onSubmit={handleAddColumn} style={styles.addColumnForm}>
                    <input 
                        autoFocus
                        style={styles.input} 
                        placeholder="Nazwa kolumny"
                        value={newColumnTitle}
                        onChange={e => setNewColumnTitle(e.target.value)}
                    />
                    <button type="submit" style={styles.saveBtn}>Zapisz</button>
                    <button type="button" onClick={() => setIsAddingColumn(false)} style={styles.cancelBtn}>✕</button>
                </form>
            ) : (
                <button onClick={() => setIsAddingColumn(true)} style={styles.addColumnBtn}>
                   + Dodaj kolumnę
                </button>
            )}

            {currentUser && board.owner && currentUser.id === board.owner.id && (
                <button 
                    onClick={() => setIsDeleteModalOpen(true)}
                    style={{
                        padding: '0.6rem 1rem',
                        backgroundColor: '#dc3545', 
                        color: 'white', 
                        border: 'none', 
                        borderRadius: '4px', 
                        cursor: 'pointer',
                        marginLeft: '1rem',
                        fontWeight: '500'
                    }}
                    title="Usuń tablicę"
                >
                    Usuń tablicę
                </button>
            )}
        </div>
      </header>

      <div style={styles.boardContent}>
        <BoardMembersSidebar 
            members={board.members || []}
            owner={board.owner}
            onAddMember={handleAddMember}
            onRemoveMember={handleRemoveMember}
            activeFilters={filterUserIds}
            onToggleFilter={handleToggleUserFilter}
            canManage={currentUser && board.owner && currentUser.id === board.owner.id}
        />
        <div style={styles.boardCanvas}>
        {columns.map(column => (
            <div 
                key={column.id} 
                style={styles.column}
                onDragOver={(e) => e.preventDefault()}
                onDrop={(e) => handleTaskDrop(e, column.id)}
            >
                <div style={styles.columnHeader}>
                    {editingColumnId === column.id ? (
                         <form onSubmit={handleUpdateColumnName} style={{display: 'flex', width: '100%', gap: '4px'}}>
                             <input 
                                autoFocus
                                value={editColumnName}
                                onChange={e => setEditColumnName(e.target.value)}
                                style={styles.editColumnInput}
                                onBlur={() => setEditingColumnId(null)} 
                             />
                        </form>
                    ) : (
                        <>
                            <h3 style={styles.columnTitle} onDoubleClick={() => {
                                setEditingColumnId(column.id);
                                setEditColumnName(column.name);
                            }}>
                                {column.name}
                            </h3>
                            <div style={{position: 'relative'}}>
                                <button 
                                    className="column-menu-trigger"
                                    onClick={(e) => {
                                        e.stopPropagation();
                                        setActiveMenuColumnId(activeMenuColumnId === column.id ? null : column.id);
                                    }} 
                                    style={styles.deleteColBtn}
                                >
                                    ⋯
                                </button>
                                {activeMenuColumnId === column.id && (
                                    <div style={styles.columnMenu} className="column-menu-container">
                                        <div style={styles.menuItem} onClick={() => {
                                            setEditingColumnId(column.id);
                                            setEditColumnName(column.name);
                                            setActiveMenuColumnId(null);
                                        }}>Zmień nazwę</div>
                                        <div style={styles.menuItem} onClick={() => handleMoveColumn(column.id, 'left')}>
                                            ← Przesuń w lewo
                                        </div>
                                        <div style={styles.menuItem} onClick={() => handleMoveColumn(column.id, 'right')}>
                                            → Przesuń w prawo
                                        </div>
                                        <div style={styles.menuItemDelete} onClick={() => {
                                            handleDeleteColumn(column.id);
                                            setActiveMenuColumnId(null);
                                        }}>Usuń kolumnę</div>
                                    </div>
                                )}
                            </div>
                        </>
                    )}
                </div>
                
                <div style={styles.taskList}>
                    {getFilteredAndSortedTasks(column.id).map(task => (
                        <div 
                            key={task.id} 
                            style={styles.taskCard} 
                            draggable
                            onDragStart={(e) => handleTaskDragStart(e, task, column.id)}
                            onClick={() => setSelectedTask({...task, columnTitle: column.name, columnId: column.id})}
                        >
                            <div style={styles.taskCardContent}>
                                <span style={styles.taskTitle}>{task.title}</span>
                                <div style={styles.taskMeta}>
                                    {task.dueDate && (
                                        <span style={styles.dueDateBadge} title="Termin">
                                            🕒 {new Date(task.dueDate).toLocaleDateString()}
                                        </span>
                                    )}
                                    {task.assignedUsers && task.assignedUsers.length > 0 && (
                                        <div style={styles.assigneesList}>
                                            {task.assignedUsers.map(uid => {
                                                const user = userMap[uid];
                                                return user ? (
                                                    <div key={uid} style={styles.miniAvatar} title={user.username}>
                                                        {user.username.charAt(0).toUpperCase()}
                                                    </div>
                                                ) : null;
                                            })}
                                        </div>
                                    )}
                                </div>
                            </div>
                        </div>
                    ))}
                </div>

                <div style={styles.addTaskContainer}>
                    <AddTaskForm onAdd={(title) => handleAddTask(column.id, title)} />
                </div>
            </div>
        ))}
        </div>
      </div>

      {isDeleteModalOpen && (
        <div style={styles.modalOverlay}>
            <div style={styles.modalContent}>
                <h3>Usuń tablicę</h3>
                <p>Ta operacja jest nieodwracalna. Wpisz nazwę tablicy <strong>{board.title}</strong>, aby potwierdzić.</p>
                <form onSubmit={handleDeleteBoard}>
                    <input 
                        style={styles.input}
                        value={deleteConfirmName}
                        onChange={e => setDeleteConfirmName(e.target.value)}
                        placeholder="Nazwa tablicy"
                    />
                    <div style={{marginTop: '1rem', display: 'flex', justifyContent: 'flex-end', gap: '1rem'}}>
                        <button type="button" onClick={() => setIsDeleteModalOpen(false)} style={styles.cancelBtn}>Anuluj</button>
                        <button 
                            type="submit" 
                            style={{...styles.saveBtn, backgroundColor: deleteConfirmName === board.title ? '#dc3545' : '#ccc', cursor: deleteConfirmName === board.title ? 'pointer' : 'not-allowed'}}
                            disabled={deleteConfirmName !== board.title}
                        >
                            Usuń
                        </button>
                    </div>
                </form>
            </div>
        </div>
      )}

      {selectedTask && (
        <TaskModal 
            task={selectedTask} 
            columnTitle={selectedTask.columnTitle}
            boardMembers={allBoardUsers}
            userMap={userMap}
            onClose={() => setSelectedTask(null)}
            onUpdate={handleUpdateTask}
            onDelete={handleDeleteTask}
            onAssign={handleAssignUser}
            onUnassign={handleUnassignUser}
        />
      )}
    </div>
  );
};

// Helper component for adding task inline
const AddTaskForm = ({ onAdd }) => {
    const [isEditing, setIsEditing] = useState(false);
    const [title, setTitle] = useState('');

    const handleSubmit = (e) => {
        e.preventDefault();
        if (title.trim()) {
            onAdd(title);
            setTitle('');
            setIsEditing(false);
        }
    };

    if (!isEditing) {
        return (
            <button onClick={() => setIsEditing(true)} style={styles.addTaskBtn}>
                + Dodaj zadanie
            </button>
        );
    }

    return (
        <form onSubmit={handleSubmit} style={styles.taskForm}>
            <input 
                autoFocus
                style={styles.taskInput}
                placeholder="Tytuł zadania"
                value={title}
                onChange={e => setTitle(e.target.value)}
            />
            <div style={styles.taskFormActions}>
                <button type="submit" style={styles.saveBtnSmall}>Dodaj</button>
                <button type="button" onClick={() => setIsEditing(false)} style={styles.cancelBtnSmall}>✕</button>
            </div>
        </form>
    );
};

const styles = {
  container: {
    padding: '2rem',
    height: '100vh',
    display: 'flex',
    flexDirection: 'column',
    overflow: 'hidden',
    boxSizing: 'border-box',
  },
  header: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: '2rem',
    flexShrink: 0,
  },
  title: {
    margin: 0,
    fontSize: '1.8rem',
  },
  boardContent: {
    display: 'flex',
    flex: 1,
    overflow: 'hidden',
  },
  boardCanvas: {
    display: 'flex',
    gap: '1.5rem',
    overflowX: 'auto',
    overflowY: 'hidden',
    flex: 1,
    paddingBottom: '1rem',
    alignItems: 'flex-start',
    height: '100%', 
  },
  column: {
    minWidth: '280px',
    maxWidth: '280px',
    backgroundColor: '#ebecf0',
    borderRadius: '12px',
    padding: '1rem',
    display: 'flex',
    flexDirection: 'column',
    maxHeight: '100%',
    boxSizing: 'border-box',
  },
  columnHeader: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: '1rem',
    flexShrink: 0,
  },
  columnTitle: {
    margin: 0,
    fontSize: '1rem',
    fontWeight: '600',
    color: '#172b4d',
  },
  deleteColBtn: {
    background: 'none',
    border: 'none',
    cursor: 'pointer',
    fontSize: '1.2rem',
    color: '#6b778c',
  },
  taskList: {
    flex: 1,
    overflowY: 'auto',
    display: 'flex',
    flexDirection: 'column',
    gap: '0.5rem',
    minHeight: '50px',
    paddingRight: '4px', 
  },
  taskCard: {
    backgroundColor: 'white',
    padding: '0.8rem',
    borderRadius: '8px',
    boxShadow: '0 1px 2px rgba(0,0,0,0.1)',
    cursor: 'pointer',
    fontSize: '0.95rem',
    border: '1px solid #dfe1e6',
  },
  taskCardContent: {
      display: 'flex',
      flexDirection: 'column',
      gap: '0.5rem',
  },
  taskTitle: {
      wordWrap: 'break-word',
  },
  taskMeta: {
      display: 'flex',
      justifyContent: 'space-between',
      alignItems: 'center',
      marginTop: '0.4rem',
  },
  dueDateBadge: {
      fontSize: '0.75rem',
      color: '#5e6c84',
      backgroundColor: '#f4f5f7',
      padding: '2px 4px',
      borderRadius: '3px',
  },
  assigneesList: {
      display: 'flex',
      gap: '4px',
      marginLeft: 'auto',
  },
  miniAvatar: {
      width: '24px',
      height: '24px',
      borderRadius: '50%',
      backgroundColor: '#dfe1e6',
      color: '#172b4d',
      display: 'flex',
      alignItems: 'center',
      justifyContent: 'center',
      fontSize: '10px',
      fontWeight: 'bold',
      border: '1px solid #fff',
  },
  addTaskContainer: {
    marginTop: '1rem',
  },
  addTaskBtn: {
    background: 'none',
    border: 'none',
    color: '#5e6c84',
    cursor: 'pointer',
    textAlign: 'left',
    padding: '0.5rem',
    width: '100%',
    borderRadius: '4px',
    ':hover': { backgroundColor: '#dadbe2' }
  },
  addColumnBtn: {
      padding: '0.6rem 1rem',
      backgroundColor: '#007bff',
      color: 'white',
      border: 'none',
      borderRadius: '4px',
      cursor: 'pointer',
      whiteSpace: 'nowrap',
  },
  addColumnForm: {
      display: 'flex',
      gap: '0.5rem',
  },
  input: {
      padding: '0.5rem',
      borderRadius: '4px',
      border: '1px solid #ddd',
  },
  boardInfo: {
      display: 'flex',
      flexDirection: 'column',
      gap: '0.5rem',
  },
  editIcon: {
      fontSize: '1rem',
      color: '#aaa',
      cursor: 'pointer',
      verticalAlign: 'middle',
      marginLeft: '0.5rem',
  },
  description: {
      margin: 0,
      color: '#666',
      fontSize: '0.9rem',
  },
  editBoardForm: {
      display: 'flex',
      flexDirection: 'column',
      gap: '0.5rem',
  },
  editBoardInput: {
      padding: '0.5rem',
      fontSize: '1rem',
      borderRadius: '4px',
      border: '1px solid #ddd',
  },
  editBoardActions: {
      display: 'flex',
      gap: '0.5rem',
  },
  taskForm: {
      display: 'flex',
      flexDirection: 'column',
      gap: '0.5rem',
  },
  taskInput: {
      padding: '0.6rem',
      borderRadius: '4px',
      border: 'none',
      width: '100%',
      boxSizing: 'border-box',
  },
  taskFormActions: {
      display: 'flex',
      gap: '0.5rem',
  },
  saveBtn: {
      padding: '0.5rem 1rem',
      backgroundColor: '#28a745',
      color: 'white',
      border: 'none',
      borderRadius: '4px',
      cursor: 'pointer',
  },
  cancelBtn: {
      background: 'none',
      border: 'none',
      cursor: 'pointer',
      fontSize: '1.2rem',
      color: '#6b778c', 
  },
  saveBtnSmall: {
      padding: '0.4rem 0.8rem',
      backgroundColor: '#0079bf',
      color: 'white',
      border: 'none',
      borderRadius: '4px',
      cursor: 'pointer',
  },
  cancelBtnSmall: {
      background: 'none',
      border: 'none',
      cursor: 'pointer',
      fontSize: '1.2rem',
      color: '#6b778c',
  },
  columnMenu: {
      position: 'absolute',
      top: '100%',
      right: 0,
      backgroundColor: 'white',
      borderRadius: '4px',
      boxShadow: '0 4px 12px rgba(0,0,0,0.15)',
      zIndex: 100,
      minWidth: '120px',
      overflow: 'hidden',
      border: '1px solid #dfe1e6',
  },
  menuItem: {
      padding: '8px 12px',
      cursor: 'pointer',
      fontSize: '0.9rem',
      color: '#172b4d',
      ':hover': { backgroundColor: '#f4f5f7' }
  },
  menuItemDelete: {
      padding: '8px 12px',
      cursor: 'pointer',
      fontSize: '0.9rem',
      color: '#dc3545',
      borderTop: '1px solid #dfe1e6',
      ':hover': { backgroundColor: '#fff0f0' }
  },
  editColumnInput: {
      width: '100%',
      padding: '4px',
      borderRadius: '4px',
      border: '2px solid #0079bf',
      fontSize: '1rem',
      fontWeight: '600',
  },
  sortSelect: {
      padding: '0.4rem',
      borderRadius: '4px',
      border: '1px solid #dfe1e6',
      backgroundColor: '#fafbfc',
      color: '#172b4d',
  },
  modalOverlay: {
      position: 'fixed',
      top: 0,
      left: 0,
      right: 0,
      bottom: 0,
      backgroundColor: 'rgba(0,0,0,0.5)',
      display: 'flex',
      alignItems: 'center',
      justifyContent: 'center',
      zIndex: 1000,
  },
  modalContent: {
      backgroundColor: 'white',
      padding: '2rem',
      borderRadius: '8px',
      width: '400px',
      maxWidth: '90%',
      boxShadow: '0 4px 12px rgba(0,0,0,0.15)',
  },
  controls: {
      display: 'flex',
      alignItems: 'center',
      gap: '1rem',
  }
};

export default BoardDetailPage;
