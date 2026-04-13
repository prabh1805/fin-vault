import { useState } from 'react';
import { usePendingLoans, useAllLoans, useReviewLoan } from '../hooks/useLoans';
import PageHeader from '../components/PageHeader';
import DataTable, { type Column } from '../components/DataTable';
import StatusBadge from '../components/StatusBadge';
import LoadingSkeleton from '../components/LoadingSkeleton';
import type { Loan } from '../types';

function formatCurrency(value: number) {
  return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(value);
}

export default function Loans() {
  const [statusFilter, setStatusFilter] = useState('');
  const pending = usePendingLoans();
  const allLoans = useAllLoans(statusFilter || undefined);
  const reviewMutation = useReviewLoan();

  const [reviewModal, setReviewModal] = useState<{ loan: Loan; action: 'approve' | 'reject' } | null>(null);
  const [notes, setNotes] = useState('');

  const handleReview = () => {
    if (!reviewModal) return;
    reviewMutation.mutate(
      {
        loanId: reviewModal.loan.id,
        status: reviewModal.action === 'approve' ? 'Approved' : 'Rejected',
        notes,
      },
      {
        onSuccess: () => {
          setReviewModal(null);
          setNotes('');
        },
      },
    );
  };

  const pendingColumns: Column<Loan>[] = [
    { key: 'applicant', header: 'User', render: (l) => l.userId },
    { key: 'loanType', header: 'Type', render: (l) => l.loanType },
    { key: 'amount', header: 'Amount', render: (l) => formatCurrency(l.amount) },
    { key: 'term', header: 'Term', render: (l) => `${l.tenureMonths} months` },
    { key: 'rate', header: 'Rate', render: (l) => `${l.interestRate}%` },
    { key: 'applied', header: 'Applied', render: (l) => new Date(l.appliedAt).toLocaleDateString() },
    {
      key: 'actions',
      header: 'Actions',
      render: (l) => (
        <div className="flex gap-2">
          <button
            type="button"
            onClick={() => setReviewModal({ loan: l, action: 'approve' })}
            className="text-xs text-green-600 hover:underline"
          >
            Approve
          </button>
          <button
            type="button"
            onClick={() => setReviewModal({ loan: l, action: 'reject' })}
            className="text-xs text-red-600 hover:underline"
          >
            Reject
          </button>
        </div>
      ),
    },
  ];

  const bookColumns: Column<Loan>[] = [
    { key: 'applicant', header: 'User', render: (l) => l.userId },
    { key: 'loanType', header: 'Type', render: (l) => l.loanType },
    { key: 'amount', header: 'Amount', render: (l) => formatCurrency(l.amount) },
    { key: 'emi', header: 'EMI', render: (l) => formatCurrency(l.monthlyEmi ?? 0) },
    { key: 'term', header: 'Term', render: (l) => `${l.tenureMonths}m` },
    { key: 'rate', header: 'Rate', render: (l) => `${l.interestRate}%` },
    { key: 'status', header: 'Status', render: (l) => <StatusBadge status={l.status} /> },
    { key: 'applied', header: 'Applied', render: (l) => new Date(l.appliedAt).toLocaleDateString() },
  ];

  return (
    <div>
      <PageHeader title="Loans" description="Review applications and manage loan book" />

      <div className="mb-8">
        <h2 className="mb-3 text-lg font-semibold text-gray-900">Pending Applications</h2>
        {pending.isLoading ? (
          <LoadingSkeleton rows={3} />
        ) : pending.isError ? (
          <div className="card py-8 text-center text-sm text-red-600">Failed to load pending loans.</div>
        ) : (
          <DataTable
            columns={pendingColumns}
            data={pending.data ?? []}
            keyExtractor={(l) => l.id}
            emptyMessage="No pending applications."
          />
        )}
      </div>

      <div>
        <div className="mb-3 flex items-center justify-between">
          <h2 className="text-lg font-semibold text-gray-900">Loan Book</h2>
          <select
            value={statusFilter}
            onChange={(e) => setStatusFilter(e.target.value)}
            className="input-field max-w-[180px]"
          >
            <option value="">All Statuses</option>
            <option value="Approved">Approved</option>
            <option value="Disbursed">Disbursed</option>
            <option value="Rejected">Rejected</option>
            <option value="Pending">Pending</option>
          </select>
        </div>

        {allLoans.isLoading ? (
          <LoadingSkeleton rows={6} />
        ) : allLoans.isError ? (
          <div className="card py-8 text-center text-sm text-red-600">Failed to load loan book.</div>
        ) : (
          <DataTable
            columns={bookColumns}
            data={allLoans.data ?? []}
            keyExtractor={(l) => l.id}
            emptyMessage="No loans found."
          />
        )}
      </div>

      {reviewModal && (
        <div className="fixed inset-0 z-50 flex items-center justify-center">
          <div className="fixed inset-0 bg-black/40" onClick={() => { setReviewModal(null); setNotes(''); }} />
          <div className="relative w-full max-w-md rounded-xl bg-white p-6 shadow-xl">
            <h3 className="text-lg font-semibold text-gray-900">
              {reviewModal.action === 'approve' ? 'Approve' : 'Reject'} Loan
            </h3>
            <p className="mt-2 text-sm text-gray-600">
              {reviewModal.loan.loanType} loan for {formatCurrency(reviewModal.loan.amount)}
            </p>
            <div className="mt-4">
              <label htmlFor="notes" className="mb-1.5 block text-sm font-medium text-gray-700">Notes</label>
              <textarea
                id="notes"
                rows={3}
                value={notes}
                onChange={(e) => setNotes(e.target.value)}
                className="input-field"
                placeholder="Add review notes..."
              />
            </div>
            <div className="mt-6 flex justify-end gap-3">
              <button type="button" onClick={() => { setReviewModal(null); setNotes(''); }} className="btn-secondary" disabled={reviewMutation.isPending}>
                Cancel
              </button>
              <button
                type="button"
                onClick={handleReview}
                className={reviewModal.action === 'approve' ? 'btn-success' : 'btn-danger'}
                disabled={reviewMutation.isPending}
              >
                {reviewMutation.isPending ? 'Processing...' : reviewModal.action === 'approve' ? 'Approve' : 'Reject'}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
