import api from './axiosConfig';
import { LoginData, RegisterData } from '../types/types';

export const authApi = {
  register: (data: RegisterData) => api.post('/auth/register', data),
  login: (data: LoginData) => api.post('/auth/login', data),
};

