import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import api from '../lib/axios';
import { useAuthStore } from '../stores/authStore';
import type { Loan, LoanSchedule } from '../types';

export function useLoans() {
  const userId = useAuthStore((s) => s.user?.id);

  return useQuery({
    queryKey: ['loans', 'user', userId],
    queryFn: async () => {
      const { data } = await api.get<Loan[]>(`/loans/user/${userId}`);
      return data;
    },
    enabled: !!userId,
  });
}

export function useLoanSchedule(loanId: string) {
  return useQuery({
    queryKey: ['loans', loanId, 'schedule'],
    queryFn: async () => {
      const { data } = await api.get<LoanSchedule[]>(`/loans/${loanId}/schedule`);
      return data;
    },
    enabled: !!loanId,
  });
}

export function useApplyForLoan() {
  const queryClient = useQueryClient();
  const userId = useAuthStore((s) => s.user?.id);

  return useMutation({
    mutationFn: async (payload: {
      accountId: string;
      loanType: string;
      amount: number;
      tenureMonths: number;
    }) => {
      const { data } = await api.post<Loan>('/loans/apply', { ...payload, userId });
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['loans'] });
    },
  });
}
