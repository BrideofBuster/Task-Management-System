import React from 'react';
import { useForm } from 'react-hook-form';
import { LoginData } from '../../types/types';
import { Link } from 'react-router-dom';

interface LoginFormProps {
  onSubmit: (data: LoginData) => void;
}

const LoginForm: React.FC<LoginFormProps> = ({ onSubmit }) => {
  const { register, handleSubmit, formState: { errors } } = useForm<LoginData>();

  return (
    <div className="max-w-md mx-auto bg-white/80 backdrop-blur-lg rounded-2xl shadow-lg p-8 border border-gray-100">
   
      <h2 className="text-2xl font-bold text-gray-800 text-center mb-6">
        🔐 Sign In
      </h2>

      {/* Form */}
      <form onSubmit={handleSubmit(onSubmit)} className="space-y-5">
      
        <div>
          <label htmlFor="email" className="block text-sm font-semibold text-gray-700 mb-1">
            Email Address
          </label>
          <input
            id="email"
            type="email"
            placeholder="Enter your email"
            {...register('email', { required: 'Email is required' })}
            className={`mt-1 block w-full rounded-lg border ${
              errors.email ? 'border-red-500' : 'border-gray-300'
            } px-3 py-2 shadow-sm focus:border-blue-500 focus:ring focus:ring-blue-200 outline-none`}
          />
          {errors.email && (
            <p className="mt-1 text-sm text-red-500">{errors.email.message}</p>
          )}
        </div>


        <div>
          <label htmlFor="password" className="block text-sm font-semibold text-gray-700 mb-1">
            Password
          </label>
          <input
            id="password"
            type="password"
            placeholder="Enter your password"
            {...register('password', { required: 'Password is required' })}
            className={`mt-1 block w-full rounded-lg border ${
              errors.password ? 'border-red-500' : 'border-gray-300'
            } px-3 py-2 shadow-sm focus:border-blue-500 focus:ring focus:ring-blue-200 outline-none`}
          />
          {errors.password && (
            <p className="mt-1 text-sm text-red-500">{errors.password.message}</p>
          )}
        </div>

    
        <button
          type="submit"
          className="w-full bg-gradient-to-r from-blue-600 to-indigo-600 text-white py-2 px-4 rounded-lg shadow-md hover:shadow-lg hover:scale-[1.01] transition-all duration-300 focus:outline-none focus:ring-2 focus:ring-blue-400"
        >
          Sign In
        </button>
      </form>

  
      <p className="text-sm text-gray-600 text-center mt-6">
        Don't have an account?{' '}
        <Link
          to="/register"
          className="text-blue-600 font-semibold hover:underline"
        >
          Create one here
        </Link>
      </p>
    </div>
  );
};

export default LoginForm;
