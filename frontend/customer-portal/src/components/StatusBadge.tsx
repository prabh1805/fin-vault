const colorMap: Record<string, string> = {
  Active: 'bg-green-100 text-green-700',
  Completed: 'bg-green-100 text-green-700',
  Approved: 'bg-green-100 text-green-700',
  Success: 'bg-green-100 text-green-700',
  Credit: 'bg-green-100 text-green-700',
  Pending: 'bg-yellow-100 text-yellow-700',
  Inactive: 'bg-gray-100 text-gray-600',
  Closed: 'bg-gray-100 text-gray-600',
  Expired: 'bg-gray-100 text-gray-600',
  Cancelled: 'bg-gray-100 text-gray-600',
  Blocked: 'bg-red-100 text-red-700',
  Failed: 'bg-red-100 text-red-700',
  Rejected: 'bg-red-100 text-red-700',
  Frozen: 'bg-blue-100 text-blue-700',
  Debit: 'bg-orange-100 text-orange-700',
  Transfer: 'bg-indigo-100 text-indigo-700',
  Reversed: 'bg-purple-100 text-purple-700',
  Info: 'bg-blue-100 text-blue-700',
  Warning: 'bg-yellow-100 text-yellow-700',
  Error: 'bg-red-100 text-red-700',
};

interface StatusBadgeProps {
  status: string;
  className?: string;
}

export default function StatusBadge({ status, className = '' }: StatusBadgeProps) {
  const colors = colorMap[status] || 'bg-gray-100 text-gray-600';

  return (
    <span
      className={`inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-medium ${colors} ${className}`}
    >
      {status}
    </span>
  );
}
