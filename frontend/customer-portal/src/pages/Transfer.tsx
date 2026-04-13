import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useNavigate } from 'react-router-dom';
import { useAccounts } from '../hooks/useAccounts';
import { useCreateTransaction } from '../hooks/useTransactions';
import PageHeader from '../components/PageHeader';
import ConfirmModal from '../components/ConfirmModal';
import LoadingSkeleton from '../components/LoadingSkeleton';

const schema = z.object({
  accountId: z.string().min(1, 'Select a source account'),
  destinationAccountId: z.string().min(1, 'Enter a valid destination account ID'),
  amount: z.coerce.number().positive('Amount must be greater than 0'),
  description: z.string().min(1, 'Enter a description'),
});

type FormData = z.infer<typeof schema>;

export default function Transfer() {
  const navigate = useNavigate();
  const { data: accounts, isLoading } = useAccounts();
  const transferMutation = useCreateTransaction();
  const [confirmData, setConfirmData] = useState<FormData | null>(null);

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<FormData>({ resolver: zodResolver(schema) });

  const onSubmit = (data: FormData) => {
    setConfirmData(data);
  };

  const handleConfirm = () => {
    if (!confirmData) return;
    transferMutation.mutate(
      {
        ...confirmData,
        type: 'InternalTransfer',
        idempotencyKey: crypto.randomUUID(),
      },
      {
        onSuccess: () => navigate('/transactions'),
      },
    );
  };

  const activeAccounts = accounts?.filter((a) => a.status === 'Active') ?? [];
  const selectedAccount = activeAccounts.find((a) => a.id === confirmData?.accountId);

  if (isLoading) {
    return (
      <div className="space-y-6">
        <PageHeader title="Transfer Money" />
        <LoadingSkeleton type="form" rows={4} />
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <PageHeader title="Transfer Money" description="Send money to another account" />

      <div className="mx-auto max-w-lg">
        <form onSubmit={handleSubmit(onSubmit)} className="card space-y-5">
          <div>
            <label htmlFor="accountId" className="mb-1.5 block text-sm font-medium text-gray-700">
              Source Account
            </label>
            <select
              id="accountId"
              {...register('accountId')}
              className={`input-field ${errors.accountId ? 'input-error' : ''}`}
            >
              <option value="">Select an account</option>
              {activeAccounts.map((acc) => (
                <option key={acc.id} value={acc.id}>
                  {acc.accountType} — •••• {acc.accountNumber.slice(-4)} (
                  {new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(acc.balance)})
                </option>
              ))}
            </select>
            {errors.accountId && <p className="mt-1 text-xs text-red-600">{errors.accountId.message}</p>}
          </div>

          <div>
            <label htmlFor="destinationAccountId" className="mb-1.5 block text-sm font-medium text-gray-700">
              Destination Account ID
            </label>
            <input
              id="destinationAccountId"
              {...register('destinationAccountId')}
              className={`input-field ${errors.destinationAccountId ? 'input-error' : ''}`}
              placeholder="Enter destination account ID"
            />
            {errors.destinationAccountId && (
              <p className="mt-1 text-xs text-red-600">{errors.destinationAccountId.message}</p>
            )}
          </div>

          <div>
            <label htmlFor="amount" className="mb-1.5 block text-sm font-medium text-gray-700">
              Amount
            </label>
            <input
              id="amount"
              type="number"
              step="0.01"
              {...register('amount')}
              className={`input-field ${errors.amount ? 'input-error' : ''}`}
              placeholder="0.00"
            />
            {errors.amount && <p className="mt-1 text-xs text-red-600">{errors.amount.message}</p>}
          </div>

          <div>
            <label htmlFor="description" className="mb-1.5 block text-sm font-medium text-gray-700">
              Remarks
            </label>
            <input
              id="description"
              {...register('description')}
              className={`input-field ${errors.description ? 'input-error' : ''}`}
              placeholder="Payment for..."
            />
            {errors.description && <p className="mt-1 text-xs text-red-600">{errors.description.message}</p>}
          </div>

          {transferMutation.isError && (
            <div className="rounded-lg bg-red-50 p-3 text-sm text-red-700">
              Transfer failed. Please check the details and try again.
            </div>
          )}

          <button type="submit" className="btn-primary w-full">
            Review Transfer
          </button>
        </form>
      </div>

      <ConfirmModal
        open={!!confirmData}
        title="Confirm Transfer"
        message={`Send ${confirmData ? new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(confirmData.amount) : ''} from ${selectedAccount ? `•••• ${selectedAccount.accountNumber.slice(-4)}` : ''} to account ${confirmData?.destinationAccountId ?? ''}?`}
        confirmLabel="Send Money"
        onConfirm={handleConfirm}
        onCancel={() => setConfirmData(null)}
        loading={transferMutation.isPending}
      />
    </div>
  );
}
