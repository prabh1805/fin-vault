import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import api from '../lib/axios';
import type { Card } from '../types';

export function useAllCards(status?: string) {
  return useQuery({
    queryKey: ['admin-cards', status],
    queryFn: async () => {
      const params = status ? `?status=${status}` : '';
      const { data } = await api.get<Card[]>(`/cards${params}`);
      return data;
    },
  });
}

export function useBlockCard() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (cardId: string) => {
      const { data } = await api.post<Card>(`/cards/${cardId}/block`);
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-cards'] });
    },
  });
}
