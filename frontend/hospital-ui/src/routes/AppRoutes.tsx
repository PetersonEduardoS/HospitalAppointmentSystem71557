import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import LoginPage from '../pages/LoginPage';
import Dashboard from '../pages/Dashboard';
import RegisterPage from '../pages/RegisterPage';
import BookAppointment from '../pages/BookAppointment';
import ProtectedRoute from '../components/ProtectedRoute';
import FindDoctors from '../pages/FindDoctors';
import PatientsPage from '../pages/PatientsPage'; 



const AppRoutes = () => {
    return (
        <Router>
            <Routes>
                <Route path="/" element={<LoginPage />} />
                <Route path="/login" element={<LoginPage />} />
                <Route path="/register" element={<RegisterPage />} />

                <Route
                    path="/dashboard"
                    element={
                        <ProtectedRoute allowedRoles={['Patient', 'Doctor', 'Admin']}>
                            <Dashboard />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/book/:doctorId"
                    element={
                        <ProtectedRoute allowedRoles={['Patient']}>
                            <BookAppointment />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/doctors"
                    element={
                        <ProtectedRoute allowedRoles={['Patient']}>
                            <FindDoctors />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/patients"
                    element={
                        <ProtectedRoute allowedRoles={['Doctor']}>
                            <PatientsPage />
                        </ProtectedRoute>
                    }
                />
            </Routes>
        </Router>
    );
};

export default AppRoutes;
