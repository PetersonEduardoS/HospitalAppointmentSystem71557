import React from 'react';
import { Link } from 'react-router-dom';
import { useAuthStore } from '../store/authStore';

const Sidebar = () => {
    const { role } = useAuthStore();

    return (
        <div className="w-64 h-full bg-blue-700 text-white p-4">
            <h2 className="text-xl font-bold mb-6">HospitalApp</h2>

            <ul className="space-y-3">
                {role === 'Patient' && (
                    <>
                        <li><Link to="/dashboard">Dashboard</Link></li>
                        <li><Link to="/doctors">Find Doctors</Link></li>
                    </>
                )}

                {role === 'Doctor' && (
                    <>
                        <li><Link to="/dashboard">Dashboard</Link></li>
                        <li><Link to="/schedule">My Schedule</Link></li>
                    </>
                )}

                {role === 'Admin' && (
                    <>
                        <li><Link to="/dashboard">Dashboard</Link></li>
                        <li><Link to="/users">Manage Users</Link></li>
                        <li><Link to="/doctors">Manage Doctors</Link></li>
                    </>
                )}
            </ul>
        </div>
    );
};

export default Sidebar;
