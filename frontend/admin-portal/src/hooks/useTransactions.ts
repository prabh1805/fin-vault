import { useQuery } from '@tanstack/react-query';
import api from '../lib/axios';
import type { Transaction, PaginatedResult } from '../types';

interface TransactionFilters {
  accountId?: string;
  type?: string;
  status?: string;
  dateFrom?: string;
  dateTo?: string;
  page?: number;
  pageSize?: number;
}

export function useAllTransactions(accountId: string, filters: TransactionFilters = {}) {
  return useQuery({
    queryKey: ['admin-transactions', accountId, filters],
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
