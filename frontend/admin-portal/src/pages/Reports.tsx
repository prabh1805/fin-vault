import { useState } from 'react';
import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, Legend,
  PieChart, Pie, Cell,
} from 'recharts';
import { useAccountSummary, useTransactionReport, useLoanPortfolio } from '../hooks/useReports';
import PageHeader from '../components/PageHeader';
import LoadingSkeleton from '../components/LoadingSkeleton';

const TABS = ['Accounts', 'Transactions', 'Loans'] as const;
type Tab = (typeof TABS)[number];
const PIE_COLORS = ['#6366f1', '#f59e0b', '#10b981', '#ef4444', '#8b5cf6'];

function formatCurrency(value: number) {
  return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD', maximumFractionDigits: 0 }).format(value);
}

function downloadCsv(filename: string, headers: string[], rows: string[][]) {
  const csv = [headers.join(','), ...rows.map((r) => r.join(','))].join('\n');
  const blob = new Blob([csv], { type: 'text/csv' });
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = filename;
  a.click();
  URL.revokeObjectURL(url);
}

export default function Reports() {
  const [tab, setTab] = useState<Tab>('Accounts');

  return (
    <div>
      <PageHeader title="Reports" description="Analytics and reporting" />

      <div className="mb-6 flex gap-1 rounded-lg bg-gray-100 p-1">
        {TABS.map((t) => (
          <button
            key={t}
            type="button"
            onClick={() => setTab(t)}
            className={`flex-1 rounded-md px-4 py-2 text-sm font-medium transition ${
              tab === t ? 'bg-white text-gray-900 shadow-sm' : 'text-gray-500 hover:text-gray-700'
            }`}
          >
            {t}
          </button>
        ))}
      </div>

      {tab === 'Accounts' && <AccountsReport />}
      {tab === 'Transactions' && <TransactionsReport />}
      {tab === 'Loans' && <LoansReport />}
    </div>
  );
}

function AccountsReport() {
  const { data, isLoading, isError } = useAccountSummary();

  if (isLoading) return <LoadingSkeleton rows={3} />;
  if (isError) return <div className="card py-8 text-center text-sm text-red-600">Failed to load report.</div>;

  const chartData = Object.entries(data?.accountsByType ?? {}).map(
    ([type, count]) => ({ accountType: type, count }),
  );

  const handleExport = () => {
    downloadCsv(
      'accounts-report.csv',
      ['Metric', 'Value'],
      [
        ['Total Accounts', String(data?.totalAccounts ?? 0)],
        ['KYC Pending', String(data?.kycPendingCount ?? 0)],
        ...chartData.map((r) => [r.accountType, String(r.count)]),
      ],
    );
  };

  return (
    <div className="space-y-6">
      <div className="flex justify-end">
        <button type="button" onClick={handleExport} className="btn-secondary text-sm">Export CSV</button>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
        <div className="card">
          <p className="text-sm font-medium text-gray-500">Total Accounts</p>
          <p className="mt-2 text-2xl font-bold text-gray-900">{(data?.totalAccounts ?? 0).toLocaleString()}</p>
        </div>
        <div className="card">
          <p className="text-sm font-medium text-gray-500">KYC Pending</p>
          <p className="mt-2 text-2xl font-bold text-gray-900">{(data?.kycPendingCount ?? 0).toLocaleString()}</p>
        </div>
        <div className="card">
          <p className="text-sm font-medium text-gray-500">Account Types</p>
          <p className="mt-2 text-2xl font-bold text-gray-900">{chartData.length}</p>
        </div>
      </div>

      {chartData.length > 0 && (
        <div className="card">
          <h3 className="mb-4 text-sm font-semibold text-gray-900">Distribution by Type</h3>
          <ResponsiveContainer width="100%" height={300}>
            <PieChart>
              <Pie data={chartData} dataKey="count" nameKey="accountType" cx="50%" cy="50%" outerRadius={100} label>
                {chartData.map((_, i) => (
                  <Cell key={i} fill={PIE_COLORS[i % PIE_COLORS.length]} />
                ))}
              </Pie>
              <Tooltip />
              <Legend />
            </PieChart>
          </ResponsiveContainer>
        </div>
      )}
    </div>
  );
}

function TransactionsReport() {
  const [dateFrom, setDateFrom] = useState('');
  const [dateTo, setDateTo] = useState('');
  const { data, isLoading, isError } = useTransactionReport(dateFrom || undefined, dateTo || undefined);

  if (isLoading) return <LoadingSkeleton rows={5} />;
  if (isError) return <div className="card py-8 text-center text-sm text-red-600">Failed to load report.</div>;

  const breakdownData = Object.entries(data?.breakdownByType ?? {}).map(
    ([type, count]) => ({ type, count }),
  );

  const handleExport = () => {
    downloadCsv(
      'transactions-report.csv',
      ['Metric', 'Value'],
      [
        ['Total Volume', String(data?.totalVolume ?? 0)],
        ['Total Value', String(data?.totalValue ?? 0)],
        ...breakdownData.map((r) => [r.type, String(r.count)]),
      ],
    );
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center gap-3">
        <input
          type="date"
          value={dateFrom}
          onChange={(e) => setDateFrom(e.target.value)}
          className="input-field max-w-[170px]"
        />
        <input
          type="date"
          value={dateTo}
          onChange={(e) => setDateTo(e.target.value)}
          className="input-field max-w-[170px]"
        />
        <div className="ml-auto">
          <button type="button" onClick={handleExport} className="btn-secondary text-sm">Export CSV</button>
        </div>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
        <div className="card">
          <p className="text-sm font-medium text-gray-500">Total Volume</p>
          <p className="mt-2 text-2xl font-bold text-gray-900">{(data?.totalVolume ?? 0).toLocaleString()}</p>
        </div>
        <div className="card">
          <p className="text-sm font-medium text-gray-500">Total Value</p>
          <p className="mt-2 text-2xl font-bold text-gray-900">{formatCurrency(data?.totalValue ?? 0)}</p>
        </div>
      </div>

      {breakdownData.length > 0 && (
        <div className="card">
          <h3 className="mb-4 text-sm font-semibold text-gray-900">Breakdown by Type</h3>
          <ResponsiveContainer width="100%" height={300}>
            <BarChart data={breakdownData}>
              <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
              <XAxis dataKey="type" tick={{ fontSize: 12 }} />
              <YAxis tick={{ fontSize: 12 }} />
              <Tooltip />
              <Legend />
              <Bar dataKey="count" name="Transactions" fill="#6366f1" />
            </BarChart>
          </ResponsiveContainer>
        </div>
      )}
    </div>
  );
}

function LoansReport() {
  const { data, isLoading, isError } = useLoanPortfolio();

  if (isLoading) return <LoadingSkeleton rows={4} />;
  if (isError) return <div className="card py-8 text-center text-sm text-red-600">Failed to load report.</div>;

  const handleExport = () => {
    downloadCsv(
      'loans-report.csv',
      ['Metric', 'Value'],
      [
        ['Total Disbursed', String(data?.totalDisbursed ?? 0)],
        ['Active Loans', String(data?.activeLoans ?? 0)],
        ['NPA Count', String(data?.npaCount ?? 0)],
        ['Collections Due', String(data?.collectionsDue ?? 0)],
      ],
    );
  };

  return (
    <div className="space-y-6">
      <div className="flex justify-end">
        <button type="button" onClick={handleExport} className="btn-secondary text-sm">Export CSV</button>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <div className="card">
          <p className="text-sm font-medium text-gray-500">Total Disbursed</p>
          <p className="mt-2 text-2xl font-bold text-gray-900">{formatCurrency(data?.totalDisbursed ?? 0)}</p>
        </div>
        <div className="card">
          <p className="text-sm font-medium text-gray-500">Active Loans</p>
          <p className="mt-2 text-2xl font-bold text-gray-900">{(data?.activeLoans ?? 0).toLocaleString()}</p>
        </div>
        <div className="card">
          <p className="text-sm font-medium text-gray-500">NPA Count</p>
          <p className="mt-2 text-2xl font-bold text-red-600">{(data?.npaCount ?? 0).toLocaleString()}</p>
        </div>
        <div className="card">
          <p className="text-sm font-medium text-gray-500">Collections Due</p>
          <p className="mt-2 text-2xl font-bold text-gray-900">{formatCurrency(data?.collectionsDue ?? 0)}</p>
        </div>
      </div>

      <div className="card">
        <h3 className="mb-4 text-sm font-semibold text-gray-900">Portfolio Overview</h3>
        <ResponsiveContainer width="100%" height={300}>
          <BarChart
            data={[
              { name: 'Disbursed', value: data?.totalDisbursed ?? 0 },
              { name: 'Collections Due', value: data?.collectionsDue ?? 0 },
            ]}
          >
            <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
            <XAxis dataKey="name" tick={{ fontSize: 12 }} />
            <YAxis tick={{ fontSize: 12 }} />
            <Tooltip formatter={(value: number) => formatCurrency(value)} />
            <Bar dataKey="value" name="Amount" fill="#6366f1" />
          </BarChart>
        </ResponsiveContainer>
      </div>
    </div>
  );
}
