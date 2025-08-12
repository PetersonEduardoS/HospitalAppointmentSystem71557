import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import api from '../services/api';
import { useAuthStore } from '../store/authStore';

const LoginPage = () => {
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState('');
    const navigate = useNavigate();

    const { setToken, setRole, setUser } = useAuthStore();

    const handleLogin = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');

        try {
            const response = await api.post('/api/Auth/login', {
                email,
                password,
            });

            console.log("Login response:", response.data);

            const { token, role, patientId, doctorId } = response.data;

            setToken(token);
            setRole(role);
            setUser({ patientId, doctorId });


            navigate('/dashboard');
        } catch (error) {
            console.error("Login error:", error);
            setError('Invalid email or password.');
        }
    };

    return (
        <div className="flex flex-col items-center justify-center h-screen bg-gray-100">
            <div className="bg-white shadow-md rounded px-8 pt-6 pb-8 w-96">
                <h2 className="text-2xl font-bold mb-4 text-center">Login</h2>
                {error && <p className="text-red-500 mb-4 text-center">{error}</p>}

                <form onSubmit={handleLogin}>
                    <input
                        className="w-full mb-4 p-2 border rounded"
                        type="email"
                        placeholder="Email"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        required
                    />
                    <input
                        className="w-full mb-4 p-2 border rounded"
                        type="password"
                        placeholder="Password"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        required
                    />
                    <button
                        className="bg-blue-500 text-white w-full py-2 rounded hover:bg-blue-600"
                        type="submit"
                    >
                        Sign In
                    </button>

                    <div className="mt-4 text-center">
                        <p className="text-sm">
                            Don't have an account?{' '}
                            <a href="/register" className="text-blue-500 hover:underline">
                                Register
                            </a>
                        </p>
                    </div>
                </form>
            </div>
        </div>
    );
};

export default LoginPage;
