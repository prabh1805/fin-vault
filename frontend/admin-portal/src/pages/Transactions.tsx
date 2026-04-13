import { useState, useMemo } from 'react';
import { useAllTransactions } from '../hooks/useTransactions';
import { useAccounts } from '../hooks/useAccounts';
import PageHeader from '../components/PageHeader';
import DataTable, { type Column } from '../components/DataTable';
import StatusBadge from '../components/StatusBadge';
import LoadingSkeleton from '../components/LoadingSkeleton';
import type { Transaction } from '../types';

export default function Transactions() {
  const [selectedAccountId, setSelectedAccountId] = useState('');
  const [page, setPage] = useState(1);
  const [type, setType] = useState('');
  const [dateFrom, setDateFrom] = useState('');
  const [dateTo, setDateTo] = useState('');

  const accounts = useAccounts();

  const filters = useMemo(() => ({
    type: type || undefined,
    dateFrom: dateFrom || undefined,
    dateTo: dateTo || undefined,
    page,
    pageSize: 20,
  }), [type, dateFrom, dateTo, page]);

  const transactions = useAllTransactions(selectedAccountId, filters);

  const columns: Column<Transaction>[] = [
    {
      key: 'referenceNumber',
      header: 'Reference',
      render: (t) => <span className="font-mono text-xs">{t.referenceNumber}</span>,
    },
    { key: 'type', header: 'Type', render: (t) => <StatusBadge status={t.type} /> },
    {
      key: 'amount',
      header: 'Amount',
      render: (t) => (
        <span className={t.type === 'Deposit' ? 'text-green-600' : 'text-gray-900'}>
          {new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(t.amount)}
        </span>
      ),
    },
    {
      key: 'description',
      header: 'Description',
      render: (t) => <span className="max-w-[200px] truncate block">{t.description}</span>,
    },
    { key: 'status', header: 'Status', render: (t) => <StatusBadge status={t.status} /> },
    {
      key: 'date',
      header: 'Date',
      render: (t) => new Date(t.createdAt).toLocaleDateString(),
    },
  ];

  return (
    <div>
      <PageHeader title="Transactions" description="View and manage all transactions" />

      <div className="mb-4 flex flex-wrap gap-3">
        <select
          value={selectedAccountId}
          onChange={(e) => { setSelectedAccountId(e.target.value); setPage(1); }}
          className="input-field max-w-[280px]"
        >
          <option value="">Select an account...</option>
          {(accounts.data ?? []).map((acc) => (
            <option key={acc.id} value={acc.id}>
              {acc.accountNumber} — {acc.accountType}
            </option>
          ))}
        </select>
        <select
          value={type}
          onChange={(e) => { setType(e.target.value); setPage(1); }}
          className="input-field max-w-[180px]"
        >
          <option value="">All Types</option>
          <option value="Deposit">Deposit</option>
          <option value="Withdrawal">Withdrawal</option>
          <option value="InternalTransfer">Internal Transfer</option>
          <option value="ExternalTransfer">External Transfer</option>
        </select>
        <input
          type="date"
          value={dateFrom}
          onChange={(e) => { setDateFrom(e.target.value); setPage(1); }}
          className="input-field max-w-[170px]"
        />
        <input
          type="date"
          value={dateTo}
          onChange={(e) => { setDateTo(e.target.value); setPage(1); }}
          className="input-field max-w-[170px]"
        />
      </div>

      {!selectedAccountId ? (
        <div className="card py-12 text-center text-sm text-gray-500">
          Select an account to view its transactions.
        </div>
      ) : transactions.isLoading ? (
        <LoadingSkeleton rows={10} />
      ) : transactions.isError ? (
        <div className="card py-12 text-center text-sm text-red-600">Failed to load transactions.</div>
      ) : (
        <DataTable
          columns={columns}
          data={transactions.data?.items ?? []}
          keyExtractor={(t) => t.id}
          page={transactions.data?.page}
          totalPages={Math.ceil((transactions.data?.totalCount ?? 0) / (transactions.data?.pageSize ?? 20))}
          onPageChange={setPage}
          emptyMessage="No transactions found."
        />
      )}
    </div>
  );
}
