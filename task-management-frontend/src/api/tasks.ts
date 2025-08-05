import api from './axiosConfig';
import { Task, TaskFormData,User  } from '../types/types';

export const tasksApi = {
  getTasks: (status?: string, assignee?: number) => 
    api.get<Task[]>('/tasks', { params: { status, assignee } }),
  createTask: (data: TaskFormData) => api.post<Task>('/tasks', data),
  updateTask: (id: number, data: Partial<TaskFormData>) => 
    api.put<Task>(`/tasks/${id}`, data),
  deleteTask: (id: number) => api.delete(`/tasks/${id}`),
  getUsers: () => api.get<User[]>('/users'),
};
