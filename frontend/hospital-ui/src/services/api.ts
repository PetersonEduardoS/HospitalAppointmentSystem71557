import axios from 'axios';


const api = axios.create({
    baseURL: 'https://localhost:5010/',
});


// Adiciona token JWT no header automaticamente
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// 
export const getPrescriptionsByPatient = async (patientId: number) => {
    const response = await api.get(`/api/Prescriptions/patient/${patientId}`);
    return response.data;
};


export default api;
