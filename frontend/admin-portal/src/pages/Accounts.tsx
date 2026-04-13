import { useState, useMemo } from 'react';
import { useAccounts, useUpdateAccountStatus, useKycDocuments } from '../hooks/useAccounts';
import PageHeader from '../components/PageHeader';
import DataTable, { type Column } from '../components/DataTable';
import StatusBadge from '../components/StatusBadge';
import LoadingSkeleton from '../components/LoadingSkeleton';
import ConfirmModal from '../components/ConfirmModal';
import type { Account, KycDocument } from '../types';

export default function Accounts() {
  const [search, setSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState('');
  const accounts = useAccounts();
  const updateStatus = useUpdateAccountStatus();

  const [confirmAction, setConfirmAction] = useState<{ account: Account; action: string } | null>(null);
  const [kycModal, setKycModal] = useState<string | null>(null);

  const filteredAccounts = useMemo(() => {
    let list = accounts.data ?? [];
    if (statusFilter) {
      list = list.filter((a) => a.status === statusFilter);
    }
    if (search) {
      const q = search.toLowerCase();
      list = list.filter((a) => a.accountNumber.toLowerCase().includes(q));
    }
    return list;
  }, [accounts.data, statusFilter, search]);

  const handleStatusAction = (account: Account, action: string) => {
    setConfirmAction({ account, action });
  };

  const executeStatusChange = () => {
    if (!confirmAction) return;
    const newStatus = confirmAction.action === 'freeze' ? 'Frozen' : 'Active';
    updateStatus.mutate(
      { accountId: confirmAction.account.id, status: newStatus },
      { onSuccess: () => setConfirmAction(null) },
    );
  };

  const columns: Column<Account>[] = [
    { key: 'accountNumber', header: 'Account #', render: (a) => <span className="font-mono text-sm">{a.accountNumber}</span> },
    { key: 'accountType', header: 'Type', render: (a) => a.accountType },
    {
      key: 'balance',
      header: 'Balance',
      render: (a) => new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(a.balance),
    },
    { key: 'status', header: 'Status', render: (a) => <StatusBadge status={a.status} /> },
    {
      key: 'actions',
      header: 'Actions',
      render: (a) => (
        <div className="flex gap-2">
          {a.status === 'Active' && (
            <button type="button" onClick={(e) => { e.stopPropagation(); handleStatusAction(a, 'freeze'); }} className="text-xs text-blue-600 hover:underline">
              Freeze
            </button>
          )}
          {a.status === 'Frozen' && (
            <button type="button" onClick={(e) => { e.stopPropagation(); handleStatusAction(a, 'unfreeze'); }} className="text-xs text-green-600 hover:underline">
              Unfreeze
            </button>
          )}
          <button type="button" onClick={(e) => { e.stopPropagation(); setKycModal(a.id); }} className="text-xs text-primary-600 hover:underline">
            KYC
          </button>
        </div>
      ),
    },
  ];

  return (
    <div>
      <PageHeader title="Accounts" description="Manage all customer accounts" />

      <div className="mb-4 flex flex-col gap-3 sm:flex-row">
        <input
          type="text"
          placeholder="Search by account number..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="input-field max-w-sm"
        />
        <select
          value={statusFilter}
          onChange={(e) => setStatusFilter(e.target.value)}
          className="input-field max-w-[180px]"
        >
          <option value="">All Statuses</option>
          <option value="Active">Active</option>
          <option value="Frozen">Frozen</option>
          <option value="Closed">Closed</option>
        </select>
      </div>

      {accounts.isLoading ? (
        <LoadingSkeleton rows={8} />
      ) : accounts.isError ? (
        <div className="card py-12 text-center text-sm text-red-600">Failed to load accounts.</div>
      ) : (
        <DataTable
          columns={columns}
          data={filteredAccounts}
          keyExtractor={(a) => a.id}
          emptyMessage="No accounts found."
        />
      )}

      <ConfirmModal
        open={!!confirmAction}
        title={confirmAction?.action === 'freeze' ? 'Freeze Account' : 'Unfreeze Account'}
        message={`Are you sure you want to ${confirmAction?.action} account ${confirmAction?.account.accountNumber}?`}
        confirmLabel={confirmAction?.action === 'freeze' ? 'Freeze' : 'Unfreeze'}
        variant={confirmAction?.action === 'freeze' ? 'danger' : 'success'}
        onConfirm={executeStatusChange}
        onCancel={() => setConfirmAction(null)}
        loading={updateStatus.isPending}
      />

      {kycModal && <KycModal accountId={kycModal} onClose={() => setKycModal(null)} />}
    </div>
  );
}

function KycModal({ accountId, onClose }: { accountId: string; onClose: () => void }) {
  const { data: docs, isLoading } = useKycDocuments(accountId);

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center">
      <div className="fixed inset-0 bg-black/40" onClick={onClose} />
      <div className="relative w-full max-w-lg rounded-xl bg-white p-6 shadow-xl">
        <h3 className="text-lg font-semibold text-gray-900">KYC Documents</h3>
        <div className="mt-4 max-h-80 space-y-3 overflow-y-auto">
          {isLoading ? (
            <div className="animate-pulse space-y-3">
              {[1, 2].map((i) => <div key={i} className="h-12 rounded bg-gray-100" />)}
            </div>
          ) : !docs?.length ? (
            <p className="text-sm text-gray-500">No KYC documents found.</p>
          ) : (
            docs.map((doc: KycDocument) => (
              <div key={doc.id} className="flex items-center justify-between rounded-lg border border-gray-200 p-3">
                <div>
                  <p className="text-sm font-medium text-gray-900">{doc.documentType}</p>
                  <p className="text-xs text-gray-500">Submitted {new Date(doc.submittedAt).toLocaleDateString()}</p>
                </div>
                <StatusBadge status={doc.status} />
              </div>
            ))
          )}
        </div>
        <div className="mt-6 flex justify-end">
          <button type="button" onClick={onClose} className="btn-secondary">Close</button>
        </div>
      </div>
    </div>
  );
}
