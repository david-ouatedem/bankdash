import { useParams, Link } from 'react-router-dom';
import { useGetAccountByIdUseCase } from '@/application/accounts/useGetAccountByIdUseCase';
import { ROUTES } from '@/presentation/router/routes';
import { Badge } from '@/presentation/components/ui/badge';
import { Button } from '@/presentation/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/presentation/components/ui/card';
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/presentation/components/ui/table';
import { ChevronLeft } from 'lucide-react';
import { format } from 'date-fns';

export function ClientDetailPage() {
  const { id } = useParams<{ id: string }>();
  const { data, isLoading, isError } = useGetAccountByIdUseCase(id ?? '');

  if (isLoading) return <p className="text-sm text-gray-400 p-6">Loading…</p>;
  if (isError || !data)
    return <p className="text-sm text-red-500 p-6">Account not found.</p>;

  const { account, recentTransactions } = data;

  return (
    <div className="space-y-6">
      <div className="flex items-center gap-3">
        <Button variant="ghost" size="sm" asChild>
          <Link to={ROUTES.CLIENTS}>
            <ChevronLeft className="h-4 w-4 mr-1" />
            Back
          </Link>
        </Button>
        <h1 className="text-2xl font-semibold">{account.clientName}</h1>
        <Badge variant={account.status === 'Active' ? 'default' : 'secondary'}>
          {account.status}
        </Badge>
      </div>

      {/* Account details */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-gray-500">Balance</CardTitle>
          </CardHeader>
          <CardContent>
            <p className="text-2xl font-bold">
              {account.balance.toLocaleString('en-US', {
                style: 'currency',
                currency: account.currency,
              })}
            </p>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-gray-500">Account Number</CardTitle>
          </CardHeader>
          <CardContent>
            <p className="font-mono text-sm">{account.accountNumber}</p>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium text-gray-500">Email</CardTitle>
          </CardHeader>
          <CardContent>
            <p className="text-sm">{account.clientEmail}</p>
          </CardContent>
        </Card>
      </div>

      {/* Transaction history */}
      <Card>
        <CardHeader>
          <CardTitle className="text-base">Transaction History</CardTitle>
        </CardHeader>
        <CardContent className="p-0">
          {recentTransactions.length === 0 ? (
            <p className="text-sm text-gray-400 p-6 text-center">No transactions</p>
          ) : (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Date</TableHead>
                  <TableHead>Description</TableHead>
                  <TableHead>Type</TableHead>
                  <TableHead className="text-right">Amount</TableHead>
                  <TableHead className="text-right">Balance after</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {recentTransactions.map((t) => (
                  <TableRow key={t.id}>
                    <TableCell className="text-sm text-gray-500">
                      {format(new Date(t.executedAt), 'MMM dd, yyyy')}
                    </TableCell>
                    <TableCell>{t.description}</TableCell>
                    <TableCell>
                      <Badge variant={t.type === 'Credit' ? 'default' : 'secondary'}>
                        {t.type}
                      </Badge>
                    </TableCell>
                    <TableCell
                      className={`text-right font-semibold ${
                        t.type === 'Credit' ? 'text-green-600' : 'text-red-500'
                      }`}
                    >
                      {t.type === 'Credit' ? '+' : '-'}
                      {t.amount.toLocaleString('en-US', {
                        style: 'currency',
                        currency: t.currency,
                      })}
                    </TableCell>
                    <TableCell className="text-right text-sm text-gray-600">
                      {t.balanceAfter.toLocaleString('en-US', {
                        style: 'currency',
                        currency: t.currency,
                      })}
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
