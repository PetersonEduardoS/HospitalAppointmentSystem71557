import { create } from 'zustand';

type Role = 'Patient' | 'Doctor' | 'Admin' | null;

interface AuthState {
    token: string | null;
    role: Role;
    setToken: (token: string) => void;
    setRole: (role: Role) => void;
    logout: () => void;
}

export const useAuthStore = create<AuthState>((set) => ({
    token: localStorage.getItem('token'),
    role: localStorage.getItem('role') as Role,

    setToken: (token: string) => {
        localStorage.setItem('token', token);
        set({ token });
    },

    setRole: (role: Role) => {
        localStorage.setItem('role', role || '');
        set({ role });
    },

    logout: () => {
        localStorage.removeItem('token');
        localStorage.removeItem('role');
        set({ token: null, role: null });
    },
}));
