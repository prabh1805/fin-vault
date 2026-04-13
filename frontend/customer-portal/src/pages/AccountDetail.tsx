import { useParams, useNavigate } from 'react-router-dom';
import { useAccountById } from '../hooks/useAccounts';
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

export default function AccountDetail() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { data: account, isLoading: loadingAccount, isError: errorAccount } = useAccountById(id!);
  const { data: txResult, isLoading: loadingTx, isError: errorTx } = useAccountTransactions(id!, { pageSize: 10 });

  if (loadingAccount || loadingTx) {
    return (
      <div className="space-y-6">
        <PageHeader title="Account Details" />
        <LoadingSkeleton type="card" rows={1} />
        <LoadingSkeleton type="table" rows={5} />
      </div>
    );
  }

  if (errorAccount || errorTx || !account) {
    return (
      <div className="space-y-6">
        <PageHeader title="Account Details" />
        <div className="card text-center text-sm text-red-600">Failed to load account details.</div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div className="flex items-center gap-3">
        <button type="button" onClick={() => navigate('/accounts')} className="btn-secondary text-xs">
          ← Back
        </button>
        <PageHeader title="Account Details" />
      </div>

      <div className="card">
        <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-4">
          <div>
            <p className="text-sm text-gray-500">Account Number</p>
            <p className="mt-1 text-lg font-semibold text-gray-900">{account.accountNumber}</p>
          </div>
          <div>
            <p className="text-sm text-gray-500">Account Type</p>
            <p className="mt-1 text-lg font-semibold text-gray-900">{account.accountType}</p>
          </div>
          <div>
            <p className="text-sm text-gray-500">Balance</p>
            <p className="mt-1 text-lg font-semibold text-gray-900">
              {new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(account.balance)}
            </p>
          </div>
          <div>
            <p className="text-sm text-gray-500">Status</p>
            <div className="mt-1">
              <StatusBadge status={account.status} />
            </div>
          </div>
        </div>
      </div>

      <div>
        <h2 className="mb-4 text-lg font-semibold text-gray-900">Mini Statement (Last 10)</h2>
        <DataTable
          columns={columns}
          data={txResult?.items ?? []}
          keyExtractor={(tx) => tx.id}
          emptyMessage="No transactions for this account."
        />
      </div>
    </div>
  );
}
