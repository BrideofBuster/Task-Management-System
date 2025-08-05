import React from 'react';
import { useForm } from 'react-hook-form';
import { RegisterData } from '../../types/types';
import { Link } from 'react-router-dom';

interface RegisterFormProps {
  onSubmit: (data: RegisterData) => void;
}

const RegisterForm: React.FC<RegisterFormProps> = ({ onSubmit }) => {
  const { register, handleSubmit, formState: { errors }, watch } = useForm<RegisterData>();

  return (
    <div className="max-w-md mx-auto bg-white/80 backdrop-blur-lg rounded-2xl shadow-lg p-8 border border-gray-100">
      {/* Title */}
      <h2 className="text-2xl font-bold text-gray-800 text-center mb-6">
        📝 Create Your Account
      </h2>

      <form onSubmit={handleSubmit(onSubmit)} className="space-y-5">
        {/* Username */}
        <div>
          <label htmlFor="username" className="block text-sm font-semibold text-gray-700 mb-1">
            Username
          </label>
          <input
            id="username"
            type="text"
            placeholder="Enter your username"
            {...register('username', { required: 'Username is required' })}
            className={`mt-1 block w-full rounded-lg border ${
              errors.username ? 'border-red-500' : 'border-gray-300'
            } px-3 py-2 shadow-sm focus:border-blue-500 focus:ring focus:ring-blue-200 outline-none`}
          />
          {errors.username && (
            <p className="mt-1 text-sm text-red-500">{errors.username.message}</p>
          )}
        </div>

        {/* Email */}
        <div>
          <label htmlFor="email" className="block text-sm font-semibold text-gray-700 mb-1">
            Email
          </label>
          <input
            id="email"
            type="email"
            placeholder="Enter your email"
            {...register('email', {
              required: 'Email is required',
              pattern: {
                value: /^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}$/i,
                message: 'Invalid email address'
              }
            })}
            className={`mt-1 block w-full rounded-lg border ${
              errors.email ? 'border-red-500' : 'border-gray-300'
            } px-3 py-2 shadow-sm focus:border-blue-500 focus:ring focus:ring-blue-200 outline-none`}
          />
          {errors.email && (
            <p className="mt-1 text-sm text-red-500">{errors.email.message}</p>
          )}
        </div>

        {/* Password */}
        <div>
          <label htmlFor="password" className="block text-sm font-semibold text-gray-700 mb-1">
            Password
          </label>
          <input
            id="password"
            type="password"
            placeholder="Enter your password"
            {...register('password', {
              required: 'Password is required',
              minLength: {
                value: 6,
                message: 'Password must be at least 6 characters'
              }
            })}
            className={`mt-1 block w-full rounded-lg border ${
              errors.password ? 'border-red-500' : 'border-gray-300'
            } px-3 py-2 shadow-sm focus:border-blue-500 focus:ring focus:ring-blue-200 outline-none`}
          />
          {errors.password && (
            <p className="mt-1 text-sm text-red-500">{errors.password.message}</p>
          )}
        </div>

        {/* Confirm Password */}
        <div>
          <label htmlFor="confirmPassword" className="block text-sm font-semibold text-gray-700 mb-1">
            Confirm Password
          </label>
          <input
            id="confirmPassword"
            type="password"
            placeholder="Re-enter your password"
            {...register('confirmPassword', {
              validate: value => value === watch('password') || 'Passwords do not match'
            })}
            className={`mt-1 block w-full rounded-lg border ${
              errors.confirmPassword ? 'border-red-500' : 'border-gray-300'
            } px-3 py-2 shadow-sm focus:border-blue-500 focus:ring focus:ring-blue-200 outline-none`}
          />
          {errors.confirmPassword && (
            <p className="mt-1 text-sm text-red-500">{errors.confirmPassword.message}</p>
          )}
        </div>

        {/* Register Button */}
        <button
          type="submit"
          className="w-full bg-gradient-to-r from-blue-600 to-indigo-600 text-white py-2 px-4 rounded-lg shadow-md hover:shadow-lg hover:scale-[1.01] transition-all duration-300 focus:outline-none focus:ring-2 focus:ring-blue-400"
        >
          Register
        </button>
      </form>

      {/* Login Link */}
      <p className="text-sm text-gray-600 text-center mt-6">
        Already have an account?{' '}
        <Link
          to="/login"
          className="text-blue-600 font-semibold hover:underline"
        >
          Sign in here
        </Link>
      </p>
    </div>
  );
};

export default RegisterForm;
