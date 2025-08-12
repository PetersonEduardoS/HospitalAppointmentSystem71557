import React from 'react';
import { NavLink } from 'react-router-dom';
import { useAuthStore } from '../store/authStore';

const Sidebar = () => {
    const { role } = useAuthStore();

    const linkClass = ({ isActive }: { isActive: boolean }) =>
        `block px-4 py-2 rounded hover:bg-blue-800 ${isActive ? 'bg-blue-900 font-semibold' : ''}`;

    return (
        <div className="w-64 h-full bg-blue-700 text-white p-4">
            <h2 className="text-xl font-bold mb-6">HospitalApp</h2>

            <ul className="space-y-2">
                {role === 'Patient' && (
                    <>
                        <li>
                            <NavLink to="/dashboard" className={linkClass}>Dashboard</NavLink>
                        </li>
                        <li>
                            <NavLink to="/doctors" className={linkClass}>Find Doctors</NavLink>
                        </li>
                        <li>
                            <NavLink to="/prescriptions" className={linkClass}>My Prescriptions</NavLink>
                        </li>
                    </>
                )}

                {role === 'Doctor' && (
                    <>
                        <li>
                            <NavLink to="/dashboard" className={linkClass}>Dashboard</NavLink>
                        </li>
                        <li>
                            <NavLink to="/schedule" className={linkClass}>My Schedule</NavLink>
                        </li>
                    </>
                )}

                {role === 'Admin' && (
                    <>
                        <li>
                            <NavLink to="/dashboard" className={linkClass}>Dashboard</NavLink>
                        </li>
                        <li>
                            <NavLink to="/users" className={linkClass}>Manage Users</NavLink>
                        </li>
                        <li>
                            <NavLink to="/doctors" className={linkClass}>Manage Doctors</NavLink>
                        </li>
                    </>
                )}

                {role === 'Doctor' && (
                    <li>
                        <NavLink to="/patients" className={linkClass}>
                            All Patients
                        </NavLink>
                    </li>
                )}

                {(role === "Admin" || role === "Doctor") && (
                    <li>
                        <NavLink to="/manage-bookings" className={linkClass}>
                            Manage Bookings
                        </NavLink>

                    </li>
                )}


            </ul>
        </div>
    );
};

export default Sidebar;
