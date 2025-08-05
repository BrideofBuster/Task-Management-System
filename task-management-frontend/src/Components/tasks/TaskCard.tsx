import React, { useState } from 'react';
import { Task } from '../../types/types';
import { useTasks } from '../../context/TaskContext';
import { Menu, MenuButton, MenuItem, MenuItems } from '@headlessui/react';
import { EllipsisVerticalIcon } from '@heroicons/react/24/outline';

interface TaskCardProps {
  task: Task;
}

const TaskCard: React.FC<TaskCardProps> = ({ task }) => {
  const { updateTask, deleteTask, users } = useTasks();
  const [isEditing, setIsEditing] = useState(false);
  const [editedTask, setEditedTask] = useState<Task>({ ...task });

  const handleStatusChange = (newStatus: 'TODO' | 'IN_PROGRESS' | 'DONE') => {
    updateTask(task.id, { status: newStatus });
  };

  const handleSave = () => {
    updateTask(task.id, editedTask);
    setIsEditing(false);
  };

  const assignee =
    users.find((user) => user.id === task.assigneeId)?.username || 'Unassigned';

  return (
    <div className="bg-white rounded-xl shadow-md p-5 relative border border-gray-100 hover:shadow-lg hover:scale-[1.01] transition-all duration-300">
      {/* Menu (More Options) */}
      <div className="absolute top-3 right-3">
        <Menu>
          <MenuButton className="text-gray-400 hover:text-gray-600 transition-colors">
            <EllipsisVerticalIcon className="h-5 w-5" />
          </MenuButton>
          <MenuItems className="absolute right-0 mt-2 w-40 bg-white rounded-lg shadow-lg py-1 border border-gray-100 z-10">
            <MenuItem>
              {({ active }) => (
                <button
                  onClick={() => setIsEditing(true)}
                  className={`${
                    active ? 'bg-blue-50 text-blue-700' : 'text-gray-700'
                  } block px-4 py-2 text-sm w-full text-left rounded`}
                >
                  ✏️ Edit
                </button>
              )}
            </MenuItem>
            <MenuItem>
              {({ active }) => (
                <button
                  onClick={() => deleteTask(task.id)}
                  className={`${
                    active ? 'bg-red-50 text-red-700' : 'text-red-600'
                  } block px-4 py-2 text-sm w-full text-left rounded`}
                >
                  🗑️ Delete
                </button>
              )}
            </MenuItem>
          </MenuItems>
        </Menu>
      </div>

      {isEditing ? (
        <div className="space-y-3">
          <input
            type="text"
            value={editedTask.title}
            onChange={(e) =>
              setEditedTask({ ...editedTask, title: e.target.value })
            }
            className="w-full border border-gray-300 rounded-lg p-2 focus:ring focus:ring-blue-200 focus:outline-none"
          />
          <textarea
            value={editedTask.description}
            onChange={(e) =>
              setEditedTask({ ...editedTask, description: e.target.value })
            }
            className="w-full border border-gray-300 rounded-lg p-2 focus:ring focus:ring-blue-200 focus:outline-none"
            rows={3}
          />
          <div className="flex justify-end space-x-2">
            <button
              onClick={() => setIsEditing(false)}
              className="px-4 py-2 border border-gray-300 rounded-lg hover:bg-gray-100 transition"
            >
              Cancel
            </button>
            <button
              onClick={handleSave}
              className="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition"
            >
              Save
            </button>
          </div>
        </div>
      ) : (
        <>
          {/* Task Title */}
          <h4 className="font-semibold text-lg mb-2 text-gray-800">
            {task.title}
          </h4>

          {/* Task Description */}
          <p className="text-gray-600 text-sm mb-4 line-clamp-3">
            {task.description}
          </p>

          {/* Priority and Assignee */}
          <div className="flex items-center justify-between text-sm mb-3">
           <span
  className={`px-2 py-1 rounded-md text-xs font-medium ${
    task.priority === 'HIGH'
      ? 'bg-red-100 text-red-700'
      : task.priority === 'MEDIUM'
      ? 'bg-yellow-100 text-yellow-700'
      : 'bg-green-100 text-green-700'
  }`}
>
  {task.priority}
</span>
            <span className="text-gray-500 italic">
              👤 {assignee}
            </span>
          </div>

          {/* Status Buttons */}
          <div className="mt-2 flex flex-wrap gap-2">
            {task.status !== 'TODO' && (
              <button
                onClick={() => handleStatusChange('TODO')}
                className="text-xs bg-gray-100 hover:bg-gray-200 px-3 py-1 rounded-md transition"
              >
                ⏳ Move to To Do
              </button>
            )}
            {task.status !== 'IN_PROGRESS' && (
              <button
                onClick={() => handleStatusChange('IN_PROGRESS')}
                className="text-xs bg-yellow-100 hover:bg-yellow-200 px-3 py-1 rounded-md transition"
              >
                🚧 Move to In Progress
              </button>
            )}
            {task.status !== 'DONE' && (
              <button
                onClick={() => handleStatusChange('DONE')}
                className="text-xs bg-green-100 hover:bg-green-200 px-3 py-1 rounded-md transition"
              >
                ✅ Mark as Done
              </button>
            )}
          </div>
        </>
      )}
    </div>
  );
};

export default TaskCard;
