// src/pages/ManageUsers.tsx

import React, { useEffect, useState } from 'react';
import axios from 'axios';
import { useAuthStore } from '../store/authStore';

interface User {
    id: string;
    email: string;
    userName: string;
    role: string;
}

const ManageUsers = () => {
    const { token, role } = useAuthStore();
    const [users, setUsers] = useState<User[]>([]);

    useEffect(() => {
        fetchUsers();
    }, []);

    const fetchUsers = async () => {
        try {
            const response = await axios.get('https://localhost:5010/api/Admin/users', {
                headers: {
                    Authorization: `Bearer ${token}`,
                },
            });
            setUsers(response.data);
        } catch (error) {
            console.error('Failed to fetch users', error);
        }
    };

    const deleteUser = async (userId: string) => {
        if (!window.confirm('Are you sure you want to delete this user?')) return;

        try {
            await axios.delete(`https://localhost:5010/api/Admin/users/${userId}`, {
                headers: {
                    Authorization: `Bearer ${token}`,
                },
            });
            setUsers(users.filter((user) => user.id !== userId));
        } catch (error) {
            console.error('Failed to delete user', error);
        }
    };

    if (role !== 'Admin') {
        return <div className="text-red-600 font-bold">Access denied.</div>;
    }

    return (
        <div>
            <h2 className="text-2xl font-bold mb-4">Manage Users</h2>
            <table className="w-full border">
                <thead>
                    <tr className="bg-gray-200 text-left">
                        <th className="p-2">Email</th>
                        <th className="p-2">Username</th>
                        <th className="p-2">Role</th>
                        <th className="p-2">Actions</th>
                    </tr>
                </thead>
                <tbody>
                    {users.map((user) => (
                        <tr key={user.id} className="border-t">
                            <td className="p-2">{user.email}</td>
                            <td className="p-2">{user.userName}</td>
                            <td className="p-2">{user.role}</td>
                            <td className="p-2 space-x-2">
                                <button
                                    onClick={() => deleteUser(user.id)}
                                    className="bg-red-500 text-white px-3 py-1 rounded hover:bg-red-600"
                                >
                                    Delete
                                </button>
                                {/* TODO: add an edit button here in the future */}
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default ManageUsers;
