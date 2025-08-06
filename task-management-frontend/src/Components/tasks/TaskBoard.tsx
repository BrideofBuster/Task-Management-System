import React, { useState } from 'react';
import TaskColumn from '../tasks/TaskColumn';
import TaskForm from '../tasks/TaskForm';
import { Task, TaskStatus } from '../../types/types';
import { useTasks } from '../../context/TaskContext';
import { Button } from '@headlessui/react';
import { PlusIcon } from '@heroicons/react/24/outline';

const TaskBoard: React.FC = () => {
  const { tasks, loading, error, users } = useTasks();
  const [isFormOpen, setIsFormOpen] = useState(false);

  // ✅ New filter states
  const [filterStatus, setFilterStatus] = useState<string>('ALL');
  const [filterPriority, setFilterPriority] = useState<string>('ALL');
  const [filterAssignee, setFilterAssignee] = useState<number | 'ALL'>('ALL');

  const statuses: TaskStatus[] = ['TODO', 'IN_PROGRESS', 'DONE'];
  const statusTitles: Record<TaskStatus, string> = {
    TODO: 'To Do',
    IN_PROGRESS: 'In Progress',
    DONE: 'Done'
  };

  // ✅ Filtering tasks based on dropdown selection
  const filteredTasks = tasks.filter(task => {
    return (
      (filterStatus === 'ALL' || task.status === filterStatus) &&
      (filterPriority === 'ALL' || task.priority === filterPriority) &&
      (filterAssignee === 'ALL' || task.assigneeId === filterAssignee)
    );
  });

  if (loading) return <div className="text-center py-8 text-gray-500">Loading tasks...</div>;
  if (error) return <div className="text-center py-8 text-red-500">{error}</div>;

  return (
    <div className="bg-white/70 backdrop-blur-md p-6 rounded-2xl shadow-lg border border-gray-100 transition-all">
      
      {/* 🔹 Header Section */}
      <div className="flex justify-between items-center mb-6">
        <h2 className="text-2xl font-bold tracking-tight text-gray-800">
          Task Board
        </h2>
        <Button
          onClick={() => setIsFormOpen(true)}
          className="flex items-center gap-2 px-4 py-2 text-sm font-medium bg-gradient-to-r from-blue-600 to-indigo-600 text-white rounded-lg shadow-md hover:shadow-lg hover:scale-105 transform transition-all duration-300"
        >
          <PlusIcon className="h-5 w-5" />
          Add Task
        </Button>
      </div>

      {/* 🔹 Filter Section */}
      <div className="flex flex-wrap gap-4 mb-6 bg-gray-50 p-4 rounded-lg border border-gray-200 shadow-sm">
        <select
          value={filterStatus}
          onChange={(e) => setFilterStatus(e.target.value)}
          className="border border-gray-300 rounded-lg px-3 py-2 focus:outline-none focus:ring focus:ring-blue-300"
        >
          <option value="ALL">All Statuses</option>
          <option value="TODO">To Do</option>
          <option value="IN_PROGRESS">In Progress</option>
          <option value="DONE">Done</option>
        </select>

        <select
          value={filterPriority}
          onChange={(e) => setFilterPriority(e.target.value)}
          className="border border-gray-300 rounded-lg px-3 py-2 focus:outline-none focus:ring focus:ring-blue-300"
        >
          <option value="ALL">All Priorities</option>
          <option value="HIGH">High</option>
          <option value="MEDIUM">Medium</option>
          <option value="LOW">Low</option>
        </select>

        <select
          value={filterAssignee}
          onChange={(e) => setFilterAssignee(e.target.value === 'ALL' ? 'ALL' : Number(e.target.value))}
          className="border border-gray-300 rounded-lg px-3 py-2 focus:outline-none focus:ring focus:ring-blue-300"
        >
          <option value="ALL">All Assignees</option>
          {users.map((user) => (
            <option key={user.id} value={user.id}>{user.username}</option>
          ))}
        </select>
      </div>

      {/* 🔹 Task Columns */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        {statuses.map((status) => (
          <div
            key={status}
            className="bg-gray-50 rounded-xl border border-gray-200 shadow-sm hover:shadow-md transition-all duration-300"
          >
            <TaskColumn
              status={status}
              title={statusTitles[status]}
              tasks={filteredTasks.filter(task => task.status === status)}
            />
          </div>
        ))}
      </div>

      {/* Task Form Modal */}
      {isFormOpen && (
        <TaskForm onClose={() => setIsFormOpen(false)} />
      )}
    </div>
  );
};

export default TaskBoard;
