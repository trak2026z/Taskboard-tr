import React, { useState, useEffect, useRef } from 'react';
import apiClient from '../api/client';

const BoardMembersSidebar = ({ members, owner, onAddMember, onRemoveMember, activeFilters = [], onToggleFilter, canManage }) => {
    const [searchTerm, setSearchTerm] = useState('');
    const [searchResults, setSearchResults] = useState([]);
    const [isSearching, setIsSearching] = useState(false);
    const wrapperRef = useRef(null);

    useEffect(() => {
        if (!canManage) return; 

        const delayDebounceFn = setTimeout(async () => {
            if (searchTerm.length >= 2) {
                setIsSearching(true);
                try {
                    const response = await apiClient.get('/User/search-users', {
                         params: { SearchTerm: searchTerm } 
                    });
                    
                    const memberIds = new Set(members.map(m => m.id));
                    if (owner) memberIds.add(owner.id);
                    
                    let users = [];
                    if (Array.isArray(response.data)) {
                        users = response.data;
                    } else if (response.data.users) {
                        users = response.data.users;
                    } else if (response.data.Users) {
                        users = response.data.Users;
                    }

                    const filtered = users.filter(u => !memberIds.has(u.id));
                    setSearchResults(filtered);
                } catch (error) {
                } finally {
                    setIsSearching(false);
                }
            } else {
                setSearchResults([]);
            }
        }, 500);

        return () => clearTimeout(delayDebounceFn);
    }, [searchTerm, members, owner, canManage]);

    useEffect(() => {
        function handleClickOutside(event) {
            if (wrapperRef.current && !wrapperRef.current.contains(event.target)) {
                setSearchResults([]);
            }
        }
        document.addEventListener("mousedown", handleClickOutside);
        return () => {
            document.removeEventListener("mousedown", handleClickOutside);
        };
    }, []);

    const handleSelectUser = (user) => {
        onAddMember(user);
        setSearchTerm('');
        setSearchResults([]);
    };

    return (
        <div style={styles.sidebar}>
            <h3 style={styles.header}>Użytkownicy</h3>
            
            {canManage && (
                <div style={styles.searchContainer} ref={wrapperRef}>
                    <input
                        style={styles.input}
                        placeholder="Szukaj (nazwa, email)..."
                        value={searchTerm}
                        onChange={(e) => setSearchTerm(e.target.value)}
                    />
                    {searchResults.length > 0 && (
                        <ul style={styles.suggestionsList}>
                            {searchResults.map(user => (
                                <li 
                                    key={user.id} 
                                    style={styles.suggestionItem}
                                    onClick={() => handleSelectUser(user)}
                                >
                                    <div style={styles.userName}>{user.username}</div>
                                    <div style={styles.userEmail}>{user.email}</div>
                                </li>
                            ))}
                        </ul>
                    )}
                </div>
            )}

            <div style={styles.membersList}>
                {owner && (
                    <div 
                        style={{
                            ...styles.memberItem,
                            backgroundColor: activeFilters.includes(owner.id) ? '#e6f7ff' : 'white',
                            border: activeFilters.includes(owner.id) ? '1px solid #1890ff' : '1px solid transparent', // Use transparent border to avoid jumping
                            cursor: onToggleFilter ? 'pointer' : 'default'
                        }}
                        onClick={() => onToggleFilter && onToggleFilter(owner.id)}
                    >
                        <div style={{display: 'flex', alignItems: 'center', gap: '8px', overflow: 'hidden'}}>
                            <div style={styles.memberInfo}>
                                <div style={styles.memberName}>{owner.username} (Właściciel)</div>
                                <div style={styles.memberEmail}>{owner.email}</div>
                            </div>
                        </div>
                    </div>
                )}
                {members.map(member => (
                    <div 
                        key={member.id} 
                        style={{
                            ...styles.memberItem,
                            backgroundColor: activeFilters.includes(member.id) ? '#e6f7ff' : 'white',
                            border: activeFilters.includes(member.id) ? '1px solid #1890ff' : '1px solid transparent',
                            cursor: onToggleFilter ? 'pointer' : 'default'
                        }}
                        onClick={() => onToggleFilter && onToggleFilter(member.id)}
                    >
                         <div style={{display: 'flex', alignItems: 'center', gap: '8px', overflow: 'hidden', flex: 1}}>
                            <div style={styles.memberInfo}>
                                <div style={styles.memberName}>{member.username}</div>
                                <div style={styles.memberEmail}>{member.email}</div>
                            </div>
                        </div>
                        {canManage && (
                            <button 
                                style={styles.removeBtn}
                                onClick={(e) => { e.stopPropagation(); onRemoveMember(member); }}
                                title="Usuń użytkownika"
                            >
                                &times;
                            </button>
                        )}
                    </div>
                ))}
                {members.length === 0 && !owner && (
                    <div style={styles.emptyState}>Brak członków</div>
                )}
            </div>
        </div>
    );
};

const styles = {
    sidebar: {
        width: '280px',
        backgroundColor: '#ebecf0', // Increased contrast (darker gray)
        borderRight: '1px solid #c1c7d0', // Darker border
        display: 'flex',
        flexDirection: 'column',
        padding: '1rem',
        boxSizing: 'border-box',
        borderRadius: '8px', 
        marginRight: '1rem',
        flexShrink: 0,
        maxHeight: '100%', // Limit height to parent
    },
    header: {
        marginTop: 0,
        marginBottom: '1rem',
        fontSize: '1.1rem',
        color: '#172b4d',
        borderBottom: '1px solid #c1c7d0',
        paddingBottom: '0.5rem',
    },
    searchContainer: {
        position: 'relative',
        marginBottom: '1rem',
        zIndex: 10, // Ensure search dropdown is above list
    },
    input: {
        width: '100%',
        padding: '0.6rem',
        borderRadius: '4px',
        border: '1px solid #dfe1e6',
        boxSizing: 'border-box',
    },
    suggestionsList: {
        position: 'absolute',
        top: '100%',
        left: 0,
        right: 0,
        backgroundColor: 'white',
        border: '1px solid #ced4da',
        borderRadius: '0 0 4px 4px',
        listStyle: 'none',
        padding: 0,
        margin: 0,
        maxHeight: '200px',
        overflowY: 'auto',
        zIndex: 100,
        boxShadow: '0 4px 6px rgba(0,0,0,0.1)',
    },
    suggestionItem: {
        padding: '0.5rem',
        cursor: 'pointer',
        borderBottom: '1px solid #f0f0f0',
    },
    userName: {
        fontWeight: 'bold',
        fontSize: '0.9rem',
    },
    userEmail: {
        fontSize: '0.8rem',
        color: '#6c757d',
    },
    membersList: {
        flex: 1,
        overflowY: 'auto',
        display: 'flex',
        flexDirection: 'column',
        gap: '0.5rem',
    },
    memberItem: {
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: 'center',
        padding: '0.5rem',
        backgroundColor: 'white',
        borderRadius: '4px',
        boxShadow: '0 1px 2px rgba(0,0,0,0.05)',
    },
    memberInfo: {
        overflow: 'hidden',
    },
    memberName: {
        fontWeight: 'bold',
        fontSize: '0.9rem',
        whiteSpace: 'nowrap',
        overflow: 'hidden',
        textOverflow: 'ellipsis',
    },
    memberEmail: {
        fontSize: '0.8rem',
        color: '#6c757d',
        whiteSpace: 'nowrap',
        overflow: 'hidden',
        textOverflow: 'ellipsis',
    },
    removeBtn: {
        background: 'transparent',
        border: 'none',
        color: '#dc3545',
        fontSize: '1.2rem',
        cursor: 'pointer',
        padding: '0 0.5rem',
    },
    emptyState: {
        color: '#6c757d',
        fontStyle: 'italic',
        fontSize: '0.9rem',
    }
};

export default BoardMembersSidebar;
