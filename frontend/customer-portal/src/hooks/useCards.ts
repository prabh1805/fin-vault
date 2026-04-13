import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import api from '../lib/axios';
import { useAuthStore } from '../stores/authStore';
import type { Card } from '../types';

export function useCards() {
  const userId = useAuthStore((s) => s.user?.id);

  return useQuery({
    queryKey: ['cards', 'user', userId],
    queryFn: async () => {
      const { data } = await api.get<Card[]>(`/cards/user/${userId}`);
      return data;
    },
    enabled: !!userId,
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
      queryClient.invalidateQueries({ queryKey: ['cards'] });
    },
  });
}

export function useUnblockCard() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (cardId: string) => {
      const { data } = await api.post<Card>(`/cards/${cardId}/unblock`);
      return data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['cards'] });
    },
  });
}
