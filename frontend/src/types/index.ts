export enum UserRole {
  Customer = 0,
  BusinessOwner = 1,
  BusinessEmployee = 2,
  SuperAdmin = 3,
}

export enum BusinessType {
  Restaurant = 0,
  Cafe = 1,
  RetailStore = 2,
  OnlineStore = 3,
  Service = 4,
  Other = 5,
}

export interface User {
  id: string;
  email: string;
  phoneNumber: string;
  firstName: string;
  lastName: string;
  role: UserRole;
}

export interface AuthResponse {
  token: string;
  refreshToken: string;
  expiresAt: string;
  user: User;
}

export interface Business {
  id: string;
  name: string;
  description: string;
  type: BusinessType;
  logoUrl: string;
  coverImageUrl: string;
  email: string;
  phoneNumber: string;
  address: string;
  city: string;
  isVerified: boolean;
  isActive: boolean;
  createdAt: string;
}

export interface LoyaltyCard {
  id: string;
  cardNumber: string;
  qrCode: string;
  currentPoints: number;
  totalEarnedPoints: number;
  totalRedeemedPoints: number;
  currentTier: string;
  isActive: boolean;
  createdAt: string;
  lastUsedAt?: string;
  business: {
    id: string;
    name: string;
    logoUrl: string;
  };
}
