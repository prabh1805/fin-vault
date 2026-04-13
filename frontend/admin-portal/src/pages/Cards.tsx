import { useState, useMemo } from 'react';
import { useAllCards, useBlockCard } from '../hooks/useCards';
import PageHeader from '../components/PageHeader';
import DataTable, { type Column } from '../components/DataTable';
import StatusBadge from '../components/StatusBadge';
import LoadingSkeleton from '../components/LoadingSkeleton';
import ConfirmModal from '../components/ConfirmModal';
import type { Card } from '../types';

export default function Cards() {
  const [statusFilter, setStatusFilter] = useState('');
  const cards = useAllCards(statusFilter || undefined);
  const blockMutation = useBlockCard();
  const [blockTarget, setBlockTarget] = useState<Card | null>(null);

  const columns: Column<Card>[] = [
    {
      key: 'maskedNumber',
      header: 'Card Number',
      render: (c) => <span className="font-mono text-sm">{c.maskedNumber}</span>,
    },
    { key: 'cardType', header: 'Type', render: (c) => c.cardType },
    {
      key: 'limit',
      header: 'Daily Limit',
      render: (c) => new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(c.dailySpendingLimit),
    },
    {
      key: 'creditLimit',
      header: 'Credit Limit',
      render: (c) => c.creditLimit != null
        ? new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(c.creditLimit)
        : '—',
    },
    {
      key: 'expiry',
      header: 'Expiry',
      render: (c) => c.expiryDate,
    },
    { key: 'status', header: 'Status', render: (c) => <StatusBadge status={c.status} /> },
    {
      key: 'actions',
      header: '',
      render: (c) =>
        c.status === 'Active' ? (
          <button
            type="button"
            onClick={() => setBlockTarget(c)}
            className="text-xs text-red-600 hover:underline"
          >
            Block
          </button>
        ) : null,
    },
  ];

  return (
    <div>
      <PageHeader title="Cards" description="Manage all issued cards" />

      <div className="mb-4">
        <select
          value={statusFilter}
          onChange={(e) => setStatusFilter(e.target.value)}
          className="input-field max-w-[180px]"
        >
          <option value="">All Statuses</option>
          <option value="Active">Active</option>
          <option value="Blocked">Blocked</option>
          <option value="Expired">Expired</option>
        </select>
      </div>

      {cards.isLoading ? (
        <LoadingSkeleton rows={8} />
      ) : cards.isError ? (
        <div className="card py-12 text-center text-sm text-red-600">Failed to load cards.</div>
      ) : (
        <DataTable
          columns={columns}
          data={cards.data ?? []}
          keyExtractor={(c) => c.id}
          emptyMessage="No cards found."
        />
      )}

      <ConfirmModal
        open={!!blockTarget}
        title="Block Card"
        message={`Are you sure you want to block card ${blockTarget?.maskedNumber}?`}
        confirmLabel="Block Card"
        variant="danger"
        onConfirm={() => {
          if (blockTarget) {
            blockMutation.mutate(blockTarget.id, {
              onSuccess: () => setBlockTarget(null),
            });
          }
        }}
        onCancel={() => setBlockTarget(null)}
        loading={blockMutation.isPending}
      />
    </div>
  );
}
