import { useState } from 'react';
import { useCards, useBlockCard, useUnblockCard } from '../hooks/useCards';
import PageHeader from '../components/PageHeader';
import StatusBadge from '../components/StatusBadge';
import ConfirmModal from '../components/ConfirmModal';
import LoadingSkeleton from '../components/LoadingSkeleton';
import type { Card } from '../types';

export default function Cards() {
  const { data: cards, isLoading, isError } = useCards();
  const blockMutation = useBlockCard();
  const unblockMutation = useUnblockCard();
  const [actionCard, setActionCard] = useState<{ card: Card; action: 'block' | 'unblock' } | null>(null);

  const handleConfirm = () => {
    if (!actionCard) return;
    const mutation = actionCard.action === 'block' ? blockMutation : unblockMutation;
    mutation.mutate(actionCard.card.id, {
      onSuccess: () => setActionCard(null),
    });
  };

  if (isLoading) {
    return (
      <div className="space-y-6">
        <PageHeader title="Cards" />
        <LoadingSkeleton type="card" rows={3} />
      </div>
    );
  }

  if (isError) {
    return (
      <div className="space-y-6">
        <PageHeader title="Cards" />
        <div className="card text-center text-sm text-red-600">Failed to load cards.</div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <PageHeader title="Cards" description="Manage your debit and credit cards" />

      {cards && cards.length > 0 ? (
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {cards.map((card) => (
            <div key={card.id} className="card">
              <div className="mb-4 flex items-center justify-between">
                <StatusBadge status={card.cardType} />
                <StatusBadge status={card.status} />
              </div>

              <div className="mb-6 rounded-xl bg-gradient-to-br from-primary-700 to-indigo-900 p-5 text-white">
                <p className="mb-6 text-xs uppercase tracking-widest opacity-80">
                  {card.cardType} Card
                </p>
                <p className="mb-4 font-mono text-lg tracking-wider">
                  •••• •••• •••• {card.maskedNumber.slice(-4)}
                </p>
                <div className="flex justify-between text-xs">
                  <div>
                    <p className="opacity-60">Card Type</p>
                    <p className="font-medium">{card.cardType} Card</p>
                  </div>
                  <div>
                    <p className="opacity-60">Expires</p>
                    <p className="font-medium">{card.expiryDate}</p>
                  </div>
                </div>
              </div>

              <div className="mb-4 space-y-2">
                <div className="flex justify-between text-sm">
                  <span className="text-gray-500">Daily Spending Limit</span>
                  <span className="font-medium text-gray-900">
                    {new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(card.dailySpendingLimit)}
                  </span>
                </div>
              </div>

              {card.status === 'Active' && (
                <button
                  type="button"
                  onClick={() => setActionCard({ card, action: 'block' })}
                  className="btn-danger w-full text-xs"
                >
                  Block Card
                </button>
              )}
              {card.status === 'Blocked' && (
                <button
                  type="button"
                  onClick={() => setActionCard({ card, action: 'unblock' })}
                  className="btn-primary w-full text-xs"
                >
                  Unblock Card
                </button>
              )}
            </div>
          ))}
        </div>
      ) : (
        <div className="card py-12 text-center">
          <p className="text-sm text-gray-500">No cards found.</p>
        </div>
      )}

      <ConfirmModal
        open={!!actionCard}
        title={actionCard?.action === 'block' ? 'Block Card' : 'Unblock Card'}
        message={
          actionCard?.action === 'block'
            ? `Are you sure you want to block card ending in ${actionCard.card.maskedNumber.slice(-4)}? You won't be able to use it until unblocked.`
            : `Unblock card ending in ${actionCard?.card.maskedNumber.slice(-4)}?`
        }
        confirmLabel={actionCard?.action === 'block' ? 'Block' : 'Unblock'}
        variant={actionCard?.action === 'block' ? 'danger' : 'primary'}
        onConfirm={handleConfirm}
        onCancel={() => setActionCard(null)}
        loading={blockMutation.isPending || unblockMutation.isPending}
      />
    </div>
  );
}
