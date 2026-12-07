import { useBalances } from '../hooks/useBalances';
import { BalanceCards } from './BalanceCards';
import { ErrorNotice } from './ErrorNotice';

export function BalanceSection({ playerId, pending, refreshVersion }) {
    return (
        <section aria-labelledby="balance-title">
            {pending ? (
                <>
                    <h2 id="balance-title">Available balances</h2>
                    <p className="notice" role="status">
                        Setting up your USD, EUR and BTC wallets…
                    </p>
                </>
            ) : (
                <BalanceContent key={refreshVersion} playerId={playerId} />
            )}
        </section>
    );
}

function BalanceContent({ playerId }) {
    const { balances, loading, error, refresh } = useBalances(playerId);
    return (
        <>
            <div className="mb-3 flex items-center justify-between gap-3">
                <h2 id="balance-title" className="m-0">
                    Available balances
                </h2>

                <button type="button" className="primary inline-flex items-center gap-2" onClick={refresh} disabled={loading}>
                    <span aria-hidden="true" className={loading ? 'animate-spin' : ''}>
                    ↻
                    </span>
                    {loading ? 'Refreshing…' : 'Refresh'}
                </button>
            </div>

            {loading && <p className="muted" role="status">Loading balances…</p>}
            <ErrorNotice error={error} />
            {balances && <BalanceCards balances={balances} />}
        </>
    );
}
