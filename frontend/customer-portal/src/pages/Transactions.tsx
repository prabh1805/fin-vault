import { useState } from 'react';
import { useAccounts } from '../hooks/useAccounts';
import { useAccountTransactions } from '../hooks/useTransactions';
import PageHeader from '../components/PageHeader';
import StatusBadge from '../components/StatusBadge';
import DataTable, { Column } from '../components/DataTable';
import LoadingSkeleton from '../components/LoadingSkeleton';
import type { Transaction } from '../types';

const columns: Column<Transaction>[] = [
  {
    key: 'date',
    header: 'Date',
    render: (tx) => new Date(tx.createdAt).toLocaleDateString(),
  },
  {
    key: 'ref',
    header: 'Reference',
    render: (tx) => <span className="font-mono text-xs text-gray-500">{tx.referenceNumber}</span>,
  },
  {
    key: 'description',
    header: 'Description',
    render: (tx) => <span className="font-medium text-gray-900">{tx.description}</span>,
  },
  {
    key: 'type',
    header: 'Type',
    render: (tx) => <StatusBadge status={tx.type} />,
  },
  {
    key: 'amount',
    header: 'Amount',
    render: (tx) => (
      <span className={tx.type === 'Deposit' ? 'font-semibold text-green-600' : 'font-semibold text-gray-900'}>
        {tx.type === 'Deposit' ? '+' : '-'}
        {new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(tx.amount)}
      </span>
    ),
    className: 'text-right',
  },
  {
    key: 'status',
    header: 'Status',
    render: (tx) => <StatusBadge status={tx.status} />,
  },
];

export default function Transactions() {
  const { data: accounts } = useAccounts();
  const [selectedAccountId, setSelectedAccountId] = useState('');
  const accountId = selectedAccountId || accounts?.[0]?.id || '';

  const [filters, setFilters] = useState({
    page: 1,
    pageSize: 15,
    dateFrom: '',
    dateTo: '',
    type: '',
    status: '',
  });

  const { data, isLoading, isError } = useAccountTransactions(accountId, filters);

  if (isLoading) {
    return (
      <div className="space-y-6">
        <PageHeader title="Transactions" />
        <LoadingSkeleton type="table" rows={10} />
      </div>
    );
  }

  if (isError) {
    return (
      <div className="space-y-6">
        <PageHeader title="Transactions" />
        <div className="card text-center text-sm text-red-600">Failed to load transactions.</div>
      </div>
    );
  }

  const totalPages = data ? Math.ceil(data.totalCount / filters.pageSize) : 1;

  return (
    <div className="space-y-6">
      <PageHeader title="Transactions" description="View your complete transaction history" />

      <div className="card">
        <div className="flex flex-wrap items-end gap-4">
          {accounts && accounts.length > 1 && (
            <div>
              <label className="mb-1 block text-xs font-medium text-gray-600">Account</label>
              <select
                value={selectedAccountId}
                onChange={(e) => { setSelectedAccountId(e.target.value); setFilters(f => ({ ...f, page: 1 })); }}
                className="input-field w-52"
              >
                {accounts.map((a) => (
                  <option key={a.id} value={a.id}>{a.accountNumber} ({a.accountType})</option>
                ))}
              </select>
            </div>
          )}
          <div>
            <label className="mb-1 block text-xs font-medium text-gray-600">Type</label>
            <select
              value={filters.type}
              onChange={(e) => setFilters((f) => ({ ...f, type: e.target.value, page: 1 }))}
              className="input-field w-44"
            >
              <option value="">All</option>
              <option value="Deposit">Deposit</option>
              <option value="Withdrawal">Withdrawal</option>
              <option value="InternalTransfer">Internal Transfer</option>
              <option value="ExternalTransfer">External Transfer</option>
            </select>
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium text-gray-600">Status</label>
            <select
              value={filters.status}
              onChange={(e) => setFilters((f) => ({ ...f, status: e.target.value, page: 1 }))}
              className="input-field w-36"
            >
              <option value="">All</option>
              <option value="Completed">Completed</option>
              <option value="Pending">Pending</option>
              <option value="Failed">Failed</option>
              <option value="Reversed">Reversed</option>
            </select>
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium text-gray-600">From</label>
            <input
              type="date"
              value={filters.dateFrom}
              onChange={(e) => setFilters((f) => ({ ...f, dateFrom: e.target.value, page: 1 }))}
              className="input-field w-40"
            />
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium text-gray-600">To</label>
            <input
              type="date"
              value={filters.dateTo}
              onChange={(e) => setFilters((f) => ({ ...f, dateTo: e.target.value, page: 1 }))}
              className="input-field w-40"
            />
          </div>
          <button
            type="button"
            onClick={() => setFilters({ type: '', status: '', dateFrom: '', dateTo: '', page: 1, pageSize: 15 })}
            className="btn-secondary text-xs"
          >
            Clear
          </button>
        </div>
      </div>

      <DataTable
        columns={columns}
        data={data?.items ?? []}
        keyExtractor={(tx) => tx.id}
        page={data?.page}
        totalPages={totalPages}
        onPageChange={(p) => setFilters((f) => ({ ...f, page: p }))}
        emptyMessage="No transactions match your filters."
      />
    </div>
  );
}
