import React, { useState, useEffect } from 'react';
import apiClient from '../api/client';

const TaskModal = ({ task, columnTitle, onClose, onUpdate, onDelete, onAssign, onUnassign, boardMembers, userMap }) => {
    const [title, setTitle] = useState(task.title);
    const [description, setDescription] = useState(task.description || '');
    const [dueDate, setDueDate] = useState(task.dueDate ? task.dueDate.substring(0, 10) : '');
    
    // Derived from task props now
    const assignedIds = task.assignedUsers || [];

    const handleSave = async () => {
        // Prepare update object
        const updateData = {
            title,
            description: description || null, // Backend accepts null
            dueDate: dueDate ? new Date(dueDate).toISOString() : null
        };
        
        await onUpdate(task.id, updateData);
    };

    const handleAddAssignee = (e) => {
        const userId = e.target.value;
        if (userId && !assignedIds.includes(userId)) {
            onAssign(task.id, userId);
        }
        e.target.value = ""; // Reset select
    };

    return (
        <div style={styles.overlay}>
            <div style={styles.modal}>
                <div style={styles.header}>
                    <div>
                        <input 
                            style={styles.titleInput} 
                            value={title} 
                            onChange={(e) => setTitle(e.target.value)} 
                        />
                        <div style={styles.subtitle}>W kolumnie <span style={{color: '#007bff'}}>{columnTitle}</span></div>
                    </div>
                    <button onClick={onClose} style={styles.closeButton}>×</button>
                </div>

                <div style={styles.body}>
                    <div style={styles.mainContent}>
                        <div style={styles.section}>
                            <div style={styles.sectionHeader}>
                                <span style={styles.icon}>≡</span> Opis
                            </div>
                            <textarea
                                style={styles.textarea}
                                placeholder="Dodaj bardziej szczegółowy opis..."
                                value={description}
                                onChange={(e) => setDescription(e.target.value)}
                            />
                        </div>
                    </div>

                    <div style={styles.sidebar}>
                        <div style={styles.sidebarSection}>
                            <label style={styles.label}>Termin</label>
                            <input 
                                type="date" 
                                style={styles.dateInput} 
                                value={dueDate} 
                                onChange={(e) => setDueDate(e.target.value)} 
                            />
                        </div>

                        <div style={styles.sidebarSection}>
                            <label style={styles.label}>Przypisana osoba</label>
                            <select 
                                style={styles.select} 
                                onChange={handleAddAssignee}
                                defaultValue=""
                            >
                                <option value="" disabled>Dodaj osobę...</option>
                                {boardMembers.filter(m => !assignedIds.includes(m.id)).map(user => (
                                    <option key={user.id} value={user.id}>{user.username}</option>
                                ))}
                            </select>
                            
                            <div style={styles.assignedList}>
                                {assignedIds.map(uid => {
                                    const user = userMap ? userMap[uid] : boardMembers.find(m => m.id === uid); // Fallback
                                    return (
                                        <div key={uid} style={styles.assigneePill}>
                                            <span style={styles.assigneeName}>{user ? user.username : 'Unknown'}</span>
                                            <span 
                                                style={styles.removeAssignee}
                                                onClick={() => onUnassign(task.id, uid)}
                                            >×</span>
                                        </div>
                                    );
                                })}
                            </div>
                        </div>

                        <div style={styles.metaInfo}>
                            Utworzono {new Date(task.createdAt).toLocaleDateString()}
                        </div>
                    </div>
                </div>

                <div style={styles.footer}>
                     <button onClick={() => onDelete(task.id)} style={styles.deleteButton}>Usuń</button>
                     <button onClick={handleSave} style={styles.saveButton}>OK</button>
                </div>
            </div>
        </div>
    );
};

const styles = {
    // ... existing properties up to dateInput ...
    overlay: {
        position: 'fixed',
        top: 0,
        left: 0,
        right: 0,
        bottom: 0,
        backgroundColor: 'rgba(0,0,0,0.5)',
        display: 'flex',
        justifyContent: 'center',
        alignItems: 'center',
        zIndex: 1000,
    },
    modal: {
        backgroundColor: '#fff',
        borderRadius: '8px',
        width: '800px',
        maxWidth: '90%',
        maxHeight: '90vh',
        overflowY: 'auto',
        boxShadow: '0 4px 12px rgba(0,0,0,0.15)',
        display: 'flex',
        flexDirection: 'column',
        padding: '24px',
    },
    header: {
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: 'flex-start',
        marginBottom: '24px',
    },
    titleInput: {
        fontSize: '24px',
        fontWeight: '600',
        border: 'none',
        width: '100%',
        marginBottom: '4px',
        outline: 'none',
    },
    subtitle: {
        color: '#6c757d',
        fontSize: '14px',
    },
    closeButton: {
        background: 'none',
        border: 'none',
        fontSize: '24px',
        cursor: 'pointer',
        color: '#6c757d',
    },
    body: {
        display: 'flex',
        gap: '40px',
        flex: 1,
    },
    mainContent: {
        flex: 2,
    },
    sidebar: {
        flex: 1,
        display: 'flex',
        flexDirection: 'column',
        gap: '20px',
    },
    section: {
        marginBottom: '24px',
    },
    sectionHeader: {
        fontSize: '16px',
        fontWeight: '600',
        marginBottom: '12px',
        display: 'flex',
        alignItems: 'center',
        gap: '8px',
    },
    icon: {
        fontSize: '20px',
    },
    textarea: {
        width: '100%',
        minHeight: '120px',
        padding: '12px',
        borderRadius: '4px',
        border: '1px solid #ced4da',
        backgroundColor: '#f8f9fa',
        fontSize: '14px',
        resize: 'vertical',
    },
    sidebarSection: {
        display: 'flex',
        flexDirection: 'column',
        gap: '8px',
    },
    label: {
        fontSize: '12px',
        fontWeight: '600',
        color: '#6c757d',
        textTransform: 'uppercase',
    },
    select: {
        padding: '8px',
        borderRadius: '4px',
        border: '1px solid #ced4da',
        backgroundColor: '#f8f9fa',
        width: '100%',
        boxSizing: 'border-box', // Fix width
    },
    dateInput: {
        padding: '8px',
        borderRadius: '4px',
        border: '1px solid #ced4da',
        backgroundColor: '#f8f9fa',
        width: '100%',
        boxSizing: 'border-box', // Fix width match
    },
    assignedList: {
        display: 'flex',
        flexDirection: 'column',
        gap: '6px',
        marginTop: '4px',
    },
    assigneePill: {
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: 'center',
        backgroundColor: '#e9ecef',
        padding: '6px 10px',
        borderRadius: '16px',
        fontSize: '14px',
    },
    assigneeName: {
        fontWeight: '500',
        color: '#495057',
    },
    removeAssignee: {
        cursor: 'pointer',
        color: '#868e96',
        fontWeight: 'bold',
        marginLeft: '8px',
        ':hover': { color: '#dc3545' } // Pseudo-class won't work in inline style directly but ok for now
    },
    metaInfo: {
        marginTop: 'auto',
        color: '#adb5bd',
        fontSize: '12px',
    },
    footer: {
        display: 'flex',
        justifyContent: 'flex-end',
        gap: '12px',
        marginTop: '24px',
        paddingTop: '20px',
        borderTop: '1px solid #e9ecef',
    },
    deleteButton: {
        padding: '10px 16px',
        backgroundColor: '#dc3545',
        color: 'white',
        border: 'none',
        borderRadius: '4px',
        cursor: 'pointer',
        fontSize: '14px',
    },
    saveButton: {
        padding: '10px 24px',
        backgroundColor: '#007bff',
        color: 'white',
        border: 'none',
        borderRadius: '4px',
        cursor: 'pointer',
        fontWeight: '500',
    },
};

export default TaskModal;
