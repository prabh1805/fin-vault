import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import api from '../lib/axios';
import type { Loan, LoanSchedule } from '../types';

export function useAllLoans(status?: string) {
  return useQuery({
    queryKey: ['admin-loans', status],
    queryFn: async () => {
      const params = status ? `?status=${status}` : '';
      const { data } = await api.get<Loan[]>(`/loans${params}`);
      return data;
    },
  });
}

export function usePendingLoans() {
  return useQuery({
    queryKey: ['admin-loans-pending'],
    queryFn: async () => {
      const { data } = await api.get<Loan[]>('/loans/pending');
      return data;
    },
  });
}

export function useReviewLoan() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({
      loanId,
      status,
      notes,
    }: {
      loanId: string;
      status: 'Approved' | 'Rejected';
      notes?: string;
    }) => {
      const { data } = await api.put<Loan>(`/loans/${loanId}/review`, {
        loanApplicationId: loanId,
        status,
        notes,
      });
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-loans'] });
      queryClient.invalidateQueries({ queryKey: ['admin-loans-pending'] });
    },
  });
}

export function useLoanSchedule(loanId: string) {
  return useQuery({
    queryKey: ['loan-schedule', loanId],
    queryFn: async () => {
      const { data } = await api.get<LoanSchedule[]>(`/loans/${loanId}/schedule`);
      return data;
    },
    enabled: !!loanId,
  });
}
