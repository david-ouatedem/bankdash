import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { useGetTransactionsUseCase } from '@/application/transactions/useGetTransactionsUseCase';
import { useExportCsvUseCase } from '@/application/transactions/useExportCsvUseCase';
import type { TransactionFilters } from '@/domain/ports/ITransactionRepository';
import type { TransactionType } from '@/domain/enums/TransactionType';
import { Badge } from '@/presentation/components/ui/badge';
import { Button } from '@/presentation/components/ui/button';
import { Input } from '@/presentation/components/ui/input';
import { Card, CardContent, CardHeader, CardTitle } from '@/presentation/components/ui/card';
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/presentation/components/ui/table';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/presentation/components/ui/select';
import { Label } from '@/presentation/components/ui/label';
import { Download, ChevronLeft, ChevronRight } from 'lucide-react';
import { format } from 'date-fns';

const PAGE_SIZE = 20;

interface FilterFormValues {
  from: string;
  to: string;
  minAmount: string;
  maxAmount: string;
  type: TransactionType | '';
}

export function TransactionsPage() {
  const [page, setPage] = useState(1);
  const [activeFilters, setActiveFilters] = useState<TransactionFilters>({});
  const { register, handleSubmit, setValue, watch } = useForm<FilterFormValues>({
    defaultValues: { from: '', to: '', minAmount: '', maxAmount: '', type: '' },
  });

  const typeValue = watch('type');

  const { data, isLoading } = useGetTransactionsUseCase({
    ...activeFilters,
    page,
    pageSize: PAGE_SIZE,
  });

  const { mutate: exportCsv, isPending: isExporting } = useExportCsvUseCase();

  function onApplyFilters(values: FilterFormValues) {
    setPage(1);
    setActiveFilters({
      from: values.from || undefined,
      to: values.to || undefined,
      minAmount: values.minAmount ? Number(values.minAmount) : undefined,
      maxAmount: values.maxAmount ? Number(values.maxAmount) : undefined,
      type: (values.type as TransactionType) || undefined,
    });
  }

  function handleExport() {
    exportCsv({
      from: activeFilters.from,
      to: activeFilters.to,
    });
  }

  const transactions = data?.data ?? [];
  const totalPages = data?.totalPages ?? 1;

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-semibold">Transactions</h1>
          <p className="text-sm text-gray-500 mt-1">
            {data ? `${data.totalCount} records` : '—'}
          </p>
        </div>
        <Button
          variant="outline"
          size="sm"
          onClick={handleExport}
          disabled={isExporting}
        >
          <Download className="h-4 w-4 mr-2" />
          {isExporting ? 'Exporting…' : 'Export CSV'}
        </Button>
      </div>

      {/* Filters */}
      <Card>
        <CardHeader className="pb-3">
          <CardTitle className="text-sm font-medium">Filters</CardTitle>
        </CardHeader>
        <CardContent>
          <form
            onSubmit={handleSubmit(onApplyFilters)}
            className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-5 gap-4 items-end"
          >
            <div className="space-y-1">
              <Label className="text-xs">From</Label>
              <Input type="date" {...register('from')} />
            </div>
            <div className="space-y-1">
              <Label className="text-xs">To</Label>
              <Input type="date" {...register('to')} />
            </div>
            <div className="space-y-1">
              <Label className="text-xs">Min amount</Label>
              <Input type="number" min={0} step="0.01" placeholder="0.00" {...register('minAmount')} />
            </div>
            <div className="space-y-1">
              <Label className="text-xs">Max amount</Label>
              <Input type="number" min={0} step="0.01" placeholder="9999.99" {...register('maxAmount')} />
            </div>
            <div className="space-y-1">
              <Label className="text-xs">Type</Label>
              <Select
                value={typeValue}
                onValueChange={(v) => setValue('type', v as TransactionType | '')}
              >
                <SelectTrigger>
                  <SelectValue placeholder="All" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="">All</SelectItem>
                  <SelectItem value="Credit">Credit</SelectItem>
                  <SelectItem value="Debit">Debit</SelectItem>
                </SelectContent>
              </Select>
            </div>
            <div className="col-span-2 md:col-span-3 lg:col-span-5 flex gap-2">
              <Button type="submit" size="sm">
                Apply
              </Button>
              <Button
                type="button"
                variant="ghost"
                size="sm"
                onClick={() => {
                  setValue('from', '');
                  setValue('to', '');
                  setValue('minAmount', '');
                  setValue('maxAmount', '');
                  setValue('type', '');
                  setActiveFilters({});
                  setPage(1);
                }}
              >
                Reset
              </Button>
            </div>
          </form>
        </CardContent>
      </Card>

      {/* Table */}
      <Card>
        <CardContent className="p-0">
          {isLoading ? (
            <p className="text-sm text-gray-400 p-6 text-center">Loading…</p>
          ) : transactions.length === 0 ? (
            <p className="text-sm text-gray-400 p-6 text-center">No transactions found</p>
          ) : (
            <>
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
                  {transactions.map((t) => (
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
