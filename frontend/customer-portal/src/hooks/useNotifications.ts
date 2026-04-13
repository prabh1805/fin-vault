import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import api from '../lib/axios';
import { useAuthStore } from '../stores/authStore';
import type { Notification } from '../types';

export function useNotifications() {
  const userId = useAuthStore((s) => s.user?.id);

  return useQuery({
    queryKey: ['notifications', 'user', userId],
    queryFn: async () => {
      const { data } = await api.get<Notification[]>(`/notifications/user/${userId}`);
      return data;
    },
    enabled: !!userId,
  });
}

export function useUnreadCount() {
  const userId = useAuthStore((s) => s.user?.id);

  return useQuery({
    queryKey: ['notifications', 'unread-count', userId],
    queryFn: async () => {
      const { data } = await api.get<{ count: number }>(`/notifications/user/${userId}/unread-count`);
      return data.count;
    },
    enabled: !!userId,
    refetchInterval: 30_000,
  });
}

export function useMarkRead() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (notificationId: string) => {
      await api.put(`/notifications/${notificationId}/read`);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['notifications'] });
    },
  });
}

export function useMarkAllRead() {
  const queryClient = useQueryClient();
  const userId = useAuthStore((s) => s.user?.id);

  return useMutation({
    mutationFn: async () => {
      await api.put(`/notifications/user/${userId}/read-all`);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['notifications'] });
    },
  });
}
