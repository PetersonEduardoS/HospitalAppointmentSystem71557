import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { CalendarDays, UserPlus } from 'lucide-react';
import { useAuthStore } from '../store/authStore';
import api from '../services/api';

interface Appointment {
    id: number;
    date: string;
    status: string;
    doctor?: {
        fullName: string;
        specialty: string;
    };
}

const Dashboard = () => {
    const navigate = useNavigate();
    const { role } = useAuthStore();
    const [appointments, setAppointments] = useState<Appointment[]>([]);
    const [error, setError] = useState('');

    const fetchAppointments = async () => {
        try {
            const response = await api.get('/api/Appointments/upcoming');
            setAppointments(response.data);
        } catch (error) {
            console.error('Error fetching appointments:', error);
        }
    };

    const cancelAppointment = async (appointmentId: number) => {
        setError('');
        try {
            await api.delete(`/api/Appointments/cancel/${appointmentId}`);
            fetchAppointments();
        } catch (err: any) {
            const message = err.response?.data?.message || 'Failed to cancel appointment.';
            setError(message);
        }
    };

    const updateAppointmentStatus = async (appointmentId: number, newStatus: string) => {
        try {
            await api.put(`/api/Appointments/update-status/${appointmentId}`, newStatus, {
                headers: {
                    'Content-Type': 'application/json',
                },
            });
            fetchAppointments();
        } catch (err) {
            console.error('Error updating appointment status:', err);
        }
    };

    useEffect(() => {
        if (role === 'Patient' || role === 'Doctor') {
            fetchAppointments();
        }
    }, [role]);

    return (
        <div className="p-8 flex-1">
            <h1 className="text-3xl font-bold mb-6">Welcome to your Dashboard</h1>

            {(role === 'Patient' || role === 'Doctor') && (
                <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                    {/* Upcoming Appointments Card */}
                    <div className="bg-white rounded-2xl shadow p-6">
                        <div className="flex items-center mb-4">
                            <CalendarDays className="w-6 h-6 text-blue-600 mr-2" />
                            <h2 className="text-xl font-semibold">Upcoming Appointments</h2>
                        </div>

                        {error && <p className="text-red-500 mb-4">{error}</p>}

                        {appointments.length === 0 ? (
                            <p className="text-gray-600">You have no appointments scheduled.</p>
                        ) : (
                            <ul>
                                {appointments.map((appointment) => (
                                    <li key={appointment.id} className="mb-3 border-b pb-2">
                                        <p>
                                            <strong>Date:</strong> {new Date(appointment.date).toLocaleString()}
                                        </p>
                                        {role === 'Patient' && (
                                            <p>
                                                <strong>Doctor:</strong>{' '}
                                                {appointment.doctor?.fullName || 'N/A'} ({appointment.doctor?.specialty || 'N/A'})
                                            </p>
                                        )}
                                        <p>
                                            <strong>Status:</strong> {appointment.status}
                                        </p>

                                        {role === 'Doctor' && appointment.status === 'Pending' && (
                                            <div className="mt-2 flex gap-2">
                                                <button
                                                    onClick={() => updateAppointmentStatus(appointment.id, 'Accepted')}
                                                    className="bg-green-500 hover:bg-green-600 text-white py-1 px-3 rounded"
                                                >
                                                    Accept
                                                </button>
                                                <button
                                                    onClick={() => updateAppointmentStatus(appointment.id, 'Refused')}
                                                    className="bg-red-500 hover:bg-red-600 text-white py-1 px-3 rounded"
                                                >
                                                    Refuse
                                                </button>
                                            </div>
                                        )}

                                        {role === 'Patient' && appointment.status !== 'Cancelled' && (
                                            <button
                                                onClick={() => cancelAppointment(appointment.id)}
                                                className="mt-2 bg-red-500 hover:bg-red-600 text-white py-1 px-3 rounded"
                                            >
                                                Cancel Appointment
                                            </button>
                                        )}
                                    </li>
                                ))}
                            </ul>
                        )}
                    </div>

                    {/* Book Appointment Card */}
                    {role === 'Patient' && (
                        <div className="bg-white rounded-2xl shadow p-6 flex flex-col justify-between">
                            <div>
                                <div className="flex items-center mb-4">
                                    <UserPlus className="w-6 h-6 text-green-600 mr-2" />
                                    <h2 className="text-xl font-semibold">Book a New Appointment</h2>
                                </div>
                                <p className="text-gray-600">
                                    Search for available doctors and schedule a consultation.
                                </p>
                            </div>
                            <button
                                onClick={() => navigate('/doctors')}
                                className="mt-6 bg-blue-500 hover:bg-blue-600 text-white py-2 px-4 rounded"
                            >
                                Find Doctors
                            </button>
                        </div>
                    )}
                </div>
            )}
        </div>
    );
};

export default Dashboard;
