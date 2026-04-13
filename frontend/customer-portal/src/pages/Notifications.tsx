import { useNotifications, useMarkRead, useMarkAllRead } from '../hooks/useNotifications';
import PageHeader from '../components/PageHeader';
import StatusBadge from '../components/StatusBadge';
import LoadingSkeleton from '../components/LoadingSkeleton';

export default function Notifications() {
  const { data: notifications, isLoading, isError } = useNotifications();
  const markRead = useMarkRead();
  const markAllRead = useMarkAllRead();

  const unreadCount = notifications?.filter((n) => !n.isRead).length ?? 0;

  if (isLoading) {
    return (
      <div className="space-y-6">
        <PageHeader title="Notifications" />
        <LoadingSkeleton type="list" rows={6} />
      </div>
    );
  }

  if (isError) {
    return (
      <div className="space-y-6">
        <PageHeader title="Notifications" />
        <div className="card text-center text-sm text-red-600">Failed to load notifications.</div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Notifications"
        description={`${unreadCount} unread notification${unreadCount !== 1 ? 's' : ''}`}
        actionLabel={unreadCount > 0 ? 'Mark all as read' : undefined}
        onAction={() => markAllRead.mutate()}
      />

      {notifications && notifications.length > 0 ? (
        <div className="space-y-2">
          {notifications.map((n) => (
            <div
              key={n.id}
              className={`card flex items-start gap-4 transition ${
                !n.isRead ? 'border-l-4 border-l-primary-500 bg-primary-50/30' : ''
              }`}
            >
              <div
                className={`mt-0.5 flex h-9 w-9 flex-shrink-0 items-center justify-center rounded-full ${
                  n.type === 'Success'
                    ? 'bg-green-100 text-green-600'
                    : n.type === 'Warning'
                      ? 'bg-yellow-100 text-yellow-600'
                      : n.type === 'Error'
                        ? 'bg-red-100 text-red-600'
                        : 'bg-blue-100 text-blue-600'
                }`}
              >
                {n.type === 'Success' ? '✓' : n.type === 'Warning' ? '!' : n.type === 'Error' ? '✕' : 'i'}
              </div>

              <div className="min-w-0 flex-1">
                <div className="flex items-center gap-2">
                  <p className={`text-sm ${!n.isRead ? 'font-semibold text-gray-900' : 'font-medium text-gray-700'}`}>
                    {n.title}
                  </p>
                  <StatusBadge status={n.type} />
                </div>
                <p className="mt-0.5 text-sm text-gray-600">{n.message}</p>
                <p className="mt-1 text-xs text-gray-400">
                  {new Date(n.createdAt).toLocaleString()}
                </p>
              </div>

              {!n.isRead && (
                <button
                  type="button"
                  onClick={() => markRead.mutate(n.id)}
                  className="flex-shrink-0 text-xs font-medium text-primary-600 hover:text-primary-700"
                >
                  Mark read
                </button>
              )}
            </div>
          ))}
        </div>
      ) : (
        <div className="card py-12 text-center">
          <p className="text-sm text-gray-500">No notifications.</p>
        </div>
      )}
    </div>
  );
}
