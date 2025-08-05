import React, { createContext, useContext, useEffect, useState, ReactNode } from 'react';
import { tasksApi } from '../api/tasks';
import { Task, User, TaskFormData } from '../types/types';


interface TaskContextType {
  tasks: Task[];
  users: User[];
  loading: boolean;
  error: string | null;
  fetchTasks: () => Promise<void>;
  fetchUsers: () => Promise<void>;
  createTask: (data: TaskFormData) => Promise<Task>;
  updateTask: (id: number, data: Partial<Task>) => Promise<void>;
  deleteTask: (id: number) => Promise<void>;
}

const TaskContext = createContext<TaskContextType | undefined>(undefined);

export const TaskProvider: React.FC<{ children: ReactNode }> = ({ children }) => {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [users, setUsers] = useState<User[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchTasks = async () => {
    setLoading(true);
    try {
      const response = await tasksApi.getTasks();
      setTasks(response.data);
    } catch (err) {
      setError('Failed to fetch tasks');
    } finally {
      setLoading(false);
    }
  };

  const fetchUsers = async () => {
    try {
      debugger
      const response = await tasksApi.getUsers();
      setUsers(response.data);
    } catch (err) {
      setError('Failed to fetch users');
    }
  };

  const createTask = async (data: TaskFormData) => {
    try {
      const response = await tasksApi.createTask(data);
      setTasks(prev => [...prev, response.data]);
      return response.data;
    } catch (err) {
      setError('Failed to create task');
      throw err;
    }
  };

  const updateTask = async (id: number, data: Partial<Task>) => {
    try {
      await tasksApi.updateTask(id, data);
      setTasks(prev => prev.map(task => 
        task.id === id ? { ...task, ...data, updatedAt: new Date().toISOString() } : task
      ));
    } catch (err) {
      setError('Failed to update task');
      throw err;
    }
  };

  const deleteTask = async (id: number) => {
    try {
      await tasksApi.deleteTask(id);
      setTasks(prev => prev.filter(task => task.id !== id));
    } catch (err) {
      setError('Failed to delete task');
      throw err;
    }
  };

  useEffect(() => {
    fetchTasks();
    fetchUsers();
  }, []);

  return (
    <TaskContext.Provider
      value={{ 
        tasks, 
        users, 
        loading, 
        error, 
        fetchTasks, 
        fetchUsers, 
        createTask, 
        updateTask, 
        deleteTask 
      }}
    >
      {children}
    </TaskContext.Provider>
  );
};

export const useTasks = () => {
  const context = useContext(TaskContext);
  if (context === undefined) {
    throw new Error('useTasks must be used within a TaskProvider');
  }
  return context;
};

