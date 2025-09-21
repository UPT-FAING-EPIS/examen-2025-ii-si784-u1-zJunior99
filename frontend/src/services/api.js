import axios from 'axios';

const API_URL = 'http://localhost:5000/api'; // Cambiar según la configuración del backend

// Función para registrar un nuevo usuario
export const registerUser = async (userData) => {
    const response = await axios.post(`${API_URL}/auth/register`, userData);
    return response.data;
};

// Función para iniciar sesión
export const loginUser = async (credentials) => {
    const response = await axios.post(`${API_URL}/auth/login`, credentials);
    return response.data;
};

// Función para obtener eventos deportivos
export const getEvents = async () => {
    const response = await axios.get(`${API_URL}/events`);
    return response.data;
};

// Función para obtener detalles de un evento
export const getEventById = async (eventId) => {
    const response = await axios.get(`${API_URL}/events/${eventId}`);
    return response.data;
};

// Función para realizar una apuesta
export const placeBet = async (betData) => {
    const response = await axios.post(`${API_URL}/bets`, betData);
    return response.data;
};

// Función para obtener apuestas de un usuario
export const getUserBets = async (userId) => {
    const response = await axios.get(`${API_URL}/bets/${userId}`);
    return response.data;
};

// Función para depositar saldo
export const depositBalance = async (depositData) => {
    const response = await axios.post(`${API_URL}/balance/deposit`, depositData);
    return response.data;
};

// Función para retirar saldo
export const withdrawBalance = async (withdrawData) => {
    const response = await axios.post(`${API_URL}/balance/withdraw`, withdrawData);
    return response.data;
};

// Función para obtener el saldo de un usuario
export const getBalance = async (userId) => {
    const response = await axios.get(`${API_URL}/balance/${userId}`);
    return response.data;
};