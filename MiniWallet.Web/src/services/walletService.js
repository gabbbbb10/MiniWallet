import AppSettings from '../config';
import { createApiClient } from './httpClient';

const walletApi = createApiClient(AppSettings.WalletApiBaseUrl);

export const WalletService = () => {

    const getBalances = async (signal) => {
        const url = '/wallet/getMyBalances';
        const response = await walletApi.get(url, signal);
        return response;
    };

    const getTransactionHistoryByPlayerId = async (playerId, cursor) => {
        console.log(playerId);
        const url = '/wallet/getTransactionHistoryByPlayerId';
        const object = JSON.stringify({playerId, cursor: cursor ?? 0});
        return await walletApi.post(url, object, {
         headers: { 'Content-Type': 'application/json' },
        });
    };

    const getTransaction = async (id) => {
        const url = `/wallet/transactions/${id}`;
        return walletApi.get(url);
    };

    const submitTransaction = async (data, key) => {
        const url = '/wallet/submitTransaction';
        return walletApi.post(url, data, {
            headers: { 'Idempotency-Key': key },
        });
    };

    return { getBalances, getTransactionHistoryByPlayerId, getTransaction, submitTransaction };
};