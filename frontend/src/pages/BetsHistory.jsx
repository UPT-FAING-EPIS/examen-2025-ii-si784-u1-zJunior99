import React, { useEffect, useState } from 'react';
import { getUserBets } from '../services/api';

const BetsHistory = () => {
    const [bets, setBets] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        const fetchBets = async () => {
            try {
                const userId = localStorage.getItem('userId'); // Assuming userId is stored in localStorage after login
                const response = await getUserBets(userId);
                setBets(response.data);
            } catch (err) {
                setError('Error fetching bets');
            } finally {
                setLoading(false);
            }
        };

        fetchBets();
    }, []);

    if (loading) {
        return <div>Loading...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    return (
        <div>
            <h1>Historial de Apuestas</h1>
            <table>
                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Evento</th>
                        <th>Monto</th>
                        <th>Fecha</th>
                        <th>Resultado</th>
                    </tr>
                </thead>
                <tbody>
                    {bets.map(bet => (
                        <tr key={bet.id}>
                            <td>{bet.id}</td>
                            <td>{bet.eventId}</td>
                            <td>{bet.amount}</td>
                            <td>{new Date(bet.date).toLocaleString()}</td>
                            <td>{bet.result}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default BetsHistory;