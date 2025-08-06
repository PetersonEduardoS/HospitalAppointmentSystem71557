import React from 'react';
import { useAuthStore } from '../store/authStore';
import { useNavigate } from 'react-router-dom';

const Topbar = () => {
    const { role, logout } = useAuthStore();
    const navigate = useNavigate();

    const handleLogout = () => {
        logout();
        navigate('/');
    };

    return (
        <div className="bg-white shadow px-6 py-4 flex justify-between items-center">
            <span className="text-gray-700 font-semibold">Loged in as: {role}</span>
            <button onClick={handleLogout} className="bg-red-500 text-white px-4 py-1 rounded">
                logout
            </button>
        </div>
    );
};

export default Topbar;
