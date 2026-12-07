import { useEffect, useState } from 'react';
import { ErrorNotice } from './ErrorNotice';
import { message, formatAmount } from '../utils/display';
import { WalletService } from '../services/walletService';
import AppSettings from '../config';
const transactionsEnabled = AppSettings.TransactionsEnabled;

export function HistoryPanel({ playerId, title = 'Transaction history' }) {
    const [rows, setRows] = useState([]);
    const [cursor, setCursor] = useState(null);
    const [busy, setBusy] = useState(transactionsEnabled);
    const [error, setError] = useState('');
    const service = WalletService();

    useEffect(() => {
        if (!transactionsEnabled)
            return;
        const abort = new AbortController();
        service.getTransactionHistoryByPlayerId(playerId, cursor)
            .then(result => { setRows(result.items); setCursor(result.nextCursor ?? null); })
            .catch(error => { if (!abort.signal.aborted)
            setError(message(error)); })
            .finally(() => { if (!abort.signal.aborted)
            setBusy(false); });
        return () => abort.abort();
    }, [playerId]);

    async function loadMore() {
        if (!cursor || busy)
            return;
        setError('');
        setBusy(true);
        try {
            const result = await service.getTransactionHistoryByPlayerId(playerId, cursor);
            setRows(current => [...current, ...result.items]);
            setCursor(result.nextCursor ?? null);
        }
        catch (error) {
            setError(message(error));
        }
        finally {
            setBusy(false);
        }
    }
return (
    <section className="card">
        <h2>{title}</h2>
        <ErrorNotice error={error} />

        {!transactionsEnabled && (
            <p className="muted">
                Transaction history becomes available when the Wallet transaction API is enabled.
            </p>
        )}

        {transactionsEnabled && rows.length > 0 && (
            <div className="overflow-x-auto rounded-xl border border-slate-200">
            <table className="w-full text-sm" aria-label="Transaction history">
                <thead className="bg-blue-50 text-slate-600">
                <tr>
                    <th scope="col" className="px-4 py-3 text-left font-semibold">
                    Transaction ID
                    </th>
                    <th scope="col" className="px-4 py-3 text-left font-semibold">
                    Type
                    </th>
                    <th scope="col" className="px-4 py-3 text-right font-semibold">
                    Amount
                    </th>
                </tr>
                </thead>

                <tbody className="divide-y divide-slate-100 bg-white">
                {rows.map(row => {
                    const isBet = row.type === 'BET';
                    const isWin = row.type === 'WIN';
                    const sign = isBet ? '−' : isWin ? '+' : '';
                    const badgeColor = isBet
                    ? 'bg-red-50 text-red-700'
                    : isWin
                        ? 'bg-emerald-50 text-emerald-700'
                        : 'bg-slate-100 text-slate-700';

                    return (
                    <tr key={row.transactionId} className="hover:bg-slate-50">
                        <td className="px-4 py-3 text-slate-500">
                         {row.transactionId}
                        </td>
                        <td className="px-4 py-3">
                        <span className={`inline-flex rounded-full px-2.5 py-1 text-xs font-semibold ${badgeColor}`}>
                            {row.type}
                        </span>
                        </td>
                        <td className="whitespace-nowrap px-4 py-3 text-right font-semibold text-slate-900 tabular-nums">
                        <span className="mr-2 text-xs font-medium text-slate-500">
                            {row.currency}
                        </span>
                        {sign}{formatAmount(row.amountMinorUnits, row.currency)}
                        </td>
                    </tr>
                    );
                })}
                </tbody>
            </table>
            </div>
        )}

        {transactionsEnabled && rows.length === 0 && !error && (
            <p className="muted">
                {busy ? 'Loading transactions…' : 'No transactions yet.'}
            </p>
        )}

        {cursor && (
            <button className="secondary" disabled={busy} onClick={loadMore}>
                {busy ? 'Loading…' : 'Load more'}
            </button>
        )}
    </section>
);
}
