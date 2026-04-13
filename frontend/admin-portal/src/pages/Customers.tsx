import { useState, useMemo } from 'react';
import { useCustomers, useCustomerAccounts } from '../hooks/useCustomers';
import PageHeader from '../components/PageHeader';
import DataTable, { type Column } from '../components/DataTable';
import StatusBadge from '../components/StatusBadge';
import LoadingSkeleton from '../components/LoadingSkeleton';
import type { User, Account } from '../types';

export default function Customers() {
  const [search, setSearch] = useState('');
  const customers = useCustomers();
  const [selectedCustomer, setSelectedCustomer] = useState<User | null>(null);

  const filteredCustomers = useMemo(() => {
    const list = customers.data ?? [];
    if (!search) return list;
    const q = search.toLowerCase();
    return list.filter(
      (u) =>
        u.firstName.toLowerCase().includes(q) ||
        u.lastName.toLowerCase().includes(q) ||
        u.email.toLowerCase().includes(q),
    );
  }, [customers.data, search]);

  const columns: Column<User>[] = [
    {
      key: 'name',
      header: 'Name',
      render: (u) => `${u.firstName} ${u.lastName}`,
    },
    { key: 'email', header: 'Email', render: (u) => u.email },
    { key: 'role', header: 'Role', render: (u) => u.role },
    {
      key: 'actions',
      header: '',
      render: (u) => (
        <button
          type="button"
          onClick={(e) => { e.stopPropagation(); setSelectedCustomer(u); }}
          className="text-xs text-primary-600 hover:underline"
        >
          View Profile
        </button>
      ),
    },
  ];

  return (
    <div>
      <PageHeader title="Customers" description="View all registered customers" />

      <div className="mb-4">
        <input
          type="text"
          placeholder="Search by name or email..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="input-field max-w-sm"
        />
      </div>

      {customers.isLoading ? (
        <LoadingSkeleton rows={8} />
      ) : customers.isError ? (
        <div className="card py-12 text-center text-sm text-red-600">Failed to load customers.</div>
      ) : (
        <DataTable
          columns={columns}
          data={filteredCustomers}
          keyExtractor={(u) => u.id}
          emptyMessage="No customers found."
        />
      )}

      {selectedCustomer && (
        <CustomerProfileModal
          customer={selectedCustomer}
          onClose={() => setSelectedCustomer(null)}
        />
      )}
    </div>
  );
}

function CustomerProfileModal({ customer, onClose }: { customer: User; onClose: () => void }) {
  const accounts = useCustomerAccounts(customer.id);

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center">
      <div className="fixed inset-0 bg-black/40" onClick={onClose} />
      <div className="relative w-full max-w-2xl max-h-[90vh] overflow-y-auto rounded-xl bg-white p-6 shadow-xl">
        <h3 className="text-lg font-semibold text-gray-900">
          {customer.firstName} {customer.lastName}
        </h3>
        <div className="mt-2 space-y-1 text-sm text-gray-600">
          <p>Email: {customer.email}</p>
          <p>Role: {customer.role}</p>
        </div>

        <div className="mt-6">
          <h4 className="mb-2 text-sm font-semibold text-gray-900">Accounts</h4>
          {accounts.isLoading ? (
            <div className="animate-pulse space-y-2">
              {[1, 2].map((i) => <div key={i} className="h-10 rounded bg-gray-100" />)}
            </div>
          ) : !accounts.data?.length ? (
            <p className="text-sm text-gray-500">No accounts.</p>
          ) : (
            <div className="space-y-2">
              {accounts.data.map((acc: Account) => (
                <div key={acc.id} className="flex items-center justify-between rounded-lg border border-gray-200 p-3">
                  <div>
                    <span className="font-mono text-sm">{acc.accountNumber}</span>
                    <span className="ml-2 text-xs text-gray-500">{acc.accountType}</span>
                  </div>
                  <div className="flex items-center gap-3">
                    <span className="text-sm font-medium">
                      {new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(acc.balance)}
                    </span>
                    <StatusBadge status={acc.status} />
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>

        <div className="mt-6 flex justify-end">
          <button type="button" onClick={onClose} className="btn-secondary">Close</button>
        </div>
      </div>
    </div>
  );
}
