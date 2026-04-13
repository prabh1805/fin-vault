import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import api from '../lib/axios';
import type { Account, KycDocument } from '../types';

export function useAccounts() {
  return useQuery({
    queryKey: ['admin-accounts'],
    queryFn: async () => {
      const { data } = await api.get<Account[]>('/accounts');
      return data;
    },
  });
}

export function useUpdateAccountStatus() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ accountId, status }: { accountId: string; status: string }) => {
      const { data } = await api.put<Account>(`/accounts/${accountId}/status`, { accountId, status });
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-accounts'] });
    },
  });
}

export function useKycDocuments(accountId: string) {
  return useQuery({
    queryKey: ['kyc-documents', accountId],
    queryFn: async () => {
      const { data } = await api.get<KycDocument[]>(`/accounts/kyc?accountId=${accountId}`);
      return data;
    },
    enabled: !!accountId,
  });
}
