import { useEffect, useState } from 'react';
import { WalletService } from '../services/walletService';
import { message } from '../utils/display';

export function useBalances(playerId) {
    const [state, setState] = useState({ loading: true });
    const [attempt, setAttempt] = useState(0);
    const service = WalletService();
    useEffect(() => {
        const abort = new AbortController();
        setState({ loading: true });
        service.getBalances(abort.signal).then(balances => {
            if (!abort.signal.aborted) setState({ balances });
        }).catch(error => {
            if (!abort.signal.aborted) setState({ error: message(error) });
        });
        return () => abort.abort();
    }, [playerId, attempt]);

    return {
        ...state,
        refresh() {
            setState({ loading: true });
            setAttempt(value => value + 1);
        },
    };
}
