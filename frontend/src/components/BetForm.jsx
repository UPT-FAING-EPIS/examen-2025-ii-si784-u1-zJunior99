import React, { useState, useEffect } from 'react';
import { placeBet } from '../services/api';

const BetForm = ({ eventId }) => {
    const [amount, setAmount] = useState('');
    const [message, setMessage] = useState('');
    const [loading, setLoading] = useState(false);

    const handleSubmit = async (e) => {
        e.preventDefault();
        setLoading(true);
        setMessage('');

        try {
            const response = await placeBet(eventId, amount);
            if (response.success) {
                setMessage('Apuesta realizada con éxito.');
                setAmount('');
            } else {
                setMessage('Error al realizar la apuesta. Inténtalo de nuevo.');
            }
        } catch (error) {
            setMessage('Error en la conexión. Inténtalo más tarde.');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div>
            <h2>Realizar Apuesta</h2>
            <form onSubmit={handleSubmit}>
                <div>
                    <label>Monto:</label>
                    <input
                        type="number"
                        value={amount}
                        onChange={(e) => setAmount(e.target.value)}
                        required
                    />
                </div>
                <button type="submit" disabled={loading}>
                    {loading ? 'Cargando...' : 'Apostar'}
                </button>
            </form>
            {message && <p>{message}</p>}
        </div>
    );
};

export default BetForm;