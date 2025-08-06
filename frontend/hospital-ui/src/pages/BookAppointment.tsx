import React, { useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import Layout from '../components/Layout';
import api from '../services/api';

const BookAppointment = () => {
    const { doctorId } = useParams();
    const [date, setDate] = useState('');
    const [time, setTime] = useState('');
    const [error, setError] = useState('');
    const navigate = useNavigate();

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');

        try {
            const appointmentDate = new Date(`${date}T${time}:00`).toISOString();

            await api.post('/api/Appointments', {
                doctorId: Number(doctorId),
                date: appointmentDate,
            });

            navigate('/dashboard');
        } catch (error) {
            console.error(error);
            setError('Failed to book the appointment. Please check your data.');
        }
    };

    return (
        <Layout>
            <div className="max-w-lg mx-auto mt-10 p-6 bg-white rounded shadow">
                <h2 className="text-2xl font-bold mb-4">Book Appointment</h2>

                {error && <p className="text-red-500 mb-4">{error}</p>}

                <form onSubmit={handleSubmit}>
                    <label className="block mb-2">Date:</label>
                    <input
                        type="date"
                        value={date}
                        onChange={(e) => setDate(e.target.value)}
                        required
                        className="w-full mb-4 p-2 border rounded"
                    />

                    <label className="block mb-2">Time:</label>
                    <input
                        type="time"
                        value={time}
                        onChange={(e) => setTime(e.target.value)}
                        required
                        className="w-full mb-4 p-2 border rounded"
                    />

                    <button
                        type="submit"
                        className="w-full bg-green-600 text-white py-2 rounded hover:bg-green-700 transition"
                    >
                        Confirm Appointment
                    </button>
                </form>
            </div>
        </Layout>
    );
};

export default BookAppointment;
