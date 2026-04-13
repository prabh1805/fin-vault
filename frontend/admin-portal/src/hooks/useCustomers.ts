import { useQuery } from '@tanstack/react-query';
import api from '../lib/axios';
import type { User, Account } from '../types';

export function useCustomers() {
  return useQuery({
    queryKey: ['admin-customers'],
    queryFn: async () => {
      const { data } = await api.get<User[]>('/identity/users');
      return data;
    },
  });
}

export function useCustomerById(userId: string) {
  return useQuery({
    queryKey: ['admin-customer', userId],
    queryFn: async () => {
      const { data } = await api.get<User>(`/identity/users/${userId}`);
      return data;
    },
    enabled: !!userId,
  });
}

export function useCustomerAccounts(userId: string) {
  return useQuery({
    queryKey: ['admin-customer-accounts', userId],
    queryFn: async () => {
      const { data } = await api.get<Account[]>(`/accounts/user/${userId}`);
      return data;
    },
    enabled: !!userId,
  });
}
