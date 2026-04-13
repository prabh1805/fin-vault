import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import api from '../lib/axios';
import type { Transaction, PaginatedResult } from '../types';

interface TransactionFilters {
  page?: number;
  pageSize?: number;
  dateFrom?: string;
  dateTo?: string;
  type?: string;
  status?: string;
}

export function useAccountTransactions(accountId: string, filters: TransactionFilters = {}) {
  return useQuery({
    queryKey: ['transactions', 'account', accountId, filters],
    queryFn: async () => {
      const params = new URLSearchParams();
      Object.entries(filters).forEach(([key, value]) => {
        if (value !== undefined && value !== '') {
          params.append(key, String(value));
        }
      });
      const { data } = await api.get<PaginatedResult<Transaction>>(
        `/transactions/account/${accountId}?${params.toString()}`,
      );
      return data;
    },
    enabled: !!accountId,
  });
}

export function useTransactionById(id: string) {
  return useQuery({
    queryKey: ['transactions', id],
    queryFn: async () => {
      const { data } = await api.get<Transaction>(`/transactions/${id}`);
      return data;
    },
    enabled: !!id,
  });
}

export function useCreateTransaction() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (payload: {
      accountId: string;
      type: string;
      amount: number;
      description: string;
      idempotencyKey: string;
      destinationAccountId?: string;
    }) => {
      const { data } = await api.post<Transaction>('/transactions', payload);
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['transactions'] });
      queryClient.invalidateQueries({ queryKey: ['accounts'] });
    },
  });
}

export function useAccountBalance(accountId: string) {
  return useQuery({
    queryKey: ['balance', accountId],
    queryFn: async () => {
      const { data } = await api.get<{ accountId: string; balance: number }>(
        `/transactions/account/${accountId}/balance`,
      );
      return data.balance;
    },
    enabled: !!accountId,
  });
}
