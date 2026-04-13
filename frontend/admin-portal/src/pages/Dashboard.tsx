import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer,
  PieChart, Pie, Cell, Legend,
} from 'recharts';
import { useAccountSummary, useTransactionReport, useLoanPortfolio } from '../hooks/useReports';
import { useCustomers } from '../hooks/useCustomers';
import PageHeader from '../components/PageHeader';
import LoadingSkeleton from '../components/LoadingSkeleton';

const PIE_COLORS = ['#6366f1', '#f59e0b', '#10b981', '#ef4444'];

function formatCurrency(value: number) {
  return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(value);
}

export default function Dashboard() {
  const accountSummary = useAccountSummary();
  const txReport = useTransactionReport();
  const loanPortfolio = useLoanPortfolio();
  const customers = useCustomers();

  const isLoading = accountSummary.isLoading || txReport.isLoading || loanPortfolio.isLoading || customers.isLoading;
  const isError = accountSummary.isError || txReport.isError || loanPortfolio.isError || customers.isError;

  if (isLoading) return <LoadingSkeleton type="card" rows={4} />;

  if (isError) {
    return (
      <div className="card py-12 text-center">
        <p className="text-sm text-red-600">Failed to load dashboard data.</p>
      </div>
    );
  }

  const kpis = [
    { label: 'Total Customers', value: (customers.data?.length ?? 0).toLocaleString() },
    { label: 'Total Accounts', value: (accountSummary.data?.totalAccounts ?? 0).toLocaleString() },
    {
      label: 'Transaction Volume',
      value: (txReport.data?.totalVolume ?? 0).toLocaleString(),
      sub: formatCurrency(txReport.data?.totalValue ?? 0),
    },
    { label: 'Total Disbursed', value: formatCurrency(loanPortfolio.data?.totalDisbursed ?? 0) },
  ];

  const accountTypeData = Object.entries(accountSummary.data?.accountsByType ?? {}).map(
    ([type, count]) => ({ name: type, value: count }),
  );

  const txBreakdownData = Object.entries(txReport.data?.breakdownByType ?? {}).map(
    ([type, count]) => ({ name: type, value: count }),
  );

  return (
    <div>
      <PageHeader title="Dashboard" description="Overview of banking operations" />

      <div className="mb-6 grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        {kpis.map((kpi) => (
          <div key={kpi.label} className="card">
            <p className="text-sm font-medium text-gray-500">{kpi.label}</p>
            <p className="mt-2 text-2xl font-bold text-gray-900">{kpi.value}</p>
            {kpi.sub && <p className="mt-1 text-sm text-gray-500">{kpi.sub}</p>}
          </div>
        ))}
      </div>

      <div className="grid grid-cols-1 gap-6 lg:grid-cols-3">
        <div className="card lg:col-span-2">
          <h2 className="mb-4 text-lg font-semibold text-gray-900">Transaction Breakdown by Type</h2>
          {txBreakdownData.length === 0 ? (
            <div className="h-64 flex items-center justify-center text-sm text-gray-500">No data</div>
          ) : (
            <ResponsiveContainer width="100%" height={280}>
              <BarChart data={txBreakdownData}>
                <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
                <XAxis dataKey="name" tick={{ fontSize: 12 }} />
                <YAxis tick={{ fontSize: 12 }} />
                <Tooltip />
                <Bar dataKey="value" name="Transactions" fill="#6366f1" />
              </BarChart>
            </ResponsiveContainer>
          )}
        </div>

        <div className="card">
          <h2 className="mb-4 text-lg font-semibold text-gray-900">Accounts by Type</h2>
          {accountTypeData.length === 0 ? (
            <div className="h-64 flex items-center justify-center text-sm text-gray-500">No data</div>
          ) : (
            <ResponsiveContainer width="100%" height={280}>
              <PieChart>
                <Pie
                  data={accountTypeData}
                  dataKey="value"
                  nameKey="name"
                  cx="50%"
                  cy="50%"
                  outerRadius={90}
                  label={({ name }: { name: string }) => name}
                >
                  {accountTypeData.map((_, i) => (
                    <Cell key={i} fill={PIE_COLORS[i % PIE_COLORS.length]} />
                  ))}
                </Pie>
                <Tooltip formatter={(value: number) => [value, 'Accounts']} />
                <Legend />
              </PieChart>
            </ResponsiveContainer>
          )}
        </div>
      </div>
    </div>
  );
}
