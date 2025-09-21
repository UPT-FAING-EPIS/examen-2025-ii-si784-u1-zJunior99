import React, { useEffect, useState } from 'react';
import { getUsers, getEvents, deleteUser, deleteEvent } from '../services/api';

const AdminPanel = () => {
    const [users, setUsers] = useState([]);
    const [events, setEvents] = useState([]);

    useEffect(() => {
        fetchUsers();
        fetchEvents();
    }, []);

    const fetchUsers = async () => {
        const response = await getUsers();
        setUsers(response.data);
    };

    const fetchEvents = async () => {
        const response = await getEvents();
        setEvents(response.data);
    };

    const handleDeleteUser = async (userId) => {
        await deleteUser(userId);
        fetchUsers();
    };

    const handleDeleteEvent = async (eventId) => {
        await deleteEvent(eventId);
        fetchEvents();
    };

    return (
        <div>
            <h1>Admin Panel</h1>
            <h2>Users</h2>
            <ul>
                {users.map(user => (
                    <li key={user.id}>
                        {user.username} 
                        <button onClick={() => handleDeleteUser(user.id)}>Delete</button>
                    </li>
                ))}
            </ul>
            <h2>Events</h2>
            <ul>
                {events.map(event => (
                    <li key={event.id}>
                        {event.name} 
                        <button onClick={() => handleDeleteEvent(event.id)}>Delete</button>
                    </li>
                ))}
            </ul>
        </div>
    );
};

export default AdminPanel;