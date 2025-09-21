import React, { useEffect, useState } from 'react';
import { getUserBets, getUserBalance } from '../services/api';

const UserPanel = () => {
    const [bets, setBets] = useState([]);
    const [balance, setBalance] = useState(0);
    const userId = 1; // Replace with actual user ID from authentication context

    useEffect(() => {
        const fetchUserData = async () => {
            try {
                const userBets = await getUserBets(userId);
                const userBalance = await getUserBalance(userId);
                setBets(userBets);
                setBalance(userBalance);
            } catch (error) {
                console.error('Error fetching user data:', error);
            }
        };

        fetchUserData();
    }, [userId]);

    return (
        <div className="user-panel">
            <h2>User Panel</h2>
            <div className="balance">
                <h3>Balance: ${balance}</h3>
            </div>
            <div className="bets-history">
                <h3>Bets History</h3>
                <ul>
                    {bets.map(bet => (
                        <li key={bet.id}>
                            Event ID: {bet.eventId}, Amount: ${bet.amount}
                        </li>
                    ))}
                </ul>
            </div>
        </div>
    );
};

export default UserPanel;