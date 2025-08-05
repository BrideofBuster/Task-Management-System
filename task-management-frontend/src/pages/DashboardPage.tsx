import React from 'react';
import TaskBoard from '../Components/tasks/TaskBoard';
import Header from '../Components/ui/Header';

const DashboardPage: React.FC = () => {
  return (
    <div className="min-h-screen bg-gradient-to-br from-gray-50 to-gray-100 text-gray-800">
      <Header />
      <main className="container mx-auto px-6 py-8">
        <div className="flex items-center justify-between mb-8">
          <h1 className="text-3xl font-extrabold tracking-tight text-gray-900">
            Task Dashboard
          </h1>
       
        </div>
        <div className="bg-white shadow-lg rounded-2xl p-6 border border-gray-100 hover:shadow-xl transition-all duration-300">
          <TaskBoard />
        </div>
      </main>
    </div>
  );
};

export default DashboardPage;
