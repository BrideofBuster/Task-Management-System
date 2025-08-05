export interface User {
  id: number;
  username: string;
  email: string;
  role: string;
}
export type TaskStatus = 'TODO' | 'IN_PROGRESS' | 'DONE';
export interface Task {
  id: number;
  title: string;
  description: string;
  status: 'TODO' | 'IN_PROGRESS' | 'DONE';
  priority: 'LOW' | 'MEDIUM' | 'HIGH';
  assigneeId: number;
  assignee?: User;
  creatorId: number;
  createdAt: string;
  updatedAt: string;
  TaskStatus: string;
}

export interface LoginData {
  email: string;
  password: string;
}

export interface RegisterData {
  username: string;
  email: string;
  password: string;
confirmPassword: string;
}

export interface TaskFormData {
  title: string;
  description: string;
  status: 'TODO' | 'IN_PROGRESS' | 'DONE';
  priority: 'LOW' | 'MEDIUM' | 'HIGH';
  assigneeId: number;
}
