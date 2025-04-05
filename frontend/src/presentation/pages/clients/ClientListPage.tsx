import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useGetAccountsUseCase } from '@/application/accounts/useGetAccountsUseCase';
import { ROUTES } from '@/presentation/router/routes';
import { Badge } from '@/presentation/components/ui/badge';
import { Button } from '@/presentation/components/ui/button';
import { Input } from '@/presentation/components/ui/input';
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/presentation/components/ui/table';
import { Card, CardContent, CardHeader } from '@/presentation/components/ui/card';
import { Search, ChevronLeft, ChevronRight } from 'lucide-react';

const PAGE_SIZE = 15;

export function ClientListPage() {
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState('');
  const [inputValue, setInputValue] = useState('');

  const { data, isLoading } = useGetAccountsUseCase(page, PAGE_SIZE, search || undefined);

  function handleSearch(e: React.FormEvent) {
    e.preventDefault();
    setSearch(inputValue);
    setPage(1);
  }

  const accounts = data?.data ?? [];
  const totalPages = data?.totalPages ?? 1;

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-semibold">Clients</h1>
          <p className="text-sm text-gray-500 mt-1">
            {data ? `${data.totalCount} accounts` : '—'}
          </p>
        </div>
      </div>

      <Card>
        <CardHeader className="pb-4">
          <form onSubmit={handleSearch} className="flex gap-2 max-w-sm">
            <div className="relative flex-1">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-gray-400" />
              <Input
                className="pl-9"
                placeholder="Search by owner or IBAN…"
                value={inputValue}
                onChange={(e) => setInputValue(e.target.value)}
              />
            </div>
            <Button type="submit" variant="secondary" size="sm">
              Search
            </Button>
          </form>
        </CardHeader>
        <CardContent className="p-0">
          {isLoading ? (
            <p className="text-sm text-gray-400 p-6 text-center">Loading…</p>
          ) : accounts.length === 0 ? (
            <p className="text-sm text-gray-400 p-6 text-center">No accounts found</p>
          ) : (
            <>
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Client</TableHead>
                    <TableHead>Account #</TableHead>
                    <TableHead>Balance</TableHead>
                    <TableHead>Status</TableHead>
                    <TableHead>Created</TableHead>
                    <TableHead />
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {accounts.map((account) => (
                    <TableRow key={account.id}>
                      <TableCell className="font-medium">{account.clientName}</TableCell>
                      <TableCell className="font-mono text-xs text-gray-600">
                        {account.accountNumber}
                      </TableCell>
                      <TableCell>
                        {account.balance.toLocaleString('en-US', {
                          style: 'currency',
                          currency: account.currency,
                        })}
                      </TableCell>
                      <TableCell>
                        <Badge
                          variant={account.status === 'Active' ? 'default' : 'secondary'}
                        >
                          {account.status}
                        </Badge>
                      </TableCell>
                      <TableCell className="text-gray-500 text-sm">
                        {new Date(account.openedAt).toLocaleDateString()}
                      </TableCell>
                      <TableCell>
                        <Link
                          to={ROUTES.CLIENT_DETAIL(account.id)}
                          className="text-blue-600 hover:underline text-sm"
                        >
                          View
                        </Link>
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>

              {/* Pagination */}
              <div className="flex items-center justify-between px-6 py-4 border-t border-gray-100">
                <p className="text-sm text-gray-500">
                  Page {page} of {totalPages}
                </p>
                <div className="flex gap-2">
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setPage((p) => p - 1)}
                    disabled={page <= 1}
                  >
                    <ChevronLeft className="h-4 w-4" />
                  </Button>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setPage((p) => p + 1)}
                    disabled={page >= totalPages}
                  >
                    <ChevronRight className="h-4 w-4" />
                  </Button>
                </div>
              </div>
            </>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
