import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import { UserCircleIcon, ArrowRightOnRectangleIcon } from '@heroicons/react/24/outline';

const Header: React.FC = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <header className="bg-white/80 backdrop-blur-lg shadow-md sticky top-0 z-50 border-b border-gray-100">
      <div className="container mx-auto px-4 py-3 flex justify-between items-center">
  
        <Link
          to="/"
          className="text-2xl font-extrabold bg-gradient-to-r from-blue-600 to-indigo-600 text-transparent bg-clip-text hover:opacity-80 transition-opacity duration-300"
        >
          Task Manager
        </Link>


        {user && (
          <div className="flex items-center space-x-5">
         
            <div className="flex items-center space-x-2 bg-gray-100 px-3 py-1 rounded-full shadow-sm">
              <UserCircleIcon className="h-5 w-5 text-gray-600" />
              <span className="text-gray-700 font-medium">
                {user.username}
              </span>
            </div>

            
            <button
              onClick={handleLogout}
              className="flex items-center gap-1 bg-red-500 text-white px-4 py-2 rounded-lg shadow hover:bg-red-600 hover:shadow-md transform hover:scale-[1.02] transition-all duration-300"
            >
              <ArrowRightOnRectangleIcon className="h-5 w-5" />
              Logout
            </button>
          </div>
        )}
      </div>
    </header>
  );
};

export default Header;
