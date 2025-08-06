import React, { useEffect, useState } from 'react';
import api from '../services/api';
import { useNavigate } from 'react-router-dom';

interface Patient {
    id: number;
    fullName: string;
    age: number;
    email: string;
}

const PatientsPage = () => {
    const [patients, setPatients] = useState<Patient[]>([]);
    const navigate = useNavigate();

    useEffect(() => {
        api.get('/api/patients')
            .then(response => {
                setPatients(response.data);
            })
            .catch(error => {
                console.error('Error fetching patients:', error);
            });
    }, []);

    return (
        <div className="min-h-screen bg-gray-100 p-8">
            {/* 🔙 Botão de voltar ao dashboard */}
            <div className="flex justify-end mb-4">
                <button
                    onClick={() => navigate('/dashboard')}
                    className="bg-blue-500 hover:bg-blue-600 text-white font-semibold py-2 px-4 rounded"
                >
                    Back to Dashboard
                </button>
            </div>

            <h1 className="text-3xl font-bold mb-6">Your Patients</h1>

            <div className="bg-white shadow rounded-lg overflow-hidden">
                <table className="min-w-full">
                    <thead className="bg-gray-200">
                        <tr>
                            <th className="text-left px-6 py-3">Name</th>
                            <th className="text-left px-6 py-3">Age</th>
                            <th className="text-left px-6 py-3">Email</th>
                        </tr>
                    </thead>
                    <tbody>
                        {patients.length > 0 ? (
                            patients.map((patient) => (
                                <tr key={patient.id} className="border-t hover:bg-gray-50">
                                    <td className="px-6 py-4">{patient.fullName}</td>
                                    <td className="px-6 py-4">{patient.age}</td>
                                    <td className="px-6 py-4">{patient.email}</td>
                                </tr>
                            ))
                        ) : (
                            <tr>
                                <td colSpan={3} className="text-center px-6 py-4 text-gray-500">
                                    No patients found.
                                </td>
                            </tr>
                        )}
                    </tbody>
                </table>
            </div>
        </div>
    );
};

export default PatientsPage;
