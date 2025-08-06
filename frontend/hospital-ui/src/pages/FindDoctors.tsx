import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import Layout from '../components/Layout';
import api from '../services/api';

interface Doctor {
    id: number;
    fullName: string;
    specialty: string;
    email: string;
}

const FindDoctors = () => {
    const [doctors, setDoctors] = useState<Doctor[]>([]);
    const [search, setSearch] = useState('');
    const [specialty, setSpecialty] = useState('');

    const fetchDoctors = async () => {
        try {
            const response = await api.get('/api/Doctors', {
                params: { name: search, specialty: specialty },
            });
            setDoctors(response.data);
        } catch (error) {
            console.error('Error fetching doctors:', error);
        }
    };

    useEffect(() => {
        fetchDoctors();
    }, []);

    return (
        <Layout>
            <div className="p-6">
                <h2 className="text-2xl font-bold mb-4">Find Doctors</h2>

                <div className="flex gap-4 mb-6">
                    <input
                        type="text"
                        placeholder="Search by name"
                        value={search}
                        onChange={(e) => setSearch(e.target.value)}
                        className="border p-2 rounded w-1/3"
                    />
                    <input
                        type="text"
                        placeholder="Search by specialty"
                        value={specialty}
                        onChange={(e) => setSpecialty(e.target.value)}
                        className="border p-2 rounded w-1/3"
                    />
                    <button
                        onClick={fetchDoctors}
                        className="bg-blue-600 text-white px-4 py-2 rounded"
                    >
                        Search
                    </button>
                </div>

                <ul>
                    {doctors.length === 0 ? (
                        <p>No doctors found.</p>
                    ) : (
                        doctors.map((doctor) => (
                            <li
                                key={doctor.id}
                                className="mb-4 p-4 border rounded flex justify-between items-center"
                            >
                                <div>
                                    <h3 className="text-xl font-semibold">{doctor.fullName}</h3>
                                    <p>Specialty: {doctor.specialty}</p>
                                    <p>Email: {doctor.email}</p>
                                </div>
                                <Link
                                    to={`/book/${doctor.id}`}
                                    className="bg-green-600 text-white px-4 py-2 rounded hover:bg-green-700"
                                >
                                    Book
                                </Link>
                            </li>
                        ))
                    )}
                </ul>
            </div>
        </Layout>
    );
};

export default FindDoctors;
