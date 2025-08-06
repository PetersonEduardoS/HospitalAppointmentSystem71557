import { Navigate } from 'react-router-dom';
import { useAuthStore } from '../store/authStore';

interface ProtectedRouteProps {
    children: React.ReactNode;
    allowedRoles: string[];
}

const ProtectedRoute = ({ children, allowedRoles }: ProtectedRouteProps) => {
    const { token, role } = useAuthStore();

    if (!token) {
        return <Navigate to="/login" replace />;
    }

    if (!allowedRoles.includes(role!)) {
        return <Navigate to="/" replace />;
    }

    return children;
};

export default ProtectedRoute;
