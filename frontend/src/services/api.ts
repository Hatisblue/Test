import axios from 'axios';
import type { AuthResponse, Business, LoyaltyCard } from '../types';

const api = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export const authService = {
  login: async (email: string, password: string): Promise<AuthResponse> => {
    const { data } = await api.post<AuthResponse>('/auth/login', { email, password });
    return data;
  },

  register: async (userData: {
    email: string;
    password: string;
    firstName: string;
    lastName: string;
    phoneNumber: string;
    role: number;
  }): Promise<AuthResponse> => {
    const { data } = await api.post<AuthResponse>('/auth/register', userData);
    return data;
  },
};

export const businessService = {
  getAll: async (): Promise<Business[]> => {
    const { data } = await api.get<Business[]>('/business');
    return data;
  },

  getById: async (id: string): Promise<Business> => {
    const { data } = await api.get<Business>(`/business/${id}`);
    return data;
  },

  getMy: async (): Promise<Business[]> => {
    const { data } = await api.get<Business[]>('/business/my');
    return data;
  },

  create: async (businessData: any): Promise<Business> => {
    const { data } = await api.post<Business>('/business', businessData);
    return data;
  },
};

export const loyaltyCardService = {
  getMy: async (): Promise<LoyaltyCard[]> => {
    const { data } = await api.get<LoyaltyCard[]>('/loyaltycard');
    return data;
  },

  getById: async (id: string): Promise<LoyaltyCard> => {
    const { data } = await api.get<LoyaltyCard>(`/loyaltycard/${id}`);
    return data;
  },

  create: async (loyaltyProgramId: string): Promise<LoyaltyCard> => {
    const { data } = await api.post<LoyaltyCard>('/loyaltycard', { loyaltyProgramId });
    return data;
  },
};

export default api;
