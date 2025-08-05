import React from 'react';
import TaskCard from '../tasks/TaskCard';
import { Task, TaskStatus } from '../../types/types';

interface TaskColumnProps {
  status: TaskStatus;
  title: string;
  tasks: Task[];
}

const TaskColumn: React.FC<TaskColumnProps> = ({ status, title, tasks }) => {
  // Assign unique colors for each status
  const headerColors: Record<TaskStatus, string> = {
    TODO: 'from-gray-100 to-gray-200 text-gray-800',
    IN_PROGRESS: 'from-yellow-100 to-yellow-200 text-yellow-800',
    DONE: 'from-green-100 to-green-200 text-green-800',
  };

  const badgeColors: Record<TaskStatus, string> = {
    TODO: 'bg-gray-300 text-gray-700',
    IN_PROGRESS: 'bg-yellow-300 text-yellow-800',
    DONE: 'bg-green-300 text-green-800',
  };

  return (
    <div className="bg-white/80 backdrop-blur-sm rounded-2xl p-5 shadow-md border border-gray-100 hover:shadow-lg transition-all duration-300">
      {/* Column Header */}
      <h3
        className={`font-semibold text-lg mb-4 flex items-center justify-between px-3 py-2 rounded-xl bg-gradient-to-r ${headerColors[status]} shadow-sm`}
      >
        <span>{title}</span>
        <span
          className={`rounded-full px-2 py-1 text-xs font-semibold ${badgeColors[status]}`}
        >
          {tasks.length}
        </span>
      </h3>

      {/* Task List */}
      <div className="space-y-4">
        {tasks.length === 0 ? (
          <p className="text-gray-400 text-center py-6 italic animate-pulse">
            🚫 No tasks yet
          </p>
        ) : (
          tasks.map((task) => <TaskCard key={task.id} task={task} />)
        )}
      </div>
    </div>
  );
};

export default TaskColumn;
