import { create } from 'zustand';

type Role = 'Patient' | 'Doctor' | 'Admin' | null;

interface User {
    patientId?: number;
    doctorId?: number;
}

interface AuthState {
    token: string | null;
    role: Role;
    user: User | null;
    setToken: (token: string) => void;
    setRole: (role: Role) => void;
    setUser: (user: User) => void;
    logout: () => void;
}

export const useAuthStore = create<AuthState>((set) => ({
    token: localStorage.getItem('token'),
    role: localStorage.getItem('role') as Role,
    user: JSON.parse(localStorage.getItem('user') || 'null'),

    setToken: (token: string) => {
        localStorage.setItem('token', token);
        set({ token });
    },

    setRole: (role: Role) => {
        localStorage.setItem('role', role || '');
        set({ role });
    },

    setUser: (user: User) => {
        localStorage.setItem('user', JSON.stringify(user));
        set({ user });
    },

    logout: () => {
        localStorage.removeItem('token');
        localStorage.removeItem('role');
        localStorage.removeItem('user');
        set({ token: null, role: null, user: null });
    },
}));
