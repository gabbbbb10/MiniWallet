import { useEffect, useState } from 'react';
import { ErrorNotice } from './ErrorNotice';
import { message, formatAmount } from '../utils/display';
import { WalletService } from '../services/walletService';
import AppSettings from '../config';
const transactionsEnabled = AppSettings.TransactionsEnabled;

export function HistoryPanel(props) {
    return <HistoryPanelContent key={props.playerId} {...props} />;
}

function HistoryPanelContent({ playerId, title = '' }) {
    const [rows, setRows] = useState([]);
    const [nextCursor, setNextCursor] = useState(null);
    const [pageIndex, setPageIndex] = useState(0);
    const [pageCursors, setPageCursors] = useState([0]);
    const [pageRequest, setPageRequest] = useState({ index: 0, cursor: 0 });
    const [busy, setBusy] = useState(transactionsEnabled);
    const [error, setError] = useState('');

    useEffect(() => {
        if (!transactionsEnabled) {
            return;
        }

        let ignore = false;

        async function loadPage() {
            try {
                const result = await WalletService().getTransactionHistoryByPlayerId(playerId, pageRequest.cursor);

                if (ignore) {
                    return;
                }

                setRows(result.items);
                setPageIndex(pageRequest.index);
                setNextCursor(result.nextCursor ?? null);
                setPageCursors(current => [
                    ...current.slice(0, pageRequest.index),
                    pageRequest.cursor,
                ]);
            } catch (error) {
                if (!ignore) {
                    setError(message(error));
                }
            } finally {
                if (!ignore) {
                    setBusy(false);
                }
            }
        }

        void loadPage();

        return () => {ignore = true;};
    }, [playerId, pageRequest]);

    function goToPage(index, cursor) {
        if (busy) {
            return;
        }

        setError('');
        setBusy(true);
        setPageRequest({ index, cursor });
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

        {transactionsEnabled && (rows.length > 0 || pageIndex > 0) && (
            <div role="group" aria-label="Transaction history pagination"
                className="mt-4 grid grid-cols-[1fr_auto_1fr] items-center gap-2 border-t border-slate-100 pt-3"
            >
                <button type="button"
                    className="justify-self-start rounded-lg border border-slate-200 bg-white px-3 py-1.5 text-sm font-medium text-blue-700 hover:bg-blue-50 disabled:opacity-40"
                    disabled={busy || pageIndex === 0}
                    onClick={() => goToPage(pageIndex - 1, pageCursors[pageIndex - 1])}
                >
                    <span aria-hidden="true">← </span>Previous
                </button>

                <span
                    aria-live="polite"
                    className="whitespace-nowrap text-center text-sm font-medium tabular-nums text-slate-600"
                >
                    {busy ? 'Loading…' : `Page ${pageIndex + 1}`}
                </span>

                <button
                    type="button"
                    className="justify-self-end rounded-lg border border-slate-200 bg-white px-3 py-1.5 text-sm font-medium text-blue-700 hover:bg-blue-50 disabled:opacity-40"
                    disabled={busy || nextCursor == null}
                    onClick={() => goToPage(pageIndex + 1, nextCursor)}
                >
                    Next<span aria-hidden="true"> →</span>
                </button>
            </div>
        )}
    </section>
);
}
