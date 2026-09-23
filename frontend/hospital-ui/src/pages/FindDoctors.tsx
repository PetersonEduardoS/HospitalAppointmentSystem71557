import React, { useEffect, useState } from 'react';
import axios from 'axios';
import { useNavigate } from 'react-router-dom';
import { useAuthStore } from '../store/authStore';
import EditDoctorModal from '../components/EditDoctorModal';

interface Doctor {
    id: string;
    fullName: string;
    specialty: string;
    email: string;
}

const FindDoctors: React.FC = () => {
    const [doctors, setDoctors] = useState<Doctor[]>([]);
    const [editingDoctor, setEditingDoctor] = useState<Doctor | null>(null);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);

    const { token, role } = useAuthStore();
    const navigate = useNavigate();

    const fetchDoctors = async () => {

        if (!token) {
            setError("Login required.");
            setLoading(false);
            return;
        }

        try {
            setLoading(true);
            const res = await axios.get('https://localhost:5010/api/Doctors', {
                headers: { Authorization: `Bearer ${token}` },
            });
            setDoctors(res.data);
        } catch (err: any) {
            console.error("Failed to fetch doctors:", err);
            if (err.response?.status === 401) {
                setError("Unauthorized. Please log in again.");
            } else if (err.response?.status === 403) {
                setError("Access denied. You are not allowed to view doctors.");
            } else {
                setError("Failed to load doctors.");
            }
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchDoctors();
    }, []);

    const handleDelete = async (id: string) => {
        if (!window.confirm("Are you sure you want to delete this doctor?")) return;

        try {
            await axios.delete(`https://localhost:5010/api/Doctors/${id}`, {
                headers: { Authorization: `Bearer ${token}` },
            });
            setDoctors(prev => prev.filter(doc => doc.id !== id));
        } catch (err) {
            console.error(err);
            alert("Error deleting doctor.");
        }
    };

    const handleEditClick = (doctor: Doctor) => {
        setEditingDoctor(doctor);
    };

    const handleSave = async (updatedDoctor: Doctor) => {
        try {
            await axios.put(`https://localhost:5010/api/Doctors/${updatedDoctor.id}`, updatedDoctor, {
                headers: {
                    Authorization: `Bearer ${token}`,
                },
            });
            fetchDoctors();
            setEditingDoctor(null);
        } catch (error) {
            console.error(error);
            alert("Error updating doctor");
        }
    };

    return (
        <div className="p-4">
            <h2 className="text-2xl font-bold mb-4">Find Doctors</h2>

            {loading && <p>Loading doctors...</p>}
            {error && <p className="text-red-500">{error}</p>}

            {!loading && doctors.length === 0 && (
                <p className="text-gray-500">No doctors found.</p>
            )}

            <div className="space-y-4">
                {doctors.map((doc) => (
                    <div key={doc.id} className="border p-4 rounded shadow">
                        <h3 className="text-lg font-semibold">{doc.fullName}</h3>
                        <p>Specialty: {doc.specialty}</p>
                        <p>Email: {doc.email}</p>
                        <div className="mt-2 flex gap-2">
                            <button
                                onClick={() => navigate(`/book/${doc.id}`)}
                                className="bg-green-600 text-white px-3 py-1 rounded hover:bg-green-700"
                            >
                                Book
                            </button>
                            {role === 'Admin' && (
                                <>
                                    <button
                                        onClick={() => handleEditClick(doc)}
                                        className="bg-blue-600 text-white px-3 py-1 rounded hover:bg-blue-700"
                                    >
                                        Edit
                                    </button>
                                    <button
                                        onClick={() => handleDelete(doc.id)}
                                        className="bg-red-600 text-white px-3 py-1 rounded hover:bg-red-700"
                                    >
                                        Delete
                                    </button>
                                </>
                            )}
                        </div>
                    </div>
                ))}
            </div>

            {editingDoctor && (
                <EditDoctorModal
                    doctor={editingDoctor}
                    onClose={() => setEditingDoctor(null)}
                    onSave={handleSave}
                />
            )}
        </div>
    );
};

export default FindDoctors;
