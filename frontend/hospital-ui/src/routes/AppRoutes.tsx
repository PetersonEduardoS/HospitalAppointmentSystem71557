import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import LoginPage from '../pages/LoginPage';
import Dashboard from '../pages/Dashboard';
import RegisterPage from '../pages/RegisterPage';
import BookAppointment from '../pages/BookAppointment';
import ProtectedRoute from '../components/ProtectedRoute';
import FindDoctors from '../pages/FindDoctors';
import PatientsPage from '../pages/PatientsPage';
import PrescriptionsPage from '../pages/PrescriptionsPage';
import DoctorSchedule from '../pages/DoctorSchedule';
import Layout from '../components/Layout';
import ManageUsers from '../pages/ManageUsers';
import ManageBookings from '../pages/ManageBookings';

const AppRoutes = () => {
    return (
        <Router>
            <Routes>
                {/* Public routes */}
                <Route path="/" element={<LoginPage />} />
                <Route path="/login" element={<LoginPage />} />
                <Route path="/register" element={<RegisterPage />} />

                {/* Protected routes with Layout */}
                <Route
                    element={
                        <ProtectedRoute allowedRoles={['Patient', 'Doctor', 'Admin']}>
                            <Layout />
                        </ProtectedRoute>
                    }
                >
                    <Route path="/dashboard" element={<Dashboard />} />
                    <Route path="/book/:doctorId" element={<BookAppointment />} />
                    <Route path="/doctors" element={<FindDoctors />} />
                    <Route path="/prescriptions" element={<PrescriptionsPage />} />
                    <Route path="/users" element={<ManageUsers />} />
                    <Route path="/schedule" element={<DoctorSchedule />} />

                    {/* Shared route for doctors and admins */}
                    <Route
                        path="/patients"
                        element={
                            <ProtectedRoute allowedRoles={['Doctor', 'Admin']}>
                                <PatientsPage />
                            </ProtectedRoute>
                        }
                    />

                    <Route
                        path="/manage-bookings"
                        element={
                            <ProtectedRoute allowedRoles={['Admin', 'Doctor']}>
                                <ManageBookings />
                            </ProtectedRoute>
                        }
                    />
                </Route>
            </Routes>
        </Router>
    );
};

export default AppRoutes;
