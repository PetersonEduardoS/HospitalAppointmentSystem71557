import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import api from '../services/api';

const RegisterPage = () => {
    const [role, setRole] = useState<'Patient' | 'Doctor'>('Patient');
    const [fullName, setFullName] = useState('');
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState('');
    const navigate = useNavigate();
    const [specialty, setSpecialty] = useState('');

    const specialties = [
        'Cardiology',
        'Dermatology',
        'Pediatrics',
        'Orthopedics',
        'Neurology',
        'Psychiatry',
        'Oncology',
        'Gynecology',
    ];


    const handleRegister = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');

        try {
            const endpoint =
                role === 'Patient'
                    ? '/api/Auth/register-patient'
                    : '/api/Auth/register-doctor';

            const payload =
                role === 'Patient'
                    ? {
                        fullName, email, password, dateOfBirth: '1995-08-06T00:00:00Z'
                    }:
                    {
                        username: email, fullName, email, password, specialty
                    };


            await api.post(endpoint, payload);
            navigate('/');
        } catch (err) {
            console.error(err);
            setError('Registration failed. Please try again.');
        }
    };

    return (
        <div className="flex items-center justify-center h-screen bg-gray-100">
            <form onSubmit={handleRegister} className="bg-white p-8 rounded shadow-md w-96">
                <h2 className="text-2xl font-bold mb-4 text-center">Register</h2>

                {error && <p className="text-red-500 mb-4">{error}</p>}

                <div className="mb-4">
                    <label className="block mb-1 text-gray-700">Role</label>
                    <select
                        value={role}
                        onChange={(e) => setRole(e.target.value as 'Patient' | 'Doctor')}
                        className="w-full p-2 border rounded"
                    >
                        <option value="Patient">Patient</option>
                        <option value="Doctor">Doctor</option>
                    </select>
                </div>

                {role === 'Doctor' && (
                    <select
                        className="w-full mb-4 p-2 border rounded"
                        value={specialty}
                        onChange={(e) => setSpecialty(e.target.value)}
                        required
                    >
                        <option value="" disabled>Select Specialty</option>
                        {specialties.map((spec) => (
                            <option key={spec} value={spec}>
                                {spec}
                            </option>
                        ))}
                    </select>
                )}

                <input
                    type="text"
                    placeholder="Full Name"
                    value={fullName}
                    onChange={(e) => setFullName(e.target.value)}
                    required
                    className="w-full mb-4 p-2 border rounded"
                />

                <input
                    type="email"
                    placeholder="Email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    required
                    className="w-full mb-4 p-2 border rounded"
                />

                <input
                    type="password"
                    placeholder="Password"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    required
                    className="w-full mb-6 p-2 border rounded"
                />

                <button
                    type="submit"
                    className="w-full bg-green-600 text-white py-2 rounded hover:bg-green-700 transition"
                >
                    Register
                </button>

                <div className="mt-4 text-center">
                    <button
                        type="button"
                        onClick={() => navigate('/')}
                        className="text-blue-500 hover:underline"
                    >
                        Back to Login
                    </button>
                </div>
            </form>
        </div>
    );
};

export default RegisterPage;
