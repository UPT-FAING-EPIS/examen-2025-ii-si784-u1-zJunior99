import React, { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import api from '../services/api';

const EventDetail = () => {
    const { id } = useParams();
    const [event, setEvent] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        const fetchEventDetails = async () => {
            try {
                const response = await api.get(`/events/${id}`);
                setEvent(response.data);
            } catch (err) {
                setError('Error fetching event details');
            } finally {
                setLoading(false);
            }
        };

        fetchEventDetails();
    }, [id]);

    if (loading) {
        return <div>Loading...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    return (
        <div>
            <h1>{event.name}</h1>
            <p>Date: {new Date(event.date).toLocaleString()}</p>
            <h2>Odds</h2>
            <ul>
                {event.odds.map((odd, index) => (
                    <li key={index}>{odd.type}: {odd.value}</li>
                ))}
            </ul>
        </div>
    );
};

export default EventDetail;