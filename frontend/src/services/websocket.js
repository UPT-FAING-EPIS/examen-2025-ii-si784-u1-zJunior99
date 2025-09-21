import { io } from 'socket.io-client';

const SOCKET_URL = 'http://localhost:5000'; // Cambiar a la URL del servidor en producción
const socket = io(SOCKET_URL);

const subscribeToOdds = (callback) => {
    socket.on('oddsUpdate', (data) => {
        callback(data);
    });
};

const subscribeToResults = (callback) => {
    socket.on('resultsUpdate', (data) => {
        callback(data);
    });
};

const disconnect = () => {
    socket.disconnect();
};

export { subscribeToOdds, subscribeToResults, disconnect };