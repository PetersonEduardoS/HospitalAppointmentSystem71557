import React, { useEffect, useState } from 'react';
import api from '../services/api';

interface Appointment {
    id: number;
    date: string;
    status: string;
    patient?: {
        fullName: string;
    };
}

const DoctorSchedule = () => {
    const [appointments, setAppointments] = useState<Appointment[]>([]);
    const [medication, setMedication] = useState('');
    const [dosage, setDosage] = useState('');
    const [instructions, setInstructions] = useState('');
    const [selectedAppointmentId, setSelectedAppointmentId] = useState<number | null>(null);
    const [successMessage, setSuccessMessage] = useState('');

    const fetchAppointments = async () => {
        try {
            const response = await api.get('/api/Appointments/upcoming');
            setAppointments(response.data);
        } catch (error) {
            console.error('Failed to fetch appointments', error);
        }
    };

    const submitPrescription = async () => {
        if (!selectedAppointmentId || !medication.trim() || !dosage.trim() || !instructions.trim()) return;

        try {
            await api.post('/api/Prescriptions', {
                appointmentId: selectedAppointmentId,
                medication: medication,
                dosage: dosage,
                instructions: instructions,
            });

            setMedication('');
            setDosage('');
            setInstructions('');
            setSelectedAppointmentId(null);
            setSuccessMessage('Prescription added successfully!');
            setTimeout(() => setSuccessMessage(''), 3000);
        } catch (error) {
            console.error('Failed to add prescription', error);
        }
    };

    useEffect(() => {
        fetchAppointments();
    }, []);

    return (
        <div className="p-6">
            <h2 className="text-2xl font-bold mb-4">My Schedule</h2>

            {successMessage && (
                <div className="mb-4 p-2 bg-green-100 text-green-800 rounded">
                    {successMessage}
                </div>
            )}

            {appointments.length === 0 ? (
                <p>No upcoming appointments.</p>
            ) : (
                <ul className="space-y-4">
                    {appointments.map((appt) => (
                        <li key={appt.id} className="border p-4 rounded shadow">
                            <p><strong>Date:</strong> {new Date(appt.date).toLocaleString()}</p>
                            <p><strong>Patient:</strong> {appt.patient?.fullName || 'N/A'}</p>
                            <p><strong>Status:</strong> {appt.status}</p>

                            {appt.status === 'Accepted' && (
                                <>
                                    <button
                                        onClick={() =>
                                            setSelectedAppointmentId(
                                                selectedAppointmentId === appt.id ? null : appt.id
                                            )
                                        }
                                        className="mt-2 bg-blue-600 text-white py-1 px-3 rounded"
                                    >
                                        {selectedAppointmentId === appt.id
                                            ? 'Cancel'
                                            : 'Add Prescription'}
                                    </button>

                                    {selectedAppointmentId === appt.id && (
                                        <div className="mt-4">
                                            <input
                                                className="w-full p-2 border rounded mb-2"
                                                placeholder="Medication (e.g. Amoxicillin 500mg)"
                                                value={medication}
                                                onChange={(e) => setMedication(e.target.value)}
                                            />
                                            <input
                                                className="w-full p-2 border rounded mb-2"
                                                placeholder="Dosage (e.g. 1 tablet every 8 hours)"
                                                value={dosage}
                                                onChange={(e) => setDosage(e.target.value)}
                                            />
                                            <textarea
                                                className="w-full p-2 border rounded mb-2"
                                                placeholder="Instructions"
                                                value={instructions}
                                                onChange={(e) => setInstructions(e.target.value)}
                                            />

                                            <button
                                                onClick={submitPrescription}
                                                className="bg-green-600 text-white py-1 px-4 rounded hover:bg-green-700"
                                            >
                                                Submit
                                            </button>
                                        </div>
                                    )}
                                </>
                            )}
                        </li>
                    ))}
                </ul>
            )}
        </div>
    );
};

export default DoctorSchedule;
