import { useGetAccountsUseCase } from '@/application/accounts/useGetAccountsUseCase';
import { useGetTransactionsUseCase } from '@/application/transactions/useGetTransactionsUseCase';
import { Card, CardContent, CardHeader, CardTitle } from '@/presentation/components/ui/card';
import { Badge } from '@/presentation/components/ui/badge';
import {
  ResponsiveContainer,
  LineChart,
  Line,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
} from 'recharts';
import { format } from 'date-fns';

export function DashboardPage() {
  const { data: accountsPage } = useGetAccountsUseCase(1, 100);
  const { data: txPage } = useGetTransactionsUseCase({ page: 1, pageSize: 100 });

  const accounts = accountsPage?.data ?? [];
  const transactions = txPage?.data ?? [];

  const totalBalance = accounts.reduce((sum, a) => sum + a.balance, 0);
  const activeCount = accounts.filter((a) => a.status === 'Active').length;
  const creditCount = transactions.filter((t) => t.type === 'Credit').length;
  const debitCount = transactions.filter((t) => t.type === 'Debit').length;

  // Group transactions by day for chart
  const chartData = Object.entries(
    transactions.reduce<Record<string, number>>((acc, t) => {
      const day = format(new Date(t.executedAt), 'MMM dd');
      acc[day] = (acc[day] ?? 0) + (t.type === 'Credit' ? t.amount : -t.amount);
      return acc;
    }, {})
  )
    .slice(-14)
    .map(([date, balance]) => ({ date, balance }));

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-semibold">Dashboard</h1>
        <p className="text-sm text-gray-500 mt-1">Overview of accounts and transactions</p>
      </div>

      {/* KPI cards */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-gray-500">Total Balance</CardTitle>
          </CardHeader>
          <CardContent>
            <p className="text-2xl font-bold">
              {totalBalance.toLocaleString('en-US', { style: 'currency', currency: 'USD' })}
            </p>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-gray-500">Active Accounts</CardTitle>
          </CardHeader>
          <CardContent>
            <p className="text-2xl font-bold">{activeCount}</p>
            <p className="text-xs text-gray-500">{accounts.length} total</p>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-gray-500">Credits (recent)</CardTitle>
          </CardHeader>
          <CardContent>
            <p className="text-2xl font-bold text-green-600">{creditCount}</p>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-gray-500">Debits (recent)</CardTitle>
          </CardHeader>
          <CardContent>
            <p className="text-2xl font-bold text-red-500">{debitCount}</p>
          </CardContent>
        </Card>
      </div>

      {/* Balance trend chart */}
      <Card>
        <CardHeader>
          <CardTitle className="text-base">Balance Trend (last 14 days)</CardTitle>
        </CardHeader>
        <CardContent>
          {chartData.length === 0 ? (
            <p className="text-sm text-gray-400 py-8 text-center">No transaction data</p>
          ) : (
            <ResponsiveContainer width="100%" height={240}>
              <LineChart data={chartData}>
                <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
                <XAxis dataKey="date" tick={{ fontSize: 12 }} />
                <YAxis tick={{ fontSize: 12 }} />
                <Tooltip />
                <Line
                  type="monotone"
                  dataKey="balance"
                  stroke="#3b82f6"
                  strokeWidth={2}
                  dot={false}
                />
              </LineChart>
            </ResponsiveContainer>
          )}
        </CardContent>
      </Card>

      {/* Recent transactions */}
      <Card>
        <CardHeader>
          <CardTitle className="text-base">Recent Transactions</CardTitle>
        </CardHeader>
        <CardContent className="p-0">
          {transactions.length === 0 ? (
            <p className="text-sm text-gray-400 p-6 text-center">No transactions</p>
          ) : (
            <div className="divide-y divide-gray-100">
              {transactions.slice(0, 8).map((t) => (
                <div key={t.id} className="flex items-center justify-between px-6 py-3">
                  <div>
                    <p className="text-sm font-medium">{t.description}</p>
                    <p className="text-xs text-gray-500">
                      {format(new Date(t.executedAt), 'MMM dd, yyyy')}
                    </p>
                  </div>
                  <div className="flex items-center gap-3">
                    <Badge variant={t.type === 'Credit' ? 'default' : 'secondary'}>
                      {t.type}
                    </Badge>
                    <span
                      className={`text-sm font-semibold ${
                        t.type === 'Credit' ? 'text-green-600' : 'text-red-500'
                      }`}
                    >
                      {t.type === 'Credit' ? '+' : '-'}
                      {t.amount.toLocaleString('en-US', {
                        style: 'currency',
                        currency: t.currency,
                      })}
                    </span>
                  </div>
                </div>
              ))}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
