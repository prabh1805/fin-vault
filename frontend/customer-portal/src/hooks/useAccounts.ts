import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import api from '../lib/axios';
import { useAuthStore } from '../stores/authStore';
import type { Account } from '../types';

export function useAccounts() {
  const userId = useAuthStore((s) => s.user?.id);

  return useQuery({
    queryKey: ['accounts', 'user', userId],
    queryFn: async () => {
      const { data } = await api.get<Account[]>(`/accounts/user/${userId}`);
      return data;
    },
    enabled: !!userId,
  });
}

export function useAccountById(id: string) {
  return useQuery({
    queryKey: ['accounts', id],
    queryFn: async () => {
      const { data } = await api.get<Account>(`/accounts/${id}`);
      return data;
    },
    enabled: !!id,
  });
}

export function useCreateAccount() {
  const queryClient = useQueryClient();
  const userId = useAuthStore((s) => s.user?.id);

  return useMutation({
    mutationFn: async (payload: { accountType: string; initialBalance?: number }) => {
      const { data } = await api.post<Account>('/accounts', {
        userId,
        accountType: payload.accountType,
        initialBalance: payload.initialBalance ?? 50000,
      });
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['accounts'] });
    },
  });
}

export async function createAccountForUser(userId: string, accountType: string = 'Savings') {
  const { data } = await api.post<Account>('/accounts', {
    userId,
    accountType,
    initialBalance: 0,
  });
  return data;
}
