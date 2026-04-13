import { useNavigate } from 'react-router-dom';
import { useAccounts } from '../hooks/useAccounts';
import { useAccountTransactions } from '../hooks/useTransactions';
import { useAuthStore } from '../stores/authStore';
import PageHeader from '../components/PageHeader';
import StatusBadge from '../components/StatusBadge';
import LoadingSkeleton from '../components/LoadingSkeleton';

export default function Dashboard() {
  const navigate = useNavigate();
  const user = useAuthStore((s) => s.user);
  const { data: accounts, isLoading: loadingAccounts, isError: errorAccounts } = useAccounts();
  const firstAccountId = accounts?.[0]?.id ?? '';
  const { data: txResult, isLoading: loadingTx, isError: errorTx } = useAccountTransactions(firstAccountId, { pageSize: 5 });

  if (loadingAccounts || loadingTx) {
    return (
      <div className="space-y-6">
        <PageHeader title={`Welcome back, ${user?.firstName || ''}`} />
        <LoadingSkeleton type="card" rows={3} />
        <LoadingSkeleton type="table" rows={5} />
      </div>
    );
  }

  if (errorAccounts || errorTx) {
    return (
      <div className="space-y-6">
        <PageHeader title={`Welcome back, ${user?.firstName || ''}`} />
        <div className="card text-center text-sm text-red-600">Failed to load dashboard data. Please try again.</div>
      </div>
    );
  }

  const totalBalance = accounts?.reduce((sum, a) => sum + a.balance, 0) ?? 0;
  const transactions = txResult?.items ?? [];

  return (
    <div className="space-y-6">
      <PageHeader
        title={`Welcome back, ${user?.firstName || ''}`}
        description="Here's an overview of your finances"
      />

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <SummaryCard
          label="Total Balance"
          value={formatCurrency(totalBalance)}
          sub={`${accounts?.length ?? 0} account(s)`}
          color="primary"
        />
        <SummaryCard
          label="Active Accounts"
          value={String(accounts?.filter((a) => a.status === 'Active').length ?? 0)}
          sub="Currently active"
          color="green"
        />
        <SummaryCard
          label="Recent Transactions"
          value={String(txResult?.totalCount ?? 0)}
          sub="All time"
          color="indigo"
        />
        <SummaryCard
          label="This Month"
          value={formatCurrency(
            transactions
              .filter((t) => t.type === 'Withdrawal')
              .reduce((s, t) => s + t.amount, 0),
          )}
          sub="Total spent"
          color="orange"
        />
      </div>

      <div className="grid grid-cols-1 gap-6 lg:grid-cols-3">
        <div className="lg:col-span-2">
          <div className="card">
            <div className="mb-4 flex items-center justify-between">
              <h2 className="text-lg font-semibold text-gray-900">Recent Transactions</h2>
              <button
                type="button"
                onClick={() => navigate('/transactions')}
                className="text-sm font-medium text-primary-600 hover:text-primary-700"
              >
                View all
              </button>
            </div>
            {transactions.length === 0 ? (
              <p className="py-8 text-center text-sm text-gray-500">No transactions yet.</p>
            ) : (
              <div className="space-y-3">
                {transactions.map((tx) => (
                  <div key={tx.id} className="flex items-center justify-between rounded-lg border border-gray-100 p-3">
                    <div className="flex items-center gap-3">
                      <div
                        className={`flex h-9 w-9 items-center justify-center rounded-full text-sm ${
                          tx.type === 'Deposit'
                            ? 'bg-green-100 text-green-600'
                            : tx.type === 'InternalTransfer' || tx.type === 'ExternalTransfer'
                              ? 'bg-indigo-100 text-indigo-600'
                              : 'bg-orange-100 text-orange-600'
                        }`}
                      >
                        {tx.type === 'Deposit' ? '↓' : tx.type === 'InternalTransfer' || tx.type === 'ExternalTransfer' ? '↔' : '↑'}
                      </div>
                      <div>
                        <p className="text-sm font-medium text-gray-900">{tx.description}</p>
                        <p className="text-xs text-gray-500">{new Date(tx.createdAt).toLocaleDateString()}</p>
                      </div>
                    </div>
                    <div className="text-right">
                      <p className={`text-sm font-semibold ${tx.type === 'Deposit' ? 'text-green-600' : 'text-gray-900'}`}>
                        {tx.type === 'Deposit' ? '+' : '-'}{formatCurrency(tx.amount)}
                      </p>
                      <StatusBadge status={tx.status} />
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>
        </div>

        <div className="space-y-6">
          <div className="card">
            <h2 className="mb-4 text-lg font-semibold text-gray-900">Your Accounts</h2>
            {accounts && accounts.length > 0 ? (
              <div className="space-y-3">
                {accounts.map((acc) => (
                  <button
                    key={acc.id}
                    type="button"
                    onClick={() => navigate(`/accounts/${acc.id}`)}
                    className="flex w-full items-center justify-between rounded-lg border border-gray-100 p-3 text-left transition hover:bg-gray-50"
                  >
                    <div>
                      <p className="text-sm font-medium text-gray-900">{acc.accountType}</p>
                      <p className="text-xs text-gray-500">•••• {acc.accountNumber.slice(-4)}</p>
                    </div>
                    <div className="text-right">
                      <p className="text-sm font-semibold text-gray-900">{formatCurrency(acc.balance)}</p>
                      <StatusBadge status={acc.status} />
                    </div>
                  </button>
                ))}
              </div>
            ) : (
              <p className="text-sm text-gray-500">No accounts found.</p>
            )}
          </div>

          <div className="card">
            <h2 className="mb-4 text-lg font-semibold text-gray-900">Quick Transfer</h2>
            <button
              type="button"
              onClick={() => navigate('/transfer')}
              className="btn-primary w-full"
            >
              Send Money
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}

function SummaryCard({ label, value, sub, color }: { label: string; value: string; sub: string; color: string }) {
  const colorClasses: Record<string, string> = {
    primary: 'bg-primary-50 text-primary-700',
    green: 'bg-green-50 text-green-700',
    indigo: 'bg-indigo-50 text-indigo-700',
    orange: 'bg-orange-50 text-orange-700',
  };

  return (
    <div className="card">
      <div className={`mb-3 inline-flex rounded-lg p-2 ${colorClasses[color] || colorClasses.primary}`}>
        <svg className="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M12 6v12m-3-2.818l.879.659c1.171.879 3.07.879 4.242 0 1.172-.879 1.172-2.303 0-3.182C13.536 12.219 12.768 12 12 12c-.725 0-1.45-.22-2.003-.659-1.106-.879-1.106-2.303 0-3.182s2.9-.879 4.006 0l.415.33M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
        </svg>
      </div>
      <p className="text-sm text-gray-500">{label}</p>
      <p className="mt-1 text-2xl font-bold text-gray-900">{value}</p>
      <p className="mt-0.5 text-xs text-gray-400">{sub}</p>
    </div>
  );
}

function formatCurrency(amount: number) {
  return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(amount);
}
