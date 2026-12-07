import { useState, useRef } from 'react';
import { ErrorNotice } from './ErrorNotice';
import { message, currencies } from '../utils/display';
import { WalletService } from '../services/walletService';
import AppSettings from '../config';

const transactionsEnabled = AppSettings.TransactionsEnabled;

export function TransactionForm({ playerId, bet, onSaved }) {
    const [currency, setCurrency] = useState(bet?.currency ?? 'USD');
    const [amount, setAmount] = useState('');
    const [busy, setBusy] = useState(false);
    const [error, setError] = useState('');
    const [status, setStatus] = useState('');
    const previous = useRef(null);
    const service = WalletService();

    const submitLabel = bet ? 'Record win' : 'Place bet';

    async function submit(event) {
        event.preventDefault();

        if (busy || !transactionsEnabled) {
            return;
        }

        setBusy(true);
        setError('');
        setStatus('');

        try {
            const data = bet
                ? { playerId: bet.playerId, type: 'WIN', currency, amount }
                : { playerId, type: 'BET', currency, amount };

            const body = JSON.stringify(data);

            if (previous.current?.body !== body) {
                previous.current = { body, key: crypto.randomUUID() };
            }

            await service.submitTransaction(data, previous.current.key);

            previous.current = null;
            setAmount('');
            setStatus(bet ? 'Win recorded.' : 'Bet placed.');
            onSaved();
        } catch (error) {
            setError(message(error));
        } finally {
            setBusy(false);
        }
    }

    return (
        <form className="card form" onSubmit={submit}>
            <h2>{bet ? 'Record payout' : 'Place a bet'}</h2>

            {bet ? (
                <p className="muted">
                    Bet #{bet.transactionId} · {bet.currency}
                </p>
            ) : (
                <label>
                    Currency
                    <select value={currency} onChange={event => setCurrency(event.target.value)}
                    >
                        {currencies.map(value => (
                            <option key={value}>{value}</option>
                        ))}
                    </select>
                </label>
            )}

            <label>
                {bet ? 'Payout amount' : 'Stake amount'}
                <input type="text" inputMode="decimal" placeholder={currency === 'BTC' ? '0.00000000' : '0.00'} value={amount}
                    onChange={event => setAmount(event.target.value)}
                />
            </label>

            <ErrorNotice error={error} />

            {!transactionsEnabled && (
                <p className="muted">
                    Available when the Wallet transaction API is enabled.
                </p>
            )}

            <p role="status" className="success">
                {status}
            </p>

            <button disabled={!transactionsEnabled || busy}>
                {busy ? 'Submitting…' : submitLabel}
            </button>
        </form>
    );
}