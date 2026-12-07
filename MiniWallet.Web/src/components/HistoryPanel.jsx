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
        console.log(playerId);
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
            console.log(cursor);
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
            <div className="table-wrap">
                <table>
                    <thead>
                        <tr>
                            <th>Transaction</th>
                            <th>Amount</th>
                        </tr>
                    </thead>

                    <tbody>
                        {rows.map(row => {
                            const isBet = row.type === 'BET';
                            const isWin = row.type === 'WIN';
                            const sign = isBet ? '-' : isWin ? '+' : '';
                            const typeClass = isBet
                                ? 'font-semibold text-red-700'
                                : isWin
                                    ? 'font-semibold text-green-700'
                                    : undefined;

                            return (
                                <tr key={row.transactionId}>
                                    <td>
                                        <span className={typeClass}>{row.type}</span>
                                    </td>
                                    <td>
                                        {row.currency}{' '}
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
