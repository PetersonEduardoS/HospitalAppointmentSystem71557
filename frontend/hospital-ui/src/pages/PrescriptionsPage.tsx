import React, { useEffect, useState } from 'react';
import { useAuthStore } from '../store/authStore';
import api from '../services/api';

interface Prescription {
    id: number;
    medication: string;
    dosage: string;
    instructions: string;
    dateIssued: string;
    doctor: string;
    appointmentDate: string;
}

const PrescriptionsPage = () => {
    const [prescriptions, setPrescriptions] = useState<Prescription[]>([]);
    const [loading, setLoading] = useState(true);

    const { user } = useAuthStore();
    const patientId = user?.patientId;

    const fetchPrescriptions = async () => {
        if (!patientId) {
            console.error('Patient ID not found.');
            setLoading(false);
            return;
        }

        try {
            const res = await api.get(`/api/Prescriptions/patient/${patientId}`);
            setPrescriptions(res.data);
        } catch (error) {
            console.error('Failed to fetch prescriptions', error);
        } finally {
            setLoading(false);
        }
    };


    useEffect(() => {
        fetchPrescriptions();
    }, []);

    return (
        <div className="p-6">
            <h2 className="text-2xl font-bold mb-4">My Prescriptions</h2>

            {loading ? (
                <p>Loading...</p>
            ) : prescriptions.length === 0 ? (
                <p>You have no prescriptions.</p>
            ) : (
                <ul className="space-y-4">
                    {prescriptions.map((prescription) => (
                        <li key={prescription.id} className="border p-4 rounded shadow">
                            <p><strong>Medication:</strong> {prescription.medication}</p>
                            <p><strong>Dosage:</strong> {prescription.dosage}</p>
                            <p><strong>Instructions:</strong> {prescription.instructions}</p>
                            <p><strong>Date Issued:</strong> {new Date(prescription.dateIssued).toLocaleDateString()}</p>
                            <p><strong>Doctor:</strong> {prescription.doctor}</p>
                            <p><strong>Appointment:</strong> {new Date(prescription.appointmentDate).toLocaleString()}</p>
                        </li>
                    ))}
                </ul>
            )}
        </div>
    );
};

export default PrescriptionsPage;
