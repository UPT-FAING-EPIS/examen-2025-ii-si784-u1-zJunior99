import React, { useEffect, useState } from 'react';
import { getBalance } from '../services/api';

const Balance = () => {
    const [balance, setBalance] = useState(0);
    const [loading, setLoading] = useState(true);
    const userId = localStorage.getItem('userId'); // Assuming userId is stored in localStorage

    useEffect(() => {
        const fetchBalance = async () => {
            try {
                const response = await getBalance(userId);
                setBalance(response.amount);
            } catch (error) {
                console.error('Error fetching balance:', error);
            } finally {
                setLoading(false);
            }
        };

        fetchBalance();
    }, [userId]);

    if (loading) {
        return <div>Loading...</div>;
    }

    return (
        <div>
            <h1>Tu Saldo</h1>
            <p>Saldo disponible: ${balance}</p>
        </div>
    );
};

export default Balance;