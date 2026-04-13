import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useLoans, useLoanSchedule, useApplyForLoan } from '../hooks/useLoans';
import { useAccounts } from '../hooks/useAccounts';
import PageHeader from '../components/PageHeader';
import StatusBadge from '../components/StatusBadge';
import DataTable, { Column } from '../components/DataTable';
import LoadingSkeleton from '../components/LoadingSkeleton';
import type { Loan, LoanSchedule } from '../types';

const loanSchema = z.object({
  accountId: z.string().min(1, 'Select an account'),
  loanType: z.string().min(1, 'Select a loan type'),
  amount: z.coerce.number().positive('Amount must be greater than 0'),
  tenureMonths: z.coerce.number().int().min(6, 'Minimum 6 months').max(360, 'Maximum 360 months'),
});

type LoanFormData = z.infer<typeof loanSchema>;

const loanColumns: Column<Loan>[] = [
  {
    key: 'type',
    header: 'Type',
    render: (l) => <span className="font-medium text-gray-900">{l.loanType}</span>,
  },
  {
    key: 'amount',
    header: 'Principal',
    render: (l) =>
      new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(l.amount),
  },
  {
    key: 'rate',
    header: 'Rate',
    render: (l) => `${l.interestRate}%`,
  },
  {
    key: 'term',
    header: 'Term',
    render: (l) => `${l.tenureMonths} months`,
  },
  {
    key: 'emi',
    header: 'Monthly Payment',
    render: (l) =>
      new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(l.monthlyEmi ?? 0),
  },
  {
    key: 'status',
    header: 'Status',
    render: (l) => <StatusBadge status={l.status} />,
  },
  {
    key: 'date',
    header: 'Applied',
    render: (l) => new Date(l.appliedAt).toLocaleDateString(),
  },
];

const scheduleColumns: Column<LoanSchedule>[] = [
  { key: 'month', header: 'Month', render: (s) => String(s.installmentNumber) },
  {
    key: 'emi',
    header: 'EMI',
    render: (s) => new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(s.totalAmount),
  },
  {
    key: 'principal',
    header: 'Principal',
    render: (s) =>
      new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(s.principalAmount),
  },
  {
    key: 'interest',
    header: 'Interest',
    render: (s) =>
      new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(s.interestAmount),
  },
  {
    key: 'status',
    header: 'Status',
    render: (s) => <StatusBadge status={s.status} />,
  },
];

export default function Loans() {
  const [showForm, setShowForm] = useState(false);
  const [selectedLoanId, setSelectedLoanId] = useState<string | null>(null);
  const { data: loans, isLoading, isError } = useLoans();
  const { data: accounts } = useAccounts();
  const { data: schedule, isLoading: loadingSchedule } = useLoanSchedule(selectedLoanId ?? '');
  const applyMutation = useApplyForLoan();

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<LoanFormData>({ resolver: zodResolver(loanSchema) });

  const onSubmit = (data: LoanFormData) => {
    applyMutation.mutate(data, {
      onSuccess: () => {
        setShowForm(false);
        reset();
      },
    });
  };

  if (isLoading) {
    return (
      <div className="space-y-6">
        <PageHeader title="Loans" />
        <LoadingSkeleton type="table" rows={5} />
      </div>
    );
  }

  if (isError) {
    return (
      <div className="space-y-6">
        <PageHeader title="Loans" />
        <div className="card text-center text-sm text-red-600">Failed to load loans.</div>
      </div>
    );
  }

  const activeAccounts = accounts?.filter((a) => a.status === 'Active') ?? [];

  return (
    <div className="space-y-6">
      <PageHeader
        title="Loans"
        description="Apply for loans and track your applications"
        actionLabel={showForm ? undefined : 'Apply for Loan'}
        onAction={() => setShowForm(true)}
      />

      {showForm && (
        <form onSubmit={handleSubmit(onSubmit)} className="card space-y-4">
          <h2 className="text-lg font-semibold text-gray-900">New Loan Application</h2>
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <div>
              <label className="mb-1.5 block text-sm font-medium text-gray-700">Account</label>
              <select {...register('accountId')} className={`input-field ${errors.accountId ? 'input-error' : ''}`}>
                <option value="">Select account</option>
                {activeAccounts.map((a) => (
                  <option key={a.id} value={a.id}>
                    {a.accountType} — •••• {a.accountNumber.slice(-4)}
                  </option>
                ))}
              </select>
              {errors.accountId && <p className="mt-1 text-xs text-red-600">{errors.accountId.message}</p>}
            </div>
            <div>
              <label className="mb-1.5 block text-sm font-medium text-gray-700">Loan Type</label>
              <select {...register('loanType')} className={`input-field ${errors.loanType ? 'input-error' : ''}`}>
                <option value="">Select type</option>
                <option value="Personal">Personal</option>
                <option value="Home">Home</option>
                <option value="Auto">Auto</option>
                <option value="Education">Education</option>
              </select>
              {errors.loanType && <p className="mt-1 text-xs text-red-600">{errors.loanType.message}</p>}
            </div>
            <div>
              <label className="mb-1.5 block text-sm font-medium text-gray-700">Amount</label>
              <input type="number" step="0.01" {...register('amount')} className={`input-field ${errors.amount ? 'input-error' : ''}`} placeholder="0.00" />
              {errors.amount && <p className="mt-1 text-xs text-red-600">{errors.amount.message}</p>}
            </div>
            <div>
              <label className="mb-1.5 block text-sm font-medium text-gray-700">Term (months)</label>
              <input type="number" {...register('tenureMonths')} className={`input-field ${errors.tenureMonths ? 'input-error' : ''}`} placeholder="12" />
              {errors.tenureMonths && <p className="mt-1 text-xs text-red-600">{errors.tenureMonths.message}</p>}
            </div>
          </div>

          {applyMutation.isError && (
            <div className="rounded-lg bg-red-50 p-3 text-sm text-red-700">Failed to submit application.</div>
          )}

          <div className="flex gap-3">
            <button type="submit" className="btn-primary" disabled={applyMutation.isPending}>
              {applyMutation.isPending ? 'Submitting...' : 'Submit Application'}
            </button>
            <button type="button" onClick={() => { setShowForm(false); reset(); }} className="btn-secondary">
              Cancel
            </button>
          </div>
        </form>
      )}

      <DataTable
        columns={loanColumns}
        data={loans ?? []}
        keyExtractor={(l) => l.id}
        onRowClick={(l) => setSelectedLoanId(selectedLoanId === l.id ? null : l.id)}
        emptyMessage="No loan applications found."
      />

      {selectedLoanId && (
        <div className="space-y-4">
          <h2 className="text-lg font-semibold text-gray-900">EMI Schedule</h2>
          {loadingSchedule ? (
            <LoadingSkeleton type="table" rows={6} />
          ) : (
            <DataTable
              columns={scheduleColumns}
              data={schedule ?? []}
              keyExtractor={(s) => String(s.installmentNumber)}
              emptyMessage="No schedule available."
            />
          )}
        </div>
      )}
    </div>
  );
}
