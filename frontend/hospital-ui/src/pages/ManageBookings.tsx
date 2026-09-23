import React, { useEffect, useState } from 'react';
import axios from 'axios';
import { useAuthStore } from '../store/authStore';

interface Booking {
    id: string;
    doctorName: string;
    patientName: string;
    date: string;
    status: 'Pending' | 'Accepted' | 'Rejected';
}

const ManageBookings: React.FC = () => {
    const { token } = useAuthStore();
    const [bookings, setBookings] = useState<Booking[]>([]);
    const [filter, setFilter] = useState<string>('All');

    useEffect(() => {
        fetchBookings();
    }, []);

    const fetchBookings = () => {
        axios.get('https://localhost:5010/api/Appointments/all', {
            headers: { Authorization: `Bearer ${token}` },
        })
            .then(res => setBookings(res.data))
            .catch(err => console.error(err));
    };

    const filteredBookings = bookings.filter(b =>
        filter === 'All' ? true : b.status === filter
    );

    return (
        <div className="p-4">
            <h2 className="text-2xl font-bold mb-4">Manage Bookings</h2>

            <div className="mb-4 flex gap-2">
                {['All', 'Pending', 'Accepted', 'Rejected'].map(status => (
                    <button
                        key={status}
                        onClick={() => setFilter(status)}
                        className={`px-3 py-1 rounded ${filter === status ? 'bg-blue-600 text-white' : 'bg-gray-200'}`}
                    >
                        {status}
                    </button>
                ))}
            </div>

            <div className="space-y-3">
                {filteredBookings.map((booking) => (
                    <div key={booking.id} className="border p-3 rounded shadow">
                        <p><strong>Doctor:</strong> {booking.doctorName}</p>
                        <p><strong>Patient:</strong> {booking.patientName}</p>
                        <p><strong>Date:</strong> {new Date(booking.date).toLocaleString()}</p>
                        <p><strong>Status:</strong> {booking.status}</p>
                    </div>
                ))}
            </div>
        </div>
    );
};

export default ManageBookings;
