import { useNavigate } from 'react-router-dom';
import { CalendarDays, UserPlus, ClipboardList, Users } from 'lucide-react';
import { useAuthStore } from '../store/authStore';

const Dashboard = () => {
    const navigate = useNavigate();
    const { role } = useAuthStore();

    return (
        <div className="min-h-screen bg-gray-100 p-8">
            <h1 className="text-3xl font-bold mb-6">Welcome to your Dashboard</h1>

            {role === 'Patient' && (
                <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                    {/* Card: Upcoming Appointments */}
                    <div className="bg-white rounded-2xl shadow p-6">
                        <div className="flex items-center mb-4">
                            <CalendarDays className="w-6 h-6 text-blue-600 mr-2" />
                            <h2 className="text-xl font-semibold">Upcoming Appointments</h2>
                        </div>
                        <p className="text-gray-600">You have no appointments scheduled.</p>
                    </div>

                    {/* Card: Book Appointment */}
                    <div className="bg-white rounded-2xl shadow p-6 flex flex-col justify-between">
                        <div>
                            <div className="flex items-center mb-4">
                                <UserPlus className="w-6 h-6 text-green-600 mr-2" />
                                <h2 className="text-xl font-semibold">Book a New Appointment</h2>
                            </div>
                            <p className="text-gray-600">Search for available doctors and schedule a consultation.</p>
                        </div>
                        <button
                            onClick={() => navigate('/doctors')}
                            className="mt-6 bg-blue-500 hover:bg-blue-600 text-white py-2 px-4 rounded"
                        >
                            Find Doctors
                        </button>
                    </div>
                </div>
            )}

            {role === 'Doctor' && (
                <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                    {/* Card: Doctor's Appointments */}
                    <div className="bg-white rounded-2xl shadow p-6">
                        <div className="flex items-center mb-4">
                            <ClipboardList className="w-6 h-6 text-purple-600 mr-2" />
                            <h2 className="text-xl font-semibold">Scheduled Consultations</h2>
                        </div>
                        <p className="text-gray-600">You have no consultations scheduled yet.</p>
                    </div>

                    {/* Card: Patient List */}
                    <div className="bg-white rounded-2xl shadow p-6 flex flex-col justify-between">
                        <div>
                            <div className="flex items-center mb-4">
                                <Users className="w-6 h-6 text-teal-600 mr-2" />
                                <h2 className="text-xl font-semibold">Your Patients</h2>
                            </div>
                            <p className="text-gray-600">Access your patient list and their information.</p>
                        </div>
                        <button
                            onClick={() => navigate('/patients')}
                            className="mt-6 bg-green-500 hover:bg-green-600 text-white py-2 px-4 rounded"
                        >
                            View Patients
                        </button>
                    </div>
                </div>
            )}
        </div>
    );
};

export default Dashboard;
