import { useState } from 'react';
import { ErrorNotice } from '../components/ErrorNotice';
import { TransactionForm } from '../components/TransactionForm';
import { message, formatAmount } from '../utils/display';
import { WalletService } from '../services/walletService';
import AppSettings from '../config';

const transactionsEnabled = AppSettings.TransactionsEnabled;

export function AdminPayouts() {
    const [id, setId] = useState('');
    const [bet, setBet] = useState();
    const [busy, setBusy] = useState(false);
    const [error, setError] = useState('');
    const [status, setStatus] = useState('');
    const service = WalletService();

    async function search(event) {
        event.preventDefault();

        setBet(undefined);
        setError('');
        setStatus('');
        setBusy(true);

        try {
            const result = await service.getTransaction(Number(id));

            if (result.type !== 'BET') {
                throw new Error('Choose an existing bet.');
            }

            if (result.payoutStatus?.toLowerCase() === 'paid') {
                throw new Error('This bet already has a payout.');
            }

            setBet(result);
        } catch (error) {
            setError(message(error));
        } finally {
            setBusy(false);
        }
    }

    return (
        <>
            <h1>Record a win</h1>

            <div className="split">
                <form className="card form" onSubmit={search}>
                    <h2>Find a bet</h2>

                    <label>
                        Bet ID
                        <input required type="number" min="1" max={Number.MAX_SAFE_INTEGER} step="1" value={id} onChange={event => setId(event.target.value)} />
                    </label>

                    <ErrorNotice error={error} />

                    {!transactionsEnabled && (
                        <p className="muted">
                            Available when the Wallet transaction API is enabled.
                        </p>
                    )}

                    <button disabled={busy || !transactionsEnabled}>
                        {busy ? 'Searching…' : 'Find bet'}
                    </button>

                    {bet && (
                        <div className="bet-details">
                            <strong>Bet #{bet.transactionId}</strong>
                            <p>Player Id{bet.playerId ? ': ' + bet.playerId : '—'}</p>
                            <p>Name{bet.displayName ? ': ' + bet.displayName : '—'}</p>
                            <p>
                                Stake {bet.currency}{' '}
                                {formatAmount(bet.amountMinorUnits, bet.currency)}
                            </p>
                        </div>
                    )}

                    <p role="status" className="success">
                        {status}
                    </p>
                </form>

                {bet && (
                    <TransactionForm key={bet.transactionId} bet={bet} 
                     onSaved={() => {setStatus(`Win recorded for bet #${bet.transactionId}.`);setBet(undefined); }}
                    />
                )}
            </div>
        </>
    );
}