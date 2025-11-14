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

export const transactionService = {
  getMy: async (): Promise<any[]> => {
    const { data } = await api.get('/transaction');
    return data;
  },

  getByCard: async (cardId: string): Promise<any[]> => {
    const { data } = await api.get(`/transaction/card/${cardId}`);
    return data;
  },

  create: async (transactionData: {
    loyaltyCardId: string;
    type: number;
    amount: number;
    description?: string;
  }): Promise<any> => {
    const { data } = await api.post('/transaction', transactionData);
    return data;
  },
};

export const walletService = {
  addToAppleWallet: async (cardId: string): Promise<any> => {
    const { data } = await api.post(`/wallet/apple/${cardId}`);
    return data;
  },

  addToGoogleWallet: async (cardId: string): Promise<any> => {
    const { data } = await api.post(`/wallet/google/${cardId}`);
    return data;
  },

  addToWallet: async (cardId: string, walletType: string): Promise<any> => {
    const { data } = await api.post('/wallet/add', {
      loyaltyCardId: cardId,
      walletType,
    });
    return data;
  },
};

export const aiRecommendationService = {
  getRecommendations: async (): Promise<any[]> => {
    const { data } = await api.get('/airecommendations');
    return data;
  },

  getByType: async (type: string): Promise<any[]> => {
    const { data } = await api.get(`/airecommendations/${type}`);
    return data;
  },
};

export const greenPointsService = {
  getGreenPoints: async (): Promise<any> => {
    const { data } = await api.get('/greenpoints');
    return data;
  },

  getAchievements: async (): Promise<any[]> => {
    const { data } = await api.get('/greenpoints/achievements');
    return data;
  },

  calculateBonus: async (transactionId: string): Promise<any> => {
    const { data } = await api.get(`/greenpoints/bonus/${transactionId}`);
    return data;
  },
};

export const referralService = {
  getMyCode: async (): Promise<any> => {
    const { data } = await api.get('/referral/my-code');
    return data;
  },

  getStatistics: async (): Promise<any> => {
    const { data } = await api.get('/referral/statistics');
    return data;
  },

  applyCode: async (code: string, userId: string): Promise<any> => {
    const { data } = await api.post('/referral/apply', { code, userId });
    return data;
  },
};

export const securityService = {
  getAuditTrail: async (from?: Date, to?: Date): Promise<any> => {
    const params = new URLSearchParams();
    if (from) params.append('from', from.toISOString());
    if (to) params.append('to', to.toISOString());
    const { data } = await api.get(`/security/audit-trail?${params.toString()}`);
    return data;
  },

  getAccountSecurity: async (): Promise<any> => {
    const { data } = await api.get('/security/account-security');
    return data;
  },
};

export default api;
