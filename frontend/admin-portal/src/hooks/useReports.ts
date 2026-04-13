import { useQuery } from '@tanstack/react-query';
import api from '../lib/axios';
import type { AccountSummaryReport, TransactionReportData, LoanPortfolioReport } from '../types';

export function useAccountSummary() {
  return useQuery({
    queryKey: ['report-account-summary'],
    queryFn: async () => {
      const { data } = await api.get<AccountSummaryReport>('/reports/accounts');
      return data;
    },
  });
}

export function useTransactionReport(dateFrom?: string, dateTo?: string) {
  return useQuery({
    queryKey: ['report-transactions', dateFrom, dateTo],
    queryFn: async () => {
      const params = new URLSearchParams();
      if (dateFrom) params.append('dateFrom', dateFrom);
      if (dateTo) params.append('dateTo', dateTo);
      const { data } = await api.get<TransactionReportData>(
        `/reports/transactions?${params.toString()}`,
      );
      return data;
    },
  });
}

export function useLoanPortfolio() {
  return useQuery({
    queryKey: ['report-loan-portfolio'],
    queryFn: async () => {
      const { data } = await api.get<LoanPortfolioReport>('/reports/loans');
      return data;
    },
  });
}
