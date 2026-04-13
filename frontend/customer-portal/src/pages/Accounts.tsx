import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAccounts, useCreateAccount } from '../hooks/useAccounts';
import PageHeader from '../components/PageHeader';
import StatusBadge from '../components/StatusBadge';
import LoadingSkeleton from '../components/LoadingSkeleton';

export default function Accounts() {
  const navigate = useNavigate();
  const { data: accounts, isLoading, isError } = useAccounts();
  const createAccount = useCreateAccount();
  const [showCreate, setShowCreate] = useState(false);
  const [newType, setNewType] = useState('Savings');

  const handleCreate = () => {
    createAccount.mutate(
      { accountType: newType },
      { onSuccess: () => setShowCreate(false) },
    );
  };

  if (isLoading) {
    return (
      <div className="space-y-6">
        <PageHeader title="Accounts" />
        <LoadingSkeleton type="card" rows={3} />
      </div>
    );
  }

  if (isError) {
    return (
      <div className="space-y-6">
        <PageHeader title="Accounts" />
        <div className="card text-center text-sm text-red-600">Failed to load accounts.</div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <PageHeader title="Accounts" description="Manage your bank accounts" />
        <button type="button" onClick={() => setShowCreate(true)} className="btn-primary">
          Open New Account
        </button>
      </div>

      {showCreate && (
        <div className="card space-y-4">
          <h3 className="text-lg font-semibold text-gray-900">Open New Account</h3>
          <div>
            <label className="mb-1.5 block text-sm font-medium text-gray-700">Account Type</label>
            <select value={newType} onChange={(e) => setNewType(e.target.value)} className="input-field max-w-xs">
              <option value="Savings">Savings</option>
              <option value="Current">Current</option>
              <option value="FixedDeposit">Fixed Deposit</option>
            </select>
          </div>
          <div className="flex gap-3">
            <button type="button" onClick={handleCreate} className="btn-primary" disabled={createAccount.isPending}>
              {createAccount.isPending ? 'Creating...' : 'Create Account'}
            </button>
            <button type="button" onClick={() => setShowCreate(false)} className="btn-secondary">Cancel</button>
          </div>
          {createAccount.isError && (
            <p className="text-sm text-red-600">Failed to create account.</p>
          )}
        </div>
      )}

      {accounts && accounts.length > 0 ? (
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {accounts.map((acc) => (
            <button
              key={acc.id}
              type="button"
              onClick={() => navigate(`/accounts/${acc.id}`)}
              className="card text-left transition hover:shadow-md"
            >
              <div className="mb-3 flex items-center justify-between">
                <span className="text-sm font-medium text-gray-500">{acc.accountType}</span>
                <StatusBadge status={acc.status} />
              </div>
              <p className="text-2xl font-bold text-gray-900">
                {new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(acc.balance)}
              </p>
              <p className="mt-2 text-sm text-gray-500">{acc.accountNumber}</p>
              <p className="mt-1 text-xs text-gray-400">
                Opened {new Date(acc.createdAt).toLocaleDateString()}
              </p>
            </button>
          ))}
        </div>
      ) : (
        <div className="card py-12 text-center">
          <p className="mb-4 text-sm text-gray-500">No accounts yet. Open your first account to get started.</p>
          <button type="button" onClick={() => setShowCreate(true)} className="btn-primary">
            Open New Account
          </button>
        </div>
      )}
    </div>
  );
}
